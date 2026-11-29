#!/usr/bin/env python3
"""Generate the Box3D C# bindings (bindings/csharp/Box3D.cs) and the WebAssembly wrappers
(sokol/box3d_csharp_internal_wrappers.h) from include/box3d/*.h.

gen_csharp.py / gen_ir.py / gen_util.py are copies of the PUBLIC Sokol.NET generator (Sokol.NET/bindgen). Everything
Box3D-specific lives in this file, so a newer copy of those three can be dropped in unchanged.
Run: scripts/generate-bindings.sh (needs python3 + clang). Then sokol/checks/structcheck.py must pass."""
import os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '..', '..'))
os.chdir(HERE)
sys.path.insert(0, HERE)
import gen_csharp

gen_csharp.module_names['b3'] = 'Box3D'
gen_csharp.library_names['b3'] = 'box3d'
gen_csharp.c_source_paths['b3'] = 'c/box3d.c'
gen_csharp.output_dirs['b3'] = os.path.join(ROOT, 'bindings', 'csharp')
gen_csharp.extra_include_dirs['b3'] = [os.path.join(ROOT, 'include')]

# Not in a release library: b3InternalAssert exists only with asserts on (core.c); b3World_DumpShapeBounds is declared in
# box3d.h but has no definition upstream (0.2.0). sokol/checks/exportcheck.py fails on any such import.
gen_csharp.name_ignores += ['b3InternalAssert', 'b3World_DumpShapeBounds']

# Opaque handles and by-value const structs the generic rules do not know.
_orig_arg = gen_csharp.as_csharp_arg_type
def _arg(arg_prefix, arg_type, prefix):
    pre = '' if arg_prefix is None else arg_prefix
    if re.match(r'^(const )?b3(RecPlayer|Recording) \*$', arg_type) or re.match(r'^b3\w+(Fcn|Callback) \*$', arg_type):
        return f'IntPtr{pre}'
    if arg_type == 'const b3AABB':
        return f'b3AABB{pre}'
    return _orig_arg(arg_prefix, arg_type, prefix)
gen_csharp.as_csharp_arg_type = _arg

# Anonymous unions: the generic struct emitter skips them, which would shift every later field.
# structcheck.py proves each of these against the C layout on 64-bit and 32-bit.
gen_csharp.struct_field_overrides.update({
    'b3TreeNode.flagIndex': ['    public uint flagIndex;', '    public int heightOrShapeIndex; // union { height; shapeIndex; }'],
    'b3MeshNode.data': ['    public uint data; // union of bit-fields: bits 0-1 axis / type, bits 2-31 childOffset / triangleCount'],
    'b3ChildShape.transform': ['    public b3ChildShapeUnion shape; // union { capsule; hull; mesh; sphere; }', '    public b3Transform transform;'],
    'b3DebugShape.type': ['    public b3ShapeType type;', '    public void* shape; // union of shape pointers'],
})
gen_csharp.struct_type_preambles.update({
    'b3ChildShape': ['[StructLayout(LayoutKind.Explicit)]', 'public struct b3ChildShapeUnion', '{',
                     '    [FieldOffset(0)] public b3Capsule capsule;', '    [FieldOffset(0)] public b3HullData* hull;',
                     '    [FieldOffset(0)] public b3Mesh mesh;', '    [FieldOffset(0)] public b3Sphere sphere;', '}'],
})

