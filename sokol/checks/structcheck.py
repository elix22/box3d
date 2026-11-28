#!/usr/bin/env python3
"""Every struct in bindings/csharp/Box3D.cs must have the same size in C# as in C.

The generator can compile cleanly and still drop a field (a callback pointer, an anonymous union): before the
rules in gen_box3d.py, 7 of 116 structs were wrong, b3WorldDef among them (104 bytes in C#, 152 in C). Run on a
64-bit host and on a 32-bit target, each time with and without WEB (the web build's blittable bool/string fields).

  python3 sokol/checks/structcheck.py [--cc "clang"] [--rid win-x86] [--web]
Exit 0 = all sizes match. Needs a C compiler and the .NET SDK (10)."""
import argparse, os, re, shutil, subprocess, sys, tempfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
ap = argparse.ArgumentParser()
ap.add_argument('--cc', default=os.environ.get('CC', 'cc'))
ap.add_argument('--rid', default='', help='e.g. win-x86 for the 32-bit check (self-contained run)')
ap.add_argument('--web', action='store_true', help='compile the C# with WEB defined')
ap.add_argument('--keep', action='store_true')
a = ap.parse_args()

cs = open(os.path.join(ROOT, 'bindings', 'csharp', 'Box3D.cs'), encoding='utf-8').read()
if '// FIXME' in cs or '???' in cs:
    sys.exit('FAIL: Box3D.cs contains // FIXME or ??? - a field or argument was not translated')
names = sorted(set(re.findall(r'public (?:unsafe )?struct (b3\w+)\b', cs)))
hdr = ''.join(open(os.path.join(ROOT, 'include', 'box3d', f), encoding='utf-8').read()
              for f in os.listdir(os.path.join(ROOT, 'include', 'box3d')) if f.endswith('.h'))
known = [n for n in names if re.search(r'\}\s*' + n + r'\s*;', hdr)]
helpers = [n for n in names if n not in known]   # C#-only helper types (b3ChildShapeUnion, collections)
if not known:
    sys.exit('FAIL: no structs found')

work = tempfile.mkdtemp(prefix='b3structs_')
try:
    with open(os.path.join(work, 'sizes.c'), 'w') as f:
        f.write('#include "box3d/box3d.h"\n#include "box3d/collision.h"\n#include <stdio.h>\nint main(void){\n')
        f.write(''.join(f'printf("{n} %d\\n",(int)sizeof({n}));\n' for n in known))
        f.write('return 0;}\n')
    exe = os.path.join(work, 'sizes.exe' if os.name == 'nt' else 'sizes')
    inc = os.path.join(ROOT, 'include')
    if os.path.splitext(os.path.basename(a.cc.split()[0]))[0].lower() == 'cl':   # MSVC (not clang)
        cmd = [a.cc, '/nologo', f'/I{inc}', os.path.join(work, 'sizes.c'), f'/Fe{exe}', f'/Fo{work}{os.sep}']
    else:
        cmd = a.cc.split() + ['-std=gnu17', f'-I{inc}', os.path.join(work, 'sizes.c'), '-o', exe]
    subprocess.run(cmd, check=True)
    c_sizes = dict(l.split() for l in subprocess.run([exe], check=True, capture_output=True, text=True).stdout.splitlines())

    proj = os.path.join(work, 'cs')
    os.makedirs(proj)
    shutil.copy(os.path.join(ROOT, 'bindings', 'csharp', 'Box3D.cs'), proj)
    defines = 'WEB' if a.web else ''
    with open(os.path.join(proj, 'check.csproj'), 'w') as f:
        f.write(f'''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework>
<AllowUnsafeBlocks>true</AllowUnsafeBlocks><Nullable>disable</Nullable><ImplicitUsings>disable</ImplicitUsings>
<NoWarn>CS0649;CS0169;CS8981;CS0414</NoWarn><DefineConstants>$(DefineConstants);{defines}</DefineConstants></PropertyGroup></Project>''')
    with open(os.path.join(proj, 'Program.cs'), 'w') as f:
        f.write('using System; using System.Runtime.InteropServices; using static Sokol.Box3D;\n'
                'static class P { static void Main() {\n'
                + ''.join(f'Console.WriteLine("{n} " + Marshal.SizeOf<{n}>());\n' for n in known) + '} }\n')
    run = ['dotnet', 'run', '-c', 'Release', '--project', proj]
    if a.rid:
        run += ['-r', a.rid, '--self-contained', 'true']
    out = subprocess.run(run, check=True, capture_output=True, text=True).stdout
    cs_sizes = dict(l.split() for l in out.splitlines() if l.startswith('b3'))

    bad = [(n, c_sizes.get(n), cs_sizes.get(n)) for n in known if c_sizes.get(n) != cs_sizes.get(n)]
    print(f'{len(known)} structs compared ({a.rid or "host"}{", WEB" if a.web else ""}); C#-only helpers: {", ".join(helpers) or "none"}')
    for n, c, s in bad:
        print(f'  MISMATCH {n}: C {c} bytes, C# {s} bytes')
    if bad:
        sys.exit(f'FAIL: {len(bad)} struct(s) differ')
    print('PASS: every struct has the same size in C and C#')
finally:
    if not a.keep:
        shutil.rmtree(work, ignore_errors=True)
