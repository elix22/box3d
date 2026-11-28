# Shared settings for the Box3D library builds (sourced by build-box3d-*.sh).
BOX3D_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
BOX3D_CMAKE_COMMON=(
    -DBUILD_SHARED_LIBS=ON
    -DBOX3D_SAMPLES=OFF
    -DBOX3D_UNIT_TESTS=OFF
    -DBOX3D_BENCHMARKS=OFF
    -DBOX3D_DOCS=OFF
    -DBOX3D_PROFILE=OFF
    -DCMAKE_PLATFORM_NO_VERSIONED_SONAME=ON
)
validate_flag() { if [ "$1" = "Debug" ]; then echo ON; else echo OFF; fi; }
lower() { echo "$1" | tr '[:upper:]' '[:lower:]'; }
