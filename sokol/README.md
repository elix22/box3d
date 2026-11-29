# Box3D for Sokol.NET

This branch (`sokol-dev`) is upstream Box3D (github.com/erincatto/box3d, `main` here mirrors it) plus what Sokol.NET needs:
C# bindings, libraries for every platform, and the checks that keep both honest. Upstream files are touched only in two small,
guarded places (`CMakeLists.txt`: `BOX3D_EMSCRIPTEN_PTHREADS`; `src/CMakeLists.txt`: the wrapper file and the iOS framework),
so upstream merges stay easy.

| Path | What |
|---|---|
| `bindings/csharp/Box3D.cs` | the generated C# bindings (namespace `Sokol`, class `Box3D`, library `box3d`) |
| `sokol/box3d_csharp_internal_wrappers.h` | generated: the web build cannot return structs by value through P/Invoke, so the bindings call `<name>_internal(result*, …)` there |
| `sokol/box3d_csharp_extension.c` | compiles those wrappers into the library |
| `sokol/bindgen/` | `gen_csharp.py`, `gen_ir.py`, `gen_util.py` = copies of the public Sokol.NET generator; `gen_box3d.py` = everything Box3D-specific |
| `scripts/` | `generate-bindings.sh`, `build-box3d-<platform>` (macOS, iOS, Android, Linux, Windows, web), `build-all.sh` |
| `sokol/checks/` | `structcheck.py` (every struct the same size in C and C#), `exportcheck.py` (every C# entry point exported), `probe/` + `csprobe/` (determinism, in C and through the bindings), `expected_hashes.txt` |
| `libs/` | committed by CI only (`.github/workflows/build-libs.yml`), never by hand |
| `.github/workflows/generate-bindings.yml` | run by hand (Actions tab): regenerates the bindings, checks them, commits them, starts `build-libs.yml` |

## Regenerate the bindings

```bash
./scripts/generate-bindings.sh                         # python3 + clang
python3 sokol/checks/structcheck.py --cc clang         # and --web; CI also runs both on win-x86 (32-bit)
```

The generator can compile cleanly and still drop a field: before the rules in `gen_box3d.py`, 7 of 116 structs had the wrong
size (`b3WorldDef` 104 bytes in C#, 152 in C) because callback pointers and anonymous unions were skipped. `structcheck.py` is
the guard. It also requires every struct to be blittable: `gen_box3d.py` emits `bool` fields as a byte and `const char*`
fields as a native pointer behind a property on every platform (the generic emitter marshals them outside WEB, so `&def`,
`in planes` of an array and returned names broke). A string setter stores one native copy per distinct string for the
process lifetime (`b3NativeStrings`); Box3D copies names, so this is a cache, not a leak per call. Inline functions
(`B3_INLINE`, 127 of them) are not in the library and are not bound; use `System.Numerics`.
`b3InternalAssert` (asserts only) and `b3World_DumpShapeBounds` (declared, never defined upstream) are skipped.

## Determinism

Box3D promises the same results on every platform when built with `-ffp-contract=off` (its CMake does it) and stepped with
the same inputs in the same order. `sokol/checks/probe` runs a 90 s ball-game scene and hashes every body after every step;
CI requires `expected_hashes.txt` on Linux, macOS, Windows, wasm32 and through the C# bindings. Upstream documents this for
64-bit platforms: 32-bit ARM (armeabi-v7a) is proven on a phone, not in CI.

The web library is built without threads (the .NET WebAssembly module has none) and without SIMD (same hashes either way).