# Every struct blittable on every platform. The generic emitter marshals bool fields ([M(U.I1)]) and `const char*`
# fields ([M(U.LPUTF8Str)] string) outside WEB, which makes the struct non-blittable: `&def` is then no valid pointer
# (b3CreateBakedCompoundShape(b3ShapeDef*)), `in planes` passes a copy of ONE element (b3ClipVector), and a returned
# struct's strings are freed by the marshaller although they belong to Box3D (b3RecPlayer_GetFrameQuery). So the fields
# are a byte / a native pointer behind a property everywhere. Box3D copies every name it is given (b3AddName, the
# recording's query tags), so the setter hands it one native copy per distinct string, kept for the process lifetime:
# no per-set allocation, nothing freed under a struct copy that still points at it.
_orig_struct = gen_csharp.gen_struct
def _struct(decl, prefix):
    for field in decl['fields']:
        if 'name' not in field:
            continue
        key = f"{decl['name']}.{field['name']}"
        if key in gen_csharp.struct_field_overrides:
            continue
        name = gen_csharp.as_pascal_case(gen_csharp.check_name_override(field['name']), '')
        ftype = gen_csharp.check_type_override(decl['name'], name, field['type'])
        if ftype == 'bool':
            gen_csharp.struct_field_overrides[key] = [
                f'    private byte _{name};',
                f'    public bool {name} {{ get => _{name} != 0; set => _{name} = value ? (byte)1 : (byte)0; }}']
        elif gen_csharp.util.is_string_ptr(ftype):
            gen_csharp.struct_field_overrides[key] = [
                f'    private IntPtr _{name};',
                f'    public string {name} {{ get => Marshal.PtrToStringUTF8(_{name}); set => _{name} = b3NativeStrings.Get(value); }}']
    return _orig_struct(decl, prefix)
gen_csharp.gen_struct = _struct

gen_csharp.struct_type_preambles['b3Version'] = [
    '// One native UTF-8 copy per distinct string, never freed: the `const char*` fields of the defs point here.',
    'public static class b3NativeStrings',
    '{',
    '    static readonly System.Collections.Generic.Dictionary<string, IntPtr> s_strings = new();',
    '    public static IntPtr Get(string value)',
    '    {',
    '        if (value == null) return IntPtr.Zero;',
    '        lock (s_strings)',
    '        {',
    '            if (!s_strings.TryGetValue(value, out IntPtr p)) { p = Marshal.StringToCoTaskMemUTF8(value); s_strings.Add(value, p); }',
    '            return p;',
    '        }',
    '    }',
    '}',
]

def wrappers_header(ir):
    out = ['// AUTO-GENERATED by sokol/bindgen/gen_box3d.py - DO NOT EDIT',
           '// WebAssembly cannot return structs by value through P/Invoke: the C# bindings call these on the web.',
           '#ifndef BOX3D_CSHARP_INTERNAL_WRAPPERS_H', '#define BOX3D_CSHARP_INTERNAL_WRAPPERS_H', '',
           '#ifdef __EMSCRIPTEN__', '    #include <emscripten.h>', '    #define BOX3D_CS_EXPORT EMSCRIPTEN_KEEPALIVE',
           '#else', '    #define BOX3D_CS_EXPORT BOX3D_EXPORT', '#endif', '']
    for decl in ir['decls']:
        if decl.get('is_dep') or decl['kind'] != 'func':
            continue
        name = decl['name']
        if name not in gen_csharp.web_wrapper_struct_return_functions:
            continue
        ret = gen_csharp.web_wrapper_struct_return_functions[name]
        params = ''.join(f", {gen_csharp.check_type_override(name, p['name'], p['type'])} {p['name']}" for p in decl['params'])
        args = ', '.join(p['name'] for p in decl['params'])
        out += [f'BOX3D_CS_EXPORT void {name}_internal({ret}* result{params}) {{', f'    *result = {name}({args});', '}', '']
    out += ['#endif // BOX3D_CSHARP_INTERNAL_WRAPPERS_H', '']
    return '\n'.join(out)

gen_csharp.prepare()
gen_csharp.web_wrapper_struct_return_functions = {}
ir = gen_csharp.gen(os.path.join(ROOT, 'include', 'box3d', 'box3d.h'), 'b3', [])
with open(os.path.join(ROOT, 'sokol', 'box3d_csharp_internal_wrappers.h'), 'w', newline='\n') as f:
    f.write(wrappers_header(ir))
cs = open(os.path.join(ROOT, 'bindings', 'csharp', 'Box3D.cs')).read()
fixme = cs.count('// FIXME') + cs.count('???')
print(f'Box3D.cs: {cs.count("DllImport(")} imports, {len(gen_csharp.web_wrapper_struct_return_functions)} web wrappers, {fixme} FIXME/???')
sys.exit(1 if fixme else 0)
