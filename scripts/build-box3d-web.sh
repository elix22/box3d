#!/bin/bash
# Box3D for the web (static, linked into the .NET WebAssembly app): ./build-box3d-web.sh [Release|Debug]
#   ->  libs/emscripten/x86/<release|debug>/box3d.a
# Needs emcmake on PATH (CI: setup-emsdk 3.1.56, the version .NET 10's WebAssembly runtime uses).
# No threads (the .NET module has none) and no SIMD (same hashes either way; nothing extra for the app to enable).
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
command -v emcmake > /dev/null || { echo "emcmake not on PATH (source emsdk_env.sh)"; exit 1; }
BUILD_DIR="$BOX3D_DIR/build-emscripten"
emcmake cmake -S "$BOX3D_DIR" -B "$BUILD_DIR" -DBUILD_SHARED_LIBS=OFF -DBOX3D_SAMPLES=OFF -DBOX3D_UNIT_TESTS=OFF \
    -DBOX3D_BENCHMARKS=OFF -DBOX3D_DOCS=OFF -DBOX3D_EMSCRIPTEN_PTHREADS=OFF -DBOX3D_DISABLE_SIMD=ON \
    -DCMAKE_BUILD_TYPE="$BUILD_TYPE" -DBOX3D_VALIDATE="$(validate_flag "$BUILD_TYPE")"
cmake --build "$BUILD_DIR" --target box3d -j 8
SRC=$(find "$BUILD_DIR" -name "libbox3d.a" -type f | head -1)
OUT="$BOX3D_DIR/libs/emscripten/x86/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/box3d.a"; ls -l "$OUT/box3d.a"
