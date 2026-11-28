// machine generated, do not edit
using System;
using System.Runtime.InteropServices;
using M = System.Runtime.InteropServices.MarshalAsAttribute;
using U = System.Runtime.InteropServices.UnmanagedType;

namespace Sokol
{
public static unsafe partial class Box3D
{
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SetAllocator", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SetAllocator", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SetAllocator(IntPtr allocFcn, IntPtr freeFcn);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetByteCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetByteCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern long b3GetByteCount();

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SetAssertFcn", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SetAssertFcn", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SetAssertFcn(IntPtr assertFcn);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SetLogFcn", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SetLogFcn", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SetLogFcn(IntPtr logFcn);

[StructLayout(LayoutKind.Sequential)]
public struct b3Version
{
    public int major;
    public int minor;
    public int revision;
}
#if WEB
public static b3Version b3GetVersion()
{
    b3Version result = default;
    b3GetVersion_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetVersion", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetVersion", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Version b3GetVersion();
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsDoublePrecision", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsDoublePrecision_native();
public static bool b3IsDoublePrecision() => b3IsDoublePrecision_native() != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsDoublePrecision", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsDoublePrecision", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsDoublePrecision();
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetMaxManifoldPoints", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetMaxManifoldPoints", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3GetMaxManifoldPoints();

#if WEB
[DllImport("box3d", EntryPoint = "b3IsAVX2Available", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsAVX2Available_native();
public static bool b3IsAVX2Available() => b3IsAVX2Available_native() != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsAVX2Available", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsAVX2Available", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsAVX2Available();
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetTicks", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetTicks", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern ulong b3GetTicks();

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetMilliseconds", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetMilliseconds", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3GetMilliseconds(ulong ticks);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetMillisecondsAndReset", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetMillisecondsAndReset", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3GetMillisecondsAndReset(ref ulong ticks);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Yield", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Yield", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Yield();

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Sleep", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Sleep", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Sleep(int milliseconds);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Hash", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Hash", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern uint b3Hash(uint hash, in byte data, int count);

[StructLayout(LayoutKind.Sequential)]
public struct b3Vec2
{
    public float x;
    public float y;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Vec3
{
    public float x;
    public float y;
    public float z;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CosSin
{
    public float cosine;
    public float sine;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Quat
{
    public b3Vec3 v;
    public float s;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Transform
{
    public b3Vec3 p;
    public b3Quat q;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Matrix3
{
    public b3Vec3 cx;
    public b3Vec3 cy;
    public b3Vec3 cz;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3AABB
{
    public b3Vec3 lowerBound;
    public b3Vec3 upperBound;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Plane
{
    public b3Vec3 normal;
    public float offset;
}
#if WEB
public static b3CosSin b3ComputeCosSin(float radians)
{
    b3CosSin result = default;
    b3ComputeCosSin_internal(ref result, radians);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCosSin", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCosSin", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CosSin b3ComputeCosSin(float radians);
#endif

#if WEB
public static b3Quat b3MakeQuatFromMatrix(in b3Matrix3 m)
{
    b3Quat result = default;
    b3MakeQuatFromMatrix_internal(ref result, m);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeQuatFromMatrix", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeQuatFromMatrix", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Quat b3MakeQuatFromMatrix(in b3Matrix3 m);
#endif

#if WEB
public static b3Quat b3ComputeQuatBetweenUnitVectors(b3Vec3 v1, b3Vec3 v2)
{
    b3Quat result = default;
    b3ComputeQuatBetweenUnitVectors_internal(ref result, v1, v2);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeQuatBetweenUnitVectors", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeQuatBetweenUnitVectors", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Quat b3ComputeQuatBetweenUnitVectors(b3Vec3 v1, b3Vec3 v2);
#endif

#if WEB
public static b3Matrix3 b3Steiner(float mass, b3Vec3 origin)
{
    b3Matrix3 result = default;
    b3Steiner_internal(ref result, mass, origin);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Steiner", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Steiner", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Matrix3 b3Steiner(float mass, b3Vec3 origin);
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3SegmentDistanceResult
{
    public b3Vec3 point1;
    public float fraction1;
    public b3Vec3 point2;
    public float fraction2;
}
#if WEB
public static b3Vec3 b3PointToSegmentDistance(b3Vec3 a, b3Vec3 b, b3Vec3 q)
{
    b3Vec3 result = default;
    b3PointToSegmentDistance_internal(ref result, a, b, q);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PointToSegmentDistance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PointToSegmentDistance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3PointToSegmentDistance(b3Vec3 a, b3Vec3 b, b3Vec3 q);
#endif

#if WEB
public static b3SegmentDistanceResult b3LineDistance(b3Vec3 p1, b3Vec3 d1, b3Vec3 p2, b3Vec3 d2)
{
    b3SegmentDistanceResult result = default;
    b3LineDistance_internal(ref result, p1, d1, p2, d2);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3LineDistance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3LineDistance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SegmentDistanceResult b3LineDistance(b3Vec3 p1, b3Vec3 d1, b3Vec3 p2, b3Vec3 d2);
#endif

#if WEB
public static b3SegmentDistanceResult b3SegmentDistance(b3Vec3 p1, b3Vec3 q1, b3Vec3 p2, b3Vec3 q2)
{
    b3SegmentDistanceResult result = default;
    b3SegmentDistance_internal(ref result, p1, q1, p2, q2);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SegmentDistance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SegmentDistance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SegmentDistanceResult b3SegmentDistance(b3Vec3 p1, b3Vec3 q1, b3Vec3 p2, b3Vec3 q2);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidFloat", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidFloat_native(float a);
public static bool b3IsValidFloat(float a) => b3IsValidFloat_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidFloat", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidFloat", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidFloat(float a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidVec3", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidVec3_native(b3Vec3 a);
public static bool b3IsValidVec3(b3Vec3 a) => b3IsValidVec3_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidVec3", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidVec3", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidVec3(b3Vec3 a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidQuat", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidQuat_native(b3Quat q);
public static bool b3IsValidQuat(b3Quat q) => b3IsValidQuat_native(q) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidQuat", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidQuat", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidQuat(b3Quat q);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidTransform", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidTransform_native(b3Transform a);
public static bool b3IsValidTransform(b3Transform a) => b3IsValidTransform_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidTransform", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidTransform", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidTransform(b3Transform a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidMatrix3", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidMatrix3_native(b3Matrix3 a);
public static bool b3IsValidMatrix3(b3Matrix3 a) => b3IsValidMatrix3_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidMatrix3", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidMatrix3", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidMatrix3(b3Matrix3 a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidAABB", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidAABB_native(b3AABB a);
public static bool b3IsValidAABB(b3AABB a) => b3IsValidAABB_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidAABB(b3AABB a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsBoundedAABB", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsBoundedAABB_native(b3AABB a);
public static bool b3IsBoundedAABB(b3AABB a) => b3IsBoundedAABB_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsBoundedAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsBoundedAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsBoundedAABB(b3AABB a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsSaneAABB", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsSaneAABB_native(b3AABB a);
public static bool b3IsSaneAABB(b3AABB a) => b3IsSaneAABB_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsSaneAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsSaneAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsSaneAABB(b3AABB a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidPlane", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidPlane_native(b3Plane a);
public static bool b3IsValidPlane(b3Plane a) => b3IsValidPlane_native(a) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidPlane", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidPlane", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidPlane(b3Plane a);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidPosition", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidPosition_native(b3Vec3 p);
public static bool b3IsValidPosition(b3Vec3 p) => b3IsValidPosition_native(p) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidPosition", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidPosition", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidPosition(b3Vec3 p);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidWorldTransform", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidWorldTransform_native(b3Transform t);
public static bool b3IsValidWorldTransform(b3Transform t) => b3IsValidWorldTransform_native(t) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidWorldTransform", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidWorldTransform", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidWorldTransform(b3Transform t);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SetLengthUnitsPerMeter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SetLengthUnitsPerMeter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SetLengthUnitsPerMeter(float lengthUnits);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetLengthUnitsPerMeter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetLengthUnitsPerMeter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3GetLengthUnitsPerMeter();

[StructLayout(LayoutKind.Sequential)]
public struct b3WorldId
{
    public ushort index1;
    public ushort generation;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyId
{
    public int index1;
    public ushort world0;
    public ushort generation;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ShapeId
{
    public int index1;
    public ushort world0;
    public ushort generation;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3JointId
{
    public int index1;
    public ushort world0;
    public ushort generation;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ContactId
{
    public int index1;
    public ushort world0;
    public short padding;
    public uint generation;
}
public enum b3TaskType
{
    b3_taskPairs,
    b3_taskCollide,
    b3_taskTreeRebuild,
    b3_taskIslandSplit,
    b3_taskSolver,
    b3_taskFinalize,
    b3_taskContinuous,
    b3_taskSensors,
    b3_taskTypeCount,
}
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetTaskTypeName", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetTaskTypeName", CallingConvention = CallingConvention.Cdecl)]
#endif
private static extern IntPtr b3GetTaskTypeName_native(b3TaskType type);

public static string b3GetTaskTypeName(b3TaskType type)
{
    IntPtr ptr = b3GetTaskTypeName_native(type);
    if (ptr == IntPtr.Zero)
        return "";

    // Manual UTF-8 to string conversion to avoid marshalling corruption
    try
    {
        return Marshal.PtrToStringUTF8(ptr) ?? "";
    }
    catch
    {
        // Fallback in case of any marshalling issues
        return "";
    }
}

[StructLayout(LayoutKind.Sequential)]
public struct b3Task
{
    public IntPtr fcn;
    public void* context;
    public b3TaskType type;
#if WEB
    private byte _deferred;
    public bool deferred { get => _deferred != 0; set => _deferred = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool deferred;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3TaskBatch
{
    public b3Task* tasks;
    public int count;
    public b3Task* joinTasks;
    public int joinCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Capacity
{
    public int staticShapeCount;
    public int dynamicShapeCount;
    public int staticBodyCount;
    public int dynamicBodyCount;
    public int contactCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3WorldDef
{
    public b3Vec3 gravity;
    public float restitutionThreshold;
    public int restitutionIterations;
#if WEB
    private byte _enableRestitutionPropagation;
    public bool enableRestitutionPropagation { get => _enableRestitutionPropagation != 0; set => _enableRestitutionPropagation = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableRestitutionPropagation;
#endif
    public float hitEventThreshold;
    public float contactHertz;
    public float contactDampingRatio;
    public float contactSpeed;
    public float maximumLinearSpeed;
    public float isotropicInertiaTolerance;
    public IntPtr frictionCallback;
    public IntPtr restitutionCallback;
#if WEB
    private byte _enableSleep;
    public bool enableSleep { get => _enableSleep != 0; set => _enableSleep = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSleep;
#endif
#if WEB
    private byte _enableContinuous;
    public bool enableContinuous { get => _enableContinuous != 0; set => _enableContinuous = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableContinuous;
#endif
    public uint workerCount;
    public IntPtr enqueueTask;
    public IntPtr finishTask;
    public void* userTaskContext;
    public void* userData;
    public IntPtr createDebugShape;
    public IntPtr destroyDebugShape;
    public void* userDebugShapeContext;
    public b3Capacity capacity;
    public int internalValue;
}
#if WEB
public static b3WorldDef b3DefaultWorldDef()
{
    b3WorldDef result = default;
    b3DefaultWorldDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultWorldDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultWorldDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WorldDef b3DefaultWorldDef();
#endif

public enum b3BodyType
{
    b3_staticBody = 0,
    b3_kinematicBody = 1,
    b3_dynamicBody = 2,
    b3_bodyTypeCount,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyDef
{
    public b3BodyType type;
    public b3Vec3 position;
    public b3Quat rotation;
    public b3Vec3 linearVelocity;
    public b3Vec3 angularVelocity;
    public float linearDamping;
    public float angularDamping;
    public float gravityScale;
    public float sleepThreshold;
    public float safetyFactor;
#if WEB
    private IntPtr _name;
    public string name { get => Marshal.PtrToStringAnsi(_name);  set { if (_name != IntPtr.Zero) { Marshal.FreeHGlobal(_name); _name = IntPtr.Zero; } if (value != null) { _name = Marshal.StringToHGlobalAnsi(value); } } }
#else
    [M(U.LPUTF8Str)] public string name;
#endif
    public void* userData;
#if WEB
    private byte _fixedRotation;
    public bool fixedRotation { get => _fixedRotation != 0; set => _fixedRotation = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool fixedRotation;
#endif
#if WEB
    private byte _enableSleep;
    public bool enableSleep { get => _enableSleep != 0; set => _enableSleep = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSleep;
#endif
#if WEB
    private byte _isAwake;
    public bool isAwake { get => _isAwake != 0; set => _isAwake = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool isAwake;
#endif
#if WEB
    private byte _isBullet;
    public bool isBullet { get => _isBullet != 0; set => _isBullet = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool isBullet;
#endif
#if WEB
    private byte _isEnabled;
    public bool isEnabled { get => _isEnabled != 0; set => _isEnabled = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool isEnabled;
#endif
#if WEB
    private byte _allowFastRotation;
    public bool allowFastRotation { get => _allowFastRotation != 0; set => _allowFastRotation = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool allowFastRotation;
#endif
#if WEB
    private byte _enableContactRecycling;
    public bool enableContactRecycling { get => _enableContactRecycling != 0; set => _enableContactRecycling = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableContactRecycling;
#endif
    public int internalValue;
}
#if WEB
public static b3BodyDef b3DefaultBodyDef()
{
    b3BodyDef result = default;
    b3DefaultBodyDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultBodyDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultBodyDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyDef b3DefaultBodyDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3Filter
{
    public ulong categoryBits;
    public ulong maskBits;
    public int groupIndex;
}
#if WEB
public static b3Filter b3DefaultFilter()
{
    b3Filter result = default;
    b3DefaultFilter_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultFilter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultFilter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Filter b3DefaultFilter();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3SurfaceMaterial
{
    public float friction;
    public float restitution;
    public float rollingResistance;
    public b3Vec3 tangentVelocity;
    public ulong userMaterialId;
    public uint customColor;
    public uint padding;
}
#if WEB
public static b3SurfaceMaterial b3DefaultSurfaceMaterial()
{
    b3SurfaceMaterial result = default;
    b3DefaultSurfaceMaterial_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SurfaceMaterial b3DefaultSurfaceMaterial();
#endif

public enum b3ShapeType
{
    b3_capsuleShape,
    b3_compoundShape,
    b3_heightShape,
    b3_hullShape,
    b3_meshShape,
    b3_sphereShape,
    b3_shapeTypeCount,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ShapeDef
{
#if WEB
    private IntPtr _name;
    public string name { get => Marshal.PtrToStringAnsi(_name);  set { if (_name != IntPtr.Zero) { Marshal.FreeHGlobal(_name); _name = IntPtr.Zero; } if (value != null) { _name = Marshal.StringToHGlobalAnsi(value); } } }
#else
    [M(U.LPUTF8Str)] public string name;
#endif
    public void* userData;
    public b3SurfaceMaterial* materials;
    public int materialCount;
    public b3SurfaceMaterial baseMaterial;
    public float density;
    public float explosionScale;
    public b3Filter filter;
#if WEB
    private byte _enableCustomFiltering;
    public bool enableCustomFiltering { get => _enableCustomFiltering != 0; set => _enableCustomFiltering = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableCustomFiltering;
#endif
#if WEB
    private byte _isSensor;
    public bool isSensor { get => _isSensor != 0; set => _isSensor = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool isSensor;
#endif
#if WEB
    private byte _enableSensorEvents;
    public bool enableSensorEvents { get => _enableSensorEvents != 0; set => _enableSensorEvents = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSensorEvents;
#endif
#if WEB
    private byte _enableContactEvents;
    public bool enableContactEvents { get => _enableContactEvents != 0; set => _enableContactEvents = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableContactEvents;
#endif
#if WEB
    private byte _enableHitEvents;
    public bool enableHitEvents { get => _enableHitEvents != 0; set => _enableHitEvents = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableHitEvents;
#endif
#if WEB
    private byte _enablePreSolveEvents;
    public bool enablePreSolveEvents { get => _enablePreSolveEvents != 0; set => _enablePreSolveEvents = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enablePreSolveEvents;
#endif
#if WEB
    private byte _invokeContactCreation;
    public bool invokeContactCreation { get => _invokeContactCreation != 0; set => _invokeContactCreation = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool invokeContactCreation;
#endif
#if WEB
    private byte _updateBodyMass;
    public bool updateBodyMass { get => _updateBodyMass != 0; set => _updateBodyMass = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool updateBodyMass;
#endif
#if WEB
    private byte _enableSpeculativeContact;
    public bool enableSpeculativeContact { get => _enableSpeculativeContact != 0; set => _enableSpeculativeContact = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSpeculativeContact;
#endif
    public int internalValue;
}
#if WEB
public static b3ShapeDef b3DefaultShapeDef()
{
    b3ShapeDef result = default;
    b3DefaultShapeDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultShapeDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultShapeDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeDef b3DefaultShapeDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3Profile
{
    public float step;
    public float pairs;
    public float collide;
    public float solve;
    public float solverSetup;
    public float constraints;
    public float prepareConstraints;
    public float integrateVelocities;
    public float warmStart;
    public float solveImpulses;
    public float integratePositions;
    public float relaxImpulses;
    public float restitution;
    public float storeImpulses;
    public float splitIslands;
    public float transforms;
    public float sensorHits;
    public float jointEvents;
    public float hitEvents;
    public float refit;
    public float bullets;
    public float sleepIslands;
    public float sensors;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Counters
{
    public long byteCount;
    public int bodyCount;
    public int shapeCount;
    public int contactCount;
    public int jointCount;
    public int islandCount;
    public int stackUsed;
    public int arenaCapacity;
    public int staticTreeHeight;
    public int treeHeight;
    public int satCallCount;
    public int satCacheHitCount;
    public int taskCount;
    public int enqueueCount;
    #pragma warning disable 169
    public struct colorCountsCollection
    {
        public ref int this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 24)[index];
        private int _item0;
        private int _item1;
        private int _item2;
        private int _item3;
        private int _item4;
        private int _item5;
        private int _item6;
        private int _item7;
        private int _item8;
        private int _item9;
        private int _item10;
        private int _item11;
        private int _item12;
        private int _item13;
        private int _item14;
        private int _item15;
        private int _item16;
        private int _item17;
        private int _item18;
        private int _item19;
        private int _item20;
        private int _item21;
        private int _item22;
        private int _item23;
    }
    #pragma warning restore 169
    public colorCountsCollection colorCounts;
    #pragma warning disable 169
    public struct manifoldCountsCollection
    {
        public ref int this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private int _item0;
        private int _item1;
        private int _item2;
        private int _item3;
        private int _item4;
        private int _item5;
        private int _item6;
        private int _item7;
    }
    #pragma warning restore 169
    public manifoldCountsCollection manifoldCounts;
    public int awakeContactCount;
    public int recycledContactCount;
    public int distanceIterations;
    public int pushBackIterations;
    public int rootIterations;
}
public enum b3JointType
{
    b3_parallelJoint,
    b3_distanceJoint,
    b3_filterJoint,
    b3_motorJoint,
    b3_prismaticJoint,
    b3_revoluteJoint,
    b3_sphericalJoint,
    b3_weldJoint,
    b3_wheelJoint,
    b3_moverJoint,
    b3_pogoJoint,
    b3_motionLockJoint,
    b3_tireJoint,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3JointDef
{
    public void* userData;
    public b3BodyId bodyIdA;
    public b3BodyId bodyIdB;
    public b3Transform localFrameA;
    public b3Transform localFrameB;
    public float forceThreshold;
    public float torqueThreshold;
    public float constraintHertz;
    public float constraintDampingRatio;
    public float drawScale;
#if WEB
    private byte _collideConnected;
    public bool collideConnected { get => _collideConnected != 0; set => _collideConnected = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool collideConnected;
#endif
    public int internalValue;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3DistanceJointDef
{
    public b3JointDef _base;
    public float length;
#if WEB
    private byte _enableSpring;
    public bool enableSpring { get => _enableSpring != 0; set => _enableSpring = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSpring;
#endif
    public float lowerSpringForce;
    public float upperSpringForce;
    public float hertz;
    public float dampingRatio;
#if WEB
    private byte _enableLimit;
    public bool enableLimit { get => _enableLimit != 0; set => _enableLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableLimit;
#endif
    public float minLength;
    public float maxLength;
#if WEB
    private byte _enableMotor;
    public bool enableMotor { get => _enableMotor != 0; set => _enableMotor = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableMotor;
#endif
    public float maxMotorForce;
    public float motorSpeed;
}
#if WEB
public static b3DistanceJointDef b3DefaultDistanceJointDef()
{
    b3DistanceJointDef result = default;
    b3DefaultDistanceJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultDistanceJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultDistanceJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3DistanceJointDef b3DefaultDistanceJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3MotorJointDef
{
    public b3JointDef _base;
    public b3Vec3 linearVelocity;
    public float maxVelocityForce;
    public b3Vec3 angularVelocity;
    public float maxVelocityTorque;
    public float linearHertz;
    public float linearDampingRatio;
    public float maxSpringForce;
    public float angularHertz;
    public float angularDampingRatio;
    public float maxSpringTorque;
}
#if WEB
public static b3MotorJointDef b3DefaultMotorJointDef()
{
    b3MotorJointDef result = default;
    b3DefaultMotorJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultMotorJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultMotorJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MotorJointDef b3DefaultMotorJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3MoverJointDef
{
    public b3JointDef _base;
    public b3Vec3 linearVelocity;
    public float maxForce;
}
#if WEB
public static b3MoverJointDef b3DefaultMoverJointDef()
{
    b3MoverJointDef result = default;
    b3DefaultMoverJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultMoverJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultMoverJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MoverJointDef b3DefaultMoverJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3PogoJointDef
{
    public b3JointDef _base;
    public b3Vec3 normal;
    public float hertz;
    public float dampingRatio;
    public float restLength;
    public float maxTensionForce;
    public float maxCompressionForce;
    public float impulse;
    public float velocity;
}
#if WEB
public static b3PogoJointDef b3DefaultPogoJointDef()
{
    b3PogoJointDef result = default;
    b3DefaultPogoJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultPogoJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultPogoJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3PogoJointDef b3DefaultPogoJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3FilterJointDef
{
    public b3JointDef _base;
}
#if WEB
public static b3FilterJointDef b3DefaultFilterJointDef()
{
    b3FilterJointDef result = default;
    b3DefaultFilterJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultFilterJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultFilterJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3FilterJointDef b3DefaultFilterJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3ParallelJointDef
{
    public b3JointDef _base;
    public float hertz;
    public float dampingRatio;
    public float maxTorque;
}
#if WEB
public static b3ParallelJointDef b3DefaultParallelJointDef()
{
    b3ParallelJointDef result = default;
    b3DefaultParallelJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultParallelJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultParallelJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ParallelJointDef b3DefaultParallelJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3MotionLockJointDef
{
    public b3JointDef _base;
#if WEB
    private byte _lockLinearX;
    public bool lockLinearX { get => _lockLinearX != 0; set => _lockLinearX = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool lockLinearX;
#endif
#if WEB
    private byte _lockLinearY;
    public bool lockLinearY { get => _lockLinearY != 0; set => _lockLinearY = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool lockLinearY;
#endif
#if WEB
    private byte _lockLinearZ;
    public bool lockLinearZ { get => _lockLinearZ != 0; set => _lockLinearZ = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool lockLinearZ;
#endif
#if WEB
    private byte _lockAngularXY;
    public bool lockAngularXY { get => _lockAngularXY != 0; set => _lockAngularXY = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool lockAngularXY;
#endif
}
#if WEB
public static b3MotionLockJointDef b3DefaultMotionLockJointDef()
{
    b3MotionLockJointDef result = default;
    b3DefaultMotionLockJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultMotionLockJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultMotionLockJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MotionLockJointDef b3DefaultMotionLockJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3PrismaticJointDef
{
    public b3JointDef _base;
#if WEB
    private byte _enableSpring;
    public bool enableSpring { get => _enableSpring != 0; set => _enableSpring = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSpring;
#endif
    public float hertz;
    public float dampingRatio;
    public float targetTranslation;
#if WEB
    private byte _enableLimit;
    public bool enableLimit { get => _enableLimit != 0; set => _enableLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableLimit;
#endif
    public float lowerTranslation;
    public float upperTranslation;
#if WEB
    private byte _enableMotor;
    public bool enableMotor { get => _enableMotor != 0; set => _enableMotor = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableMotor;
#endif
    public float maxMotorForce;
    public float motorSpeed;
}
#if WEB
public static b3PrismaticJointDef b3DefaultPrismaticJointDef()
{
    b3PrismaticJointDef result = default;
    b3DefaultPrismaticJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultPrismaticJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultPrismaticJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3PrismaticJointDef b3DefaultPrismaticJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3RevoluteJointDef
{
    public b3JointDef _base;
    public float targetAngle;
#if WEB
    private byte _enableSpring;
    public bool enableSpring { get => _enableSpring != 0; set => _enableSpring = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSpring;
#endif
    public float hertz;
    public float dampingRatio;
#if WEB
    private byte _enableLimit;
    public bool enableLimit { get => _enableLimit != 0; set => _enableLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableLimit;
#endif
    public float lowerAngle;
    public float upperAngle;
#if WEB
    private byte _enableMotor;
    public bool enableMotor { get => _enableMotor != 0; set => _enableMotor = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableMotor;
#endif
    public float maxMotorTorque;
    public float motorSpeed;
}
#if WEB
public static b3RevoluteJointDef b3DefaultRevoluteJointDef()
{
    b3RevoluteJointDef result = default;
    b3DefaultRevoluteJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultRevoluteJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultRevoluteJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3RevoluteJointDef b3DefaultRevoluteJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3SphericalJointDef
{
    public b3JointDef _base;
#if WEB
    private byte _enableSpring;
    public bool enableSpring { get => _enableSpring != 0; set => _enableSpring = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSpring;
#endif
    public float hertz;
    public float dampingRatio;
    public b3Quat targetRotation;
#if WEB
    private byte _enableConeLimit;
    public bool enableConeLimit { get => _enableConeLimit != 0; set => _enableConeLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableConeLimit;
#endif
    public float coneAngle;
#if WEB
    private byte _enableTwistLimit;
    public bool enableTwistLimit { get => _enableTwistLimit != 0; set => _enableTwistLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableTwistLimit;
#endif
    public float lowerTwistAngle;
    public float upperTwistAngle;
#if WEB
    private byte _enableMotor;
    public bool enableMotor { get => _enableMotor != 0; set => _enableMotor = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableMotor;
#endif
    public float maxMotorTorque;
    public b3Vec3 motorVelocity;
}
#if WEB
public static b3SphericalJointDef b3DefaultSphericalJointDef()
{
    b3SphericalJointDef result = default;
    b3DefaultSphericalJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultSphericalJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultSphericalJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SphericalJointDef b3DefaultSphericalJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3TireJointDef
{
    public b3JointDef _base;
    public b3Vec3 normal;
    public float radius;
    public float halfWidth;
    public float maxSuspensionLength;
    public float restLength;
    public float suspensionHertz;
    public float suspensionDampingRatio;
    public float bumpDampingRatio;
    public float maxSuspensionForce;
    public float bumpStopHertz;
    public float bumpStopDampingRatio;
    public float lateralFriction;
    public float rollingFriction;
    public float rollingResistance;
    public float brakeForce;
    public float tireForceHeight;
    public float suspensionImpulse;
    public float stopImpulse;
    public float lateralImpulse;
    public float rollingImpulse;
}
#if WEB
public static b3TireJointDef b3DefaultTireJointDef()
{
    b3TireJointDef result = default;
    b3DefaultTireJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultTireJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultTireJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TireJointDef b3DefaultTireJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3WeldJointDef
{
    public b3JointDef _base;
    public float linearHertz;
    public float angularHertz;
    public float linearDampingRatio;
    public float angularDampingRatio;
}
#if WEB
public static b3WeldJointDef b3DefaultWeldJointDef()
{
    b3WeldJointDef result = default;
    b3DefaultWeldJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultWeldJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultWeldJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WeldJointDef b3DefaultWeldJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3WheelJointDef
{
    public b3JointDef _base;
#if WEB
    private byte _enableSuspensionSpring;
    public bool enableSuspensionSpring { get => _enableSuspensionSpring != 0; set => _enableSuspensionSpring = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSuspensionSpring;
#endif
    public float suspensionHertz;
    public float suspensionDampingRatio;
#if WEB
    private byte _enableSuspensionLimit;
    public bool enableSuspensionLimit { get => _enableSuspensionLimit != 0; set => _enableSuspensionLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSuspensionLimit;
#endif
    public float lowerSuspensionLimit;
    public float upperSuspensionLimit;
#if WEB
    private byte _enableSpinMotor;
    public bool enableSpinMotor { get => _enableSpinMotor != 0; set => _enableSpinMotor = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSpinMotor;
#endif
    public float maxSpinTorque;
    public float spinSpeed;
#if WEB
    private byte _enableSteering;
    public bool enableSteering { get => _enableSteering != 0; set => _enableSteering = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSteering;
#endif
    public float steeringHertz;
    public float steeringDampingRatio;
    public float targetSteeringAngle;
    public float maxSteeringTorque;
#if WEB
    private byte _enableSteeringLimit;
    public bool enableSteeringLimit { get => _enableSteeringLimit != 0; set => _enableSteeringLimit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool enableSteeringLimit;
#endif
    public float lowerSteeringLimit;
    public float upperSteeringLimit;
}
#if WEB
public static b3WheelJointDef b3DefaultWheelJointDef()
{
    b3WheelJointDef result = default;
    b3DefaultWheelJointDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultWheelJointDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultWheelJointDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WheelJointDef b3DefaultWheelJointDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3ExplosionDef
{
    public ulong maskBits;
    public b3Vec3 position;
    public float radius;
    public float falloff;
    public float impulsePerArea;
}
#if WEB
public static b3ExplosionDef b3DefaultExplosionDef()
{
    b3ExplosionDef result = default;
    b3DefaultExplosionDef_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultExplosionDef", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultExplosionDef", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ExplosionDef b3DefaultExplosionDef();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3SensorBeginTouchEvent
{
    public b3ShapeId sensorShapeId;
    public b3ShapeId visitorShapeId;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3SensorEndTouchEvent
{
    public b3ShapeId sensorShapeId;
    public b3ShapeId visitorShapeId;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3SensorEvents
{
    public b3SensorBeginTouchEvent* beginEvents;
    public b3SensorEndTouchEvent* endEvents;
    public int beginCount;
    public int endCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ContactBeginTouchEvent
{
    public b3ShapeId shapeIdA;
    public b3ShapeId shapeIdB;
    public b3ContactId contactId;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ContactEndTouchEvent
{
    public b3ShapeId shapeIdA;
    public b3ShapeId shapeIdB;
    public b3ContactId contactId;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ContactHitEvent
{
    public b3ShapeId shapeIdA;
    public b3ShapeId shapeIdB;
    public b3ContactId contactId;
    public b3Vec3 point;
    public b3Vec3 normal;
    public float approachSpeed;
    public ulong userMaterialIdA;
    public ulong userMaterialIdB;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ContactEvents
{
    public b3ContactBeginTouchEvent* beginEvents;
    public b3ContactEndTouchEvent* endEvents;
    public b3ContactHitEvent* hitEvents;
    public int beginCount;
    public int endCount;
    public int hitCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyMoveEvent
{
    public void* userData;
    public b3Transform transform;
    public b3BodyId bodyId;
#if WEB
    private byte _fellAsleep;
    public bool fellAsleep { get => _fellAsleep != 0; set => _fellAsleep = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool fellAsleep;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyEvents
{
    public b3BodyMoveEvent* moveEvents;
    public int moveCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3JointEvent
{
    public b3JointId jointId;
    public void* userData;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3JointEvents
{
    public b3JointEvent* jointEvents;
    public int count;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ContactData
{
    public b3ContactId contactId;
    public b3ShapeId shapeIdA;
    public b3ShapeId shapeIdB;
    public b3Manifold* manifolds;
    public int manifoldCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3QueryFilter
{
    public ulong categoryBits;
    public ulong maskBits;
    public ulong id;
#if WEB
    private IntPtr _name;
    public string name { get => Marshal.PtrToStringAnsi(_name);  set { if (_name != IntPtr.Zero) { Marshal.FreeHGlobal(_name); _name = IntPtr.Zero; } if (value != null) { _name = Marshal.StringToHGlobalAnsi(value); } } }
#else
    [M(U.LPUTF8Str)] public string name;
#endif
}
#if WEB
public static b3QueryFilter b3DefaultQueryFilter()
{
    b3QueryFilter result = default;
    b3DefaultQueryFilter_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultQueryFilter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultQueryFilter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3QueryFilter b3DefaultQueryFilter();
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3RayCastInput
{
    public b3Vec3 origin;
    public b3Vec3 translation;
    public float maxFraction;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3RayResult
{
    public b3ShapeId shapeId;
    public b3Vec3 point;
    public b3Vec3 normal;
    public ulong userMaterialId;
    public float fraction;
    public int triangleIndex;
    public int childIndex;
    public int nodeVisits;
    public int leafVisits;
#if WEB
    private byte _hit;
    public bool hit { get => _hit != 0; set => _hit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool hit;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ShapeProxy
{
    public b3Vec3* points;
    public int count;
    public float radius;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ShapeCastInput
{
    public b3ShapeProxy proxy;
    public b3Vec3 translation;
    public float maxFraction;
#if WEB
    private byte _canEncroach;
    public bool canEncroach { get => _canEncroach != 0; set => _canEncroach = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool canEncroach;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BoxCastInput
{
    public b3AABB box;
    public b3Vec3 translation;
    public float maxFraction;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CastOutput
{
    public b3Vec3 normal;
    public b3Vec3 point;
    public float fraction;
    public int iterations;
    public int triangleIndex;
    public int childIndex;
    public int materialIndex;
#if WEB
    private byte _hit;
    public bool hit { get => _hit != 0; set => _hit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool hit;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyCastResult
{
    public b3ShapeId shapeId;
    public b3Vec3 point;
    public b3Vec3 normal;
    public float fraction;
    public int triangleIndex;
    public ulong userMaterialId;
    public int iterations;
#if WEB
    private byte _hit;
    public bool hit { get => _hit != 0; set => _hit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool hit;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3SimplexCache
{
    public float metric;
    public ushort count;
    #pragma warning disable 169
    public struct indexACollection
    {
        public ref byte this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private byte _item0;
        private byte _item1;
        private byte _item2;
        private byte _item3;
    }
    #pragma warning restore 169
    public indexACollection indexA;
    #pragma warning disable 169
    public struct indexBCollection
    {
        public ref byte this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private byte _item0;
        private byte _item1;
        private byte _item2;
        private byte _item3;
    }
    #pragma warning restore 169
    public indexBCollection indexB;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ShapeCastPairInput
{
    public b3ShapeProxy proxyA;
    public b3ShapeProxy proxyB;
    public b3Transform transform;
    public b3Vec3 translationB;
    public float maxFraction;
#if WEB
    private byte _canEncroach;
    public bool canEncroach { get => _canEncroach != 0; set => _canEncroach = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool canEncroach;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3DistanceInput
{
    public b3ShapeProxy proxyA;
    public b3ShapeProxy proxyB;
    public b3Transform transform;
#if WEB
    private byte _useRadii;
    public bool useRadii { get => _useRadii != 0; set => _useRadii = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool useRadii;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3DistanceOutput
{
    public b3Vec3 pointA;
    public b3Vec3 pointB;
    public b3Vec3 normal;
    public float distance;
    public int iterations;
    public int simplexCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3SimplexVertex
{
    public b3Vec3 wA;
    public b3Vec3 wB;
    public b3Vec3 w;
    public float a;
    public int indexA;
    public int indexB;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Simplex
{
    #pragma warning disable 169
    public struct verticesCollection
    {
        public ref b3SimplexVertex this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private b3SimplexVertex _item0;
        private b3SimplexVertex _item1;
        private b3SimplexVertex _item2;
        private b3SimplexVertex _item3;
    }
    #pragma warning restore 169
    public verticesCollection vertices;
    public int count;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Sweep
{
    public b3Vec3 localCenter;
    public b3Vec3 c1;
    public b3Vec3 c2;
    public b3Quat q1;
    public b3Quat q2;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3TOIInput
{
    public b3ShapeProxy proxyA;
    public b3ShapeProxy proxyB;
    public b3Sweep sweepA;
    public b3Sweep sweepB;
    public float maxFraction;
}
public enum b3TOIState
{
    b3_toiStateUnknown,
    b3_toiStateFailed,
    b3_toiStateOverlapped,
    b3_toiStateHit,
    b3_toiStateSeparated,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3TOIOutput
{
    public b3TOIState state;
    public b3Vec3 point;
    public b3Vec3 normal;
    public float fraction;
    public float distance;
    public int distanceIterations;
    public int pushBackIterations;
    public int rootIterations;
#if WEB
    private byte _usedFallback;
    public bool usedFallback { get => _usedFallback != 0; set => _usedFallback = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool usedFallback;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3TreeNode
{
    public b3AABB aabb;
    public uint flagIndex;
    public int heightOrShapeIndex; // union { height; shapeIndex; }
}
[StructLayout(LayoutKind.Sequential)]
public struct b3TreeProxy
{
    public ulong userData;
    public ulong categoryBits;
    public int node;
    public int next;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3DynamicTree
{
    public ulong version;
    public b3TreeNode* nodes;
    public int* parents;
    public b3TreeProxy* proxies;
    public int nodeEnd;
    public int nodeCapacity;
    public int pairFreeList;
    public int proxyCount;
    public int proxyCapacity;
    public int proxyFreeList;
    public b3TreeNode* swapNodes;
    public int* leafIndices;
    public b3TreeNode* leafNodes;
    public b3AABB* leafBoxes;
    public b3Vec3* leafCenters;
    public int* binIndices;
    public int rebuildCapacity;
#if WEB
    private byte _dfsOrdered;
    public bool dfsOrdered { get => _dfsOrdered != 0; set => _dfsOrdered = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool dfsOrdered;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3TreeStats
{
    public int nodeVisits;
    public int leafVisits;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3PlaneResult
{
    public b3Plane plane;
    public b3Vec3 point;
    public int triangleIndex;
    public int childIndex;
    public int materialIndex;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CollisionPlane
{
    public b3Plane plane;
    public float pushLimit;
    public float push;
#if WEB
    private byte _clipVelocity;
    public bool clipVelocity { get => _clipVelocity != 0; set => _clipVelocity = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool clipVelocity;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3PlaneSolverResult
{
    public b3Vec3 delta;
    public int iterationCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyPlaneResult
{
    public b3ShapeId shapeId;
    public b3PlaneResult result;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BodyTOIResult
{
    public b3Vec3 point;
    public b3Vec3 normal;
    public float fraction;
    public b3ShapeId shapeId;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3MassData
{
    public float mass;
    public b3Vec3 center;
    public b3Matrix3 inertia;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Sphere
{
    public b3Vec3 center;
    public float radius;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Capsule
{
    public b3Vec3 center1;
    public b3Vec3 center2;
    public float radius;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3HullVertex
{
    public byte edge;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3HullHalfEdge
{
    public byte next;
    public byte twin;
    public byte origin;
    public byte face;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3HullFace
{
    public byte edge;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3HullData
{
    public ulong version;
    public ulong hash;
    public b3AABB aabb;
    public float surfaceArea;
    public float volume;
    public float innerRadius;
    public b3Vec3 center;
    public b3Matrix3 centralInertia;
    public int vertexCount;
    public int vertexOffset;
    public int pointOffset;
    public int edgeCount;
    public int edgeOffset;
    public int faceCount;
    public int planeOffset;
    public int faceOffset;
    public int soaVertexOffset;
    public int soaNormalOffset;
    public int edgeCosineOffset;
    public int byteCount;
    public int padding;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3BoxHull
{
    public b3HullData _base;
    #pragma warning disable 169
    public struct boxVerticesCollection
    {
        public ref b3HullVertex this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private b3HullVertex _item0;
        private b3HullVertex _item1;
        private b3HullVertex _item2;
        private b3HullVertex _item3;
        private b3HullVertex _item4;
        private b3HullVertex _item5;
        private b3HullVertex _item6;
        private b3HullVertex _item7;
    }
    #pragma warning restore 169
    public boxVerticesCollection boxVertices;
    #pragma warning disable 169
    public struct boxPointsCollection
    {
        public ref b3Vec3 this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private b3Vec3 _item0;
        private b3Vec3 _item1;
        private b3Vec3 _item2;
        private b3Vec3 _item3;
        private b3Vec3 _item4;
        private b3Vec3 _item5;
        private b3Vec3 _item6;
        private b3Vec3 _item7;
    }
    #pragma warning restore 169
    public boxPointsCollection boxPoints;
    #pragma warning disable 169
    public struct boxEdgesCollection
    {
        public ref b3HullHalfEdge this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 24)[index];
        private b3HullHalfEdge _item0;
        private b3HullHalfEdge _item1;
        private b3HullHalfEdge _item2;
        private b3HullHalfEdge _item3;
        private b3HullHalfEdge _item4;
        private b3HullHalfEdge _item5;
        private b3HullHalfEdge _item6;
        private b3HullHalfEdge _item7;
        private b3HullHalfEdge _item8;
        private b3HullHalfEdge _item9;
        private b3HullHalfEdge _item10;
        private b3HullHalfEdge _item11;
        private b3HullHalfEdge _item12;
        private b3HullHalfEdge _item13;
        private b3HullHalfEdge _item14;
        private b3HullHalfEdge _item15;
        private b3HullHalfEdge _item16;
        private b3HullHalfEdge _item17;
        private b3HullHalfEdge _item18;
        private b3HullHalfEdge _item19;
        private b3HullHalfEdge _item20;
        private b3HullHalfEdge _item21;
        private b3HullHalfEdge _item22;
        private b3HullHalfEdge _item23;
    }
    #pragma warning restore 169
    public boxEdgesCollection boxEdges;
    #pragma warning disable 169
    public struct boxPlanesCollection
    {
        public ref b3Plane this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 6)[index];
        private b3Plane _item0;
        private b3Plane _item1;
        private b3Plane _item2;
        private b3Plane _item3;
        private b3Plane _item4;
        private b3Plane _item5;
    }
    #pragma warning restore 169
    public boxPlanesCollection boxPlanes;
    #pragma warning disable 169
    public struct boxFacesCollection
    {
        public ref b3HullFace this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 6)[index];
        private b3HullFace _item0;
        private b3HullFace _item1;
        private b3HullFace _item2;
        private b3HullFace _item3;
        private b3HullFace _item4;
        private b3HullFace _item5;
    }
    #pragma warning restore 169
    public boxFacesCollection boxFaces;
    #pragma warning disable 169
    public struct paddingCollection
    {
        public ref byte this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private byte _item0;
        private byte _item1;
    }
    #pragma warning restore 169
    public paddingCollection padding;
    #pragma warning disable 169
    public struct vxCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
    }
    #pragma warning restore 169
    public vxCollection vx;
    #pragma warning disable 169
    public struct vyCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
    }
    #pragma warning restore 169
    public vyCollection vy;
    #pragma warning disable 169
    public struct vzCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
    }
    #pragma warning restore 169
    public vzCollection vz;
    #pragma warning disable 169
    public struct nxCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
    }
    #pragma warning restore 169
    public nxCollection nx;
    #pragma warning disable 169
    public struct nyCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
    }
    #pragma warning restore 169
    public nyCollection ny;
    #pragma warning disable 169
    public struct nzCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
    }
    #pragma warning restore 169
    public nzCollection nz;
    #pragma warning disable 169
    public struct edgeCosinesCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 12)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
        private float _item8;
        private float _item9;
        private float _item10;
        private float _item11;
    }
    #pragma warning restore 169
    public edgeCosinesCollection edgeCosines;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3MeshDef
{
    public b3Vec3* vertices;
    public nuint stride;
    public int* indices;
    public byte* materialIndices;
    public float weldTolerance;
    public int vertexCount;
    public int triangleCount;
#if WEB
    private byte _weldVertices;
    public bool weldVertices { get => _weldVertices != 0; set => _weldVertices = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool weldVertices;
#endif
#if WEB
    private byte _useMedianSplit;
    public bool useMedianSplit { get => _useMedianSplit != 0; set => _useMedianSplit = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool useMedianSplit;
#endif
#if WEB
    private byte _identifyEdges;
    public bool identifyEdges { get => _identifyEdges != 0; set => _identifyEdges = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool identifyEdges;
#endif
#if WEB
    private byte _clockWiseWinding;
    public bool clockWiseWinding { get => _clockWiseWinding != 0; set => _clockWiseWinding = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool clockWiseWinding;
#endif
}
public enum b3MeshEdgeFlags
{
    b3_concaveEdge1 = 1,
    b3_concaveEdge2 = 2,
    b3_concaveEdge3 = 4,
    b3_inverseConcaveEdge1 = 16,
    b3_inverseConcaveEdge2 = 32,
    b3_inverseConcaveEdge3 = 64,
    b3_allConcaveEdges = 7,
    b3_flatEdge1 = 17,
    b3_flatEdge2 = 34,
    b3_flatEdge3 = 68,
    b3_allFlatEdges = 119,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3MeshTriangle
{
    public int index1;
    public int index2;
    public int index3;
}
public enum b3MeshVertexFlags
{
    b3_flatVertex = 1,
    b3_concaveVertex = 2,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3MeshNode
{
    public b3Vec3 lowerBound;
    public uint data; // union of bit-fields: bits 0-1 axis / type, bits 2-31 childOffset / triangleCount
    public b3Vec3 upperBound;
    public uint triangleOffset;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3MeshData
{
    public ulong version;
    public ulong hash;
    public int byteCount;
    public b3AABB bounds;
    public float surfaceArea;
    public int treeHeight;
    public int degenerateCount;
    public int nodeOffset;
    public int nodeCount;
    public int vertexOffset;
    public int vertexCount;
    public int triangleOffset;
    public int triangleCount;
    public int materialOffset;
    public int materialCount;
    public int flagsOffset;
    public int edgeAngleOffset;
    public int vertexFlagOffset;
    public int vertexRingOffset;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Mesh
{
    public b3MeshData* data;
    public b3Vec3 scale;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3HeightFieldDef
{
    public float* heights;
    public byte* materialIndices;
    public b3Vec3 scale;
    public int countX;
    public int countZ;
    public float globalMinimumHeight;
    public float globalMaximumHeight;
#if WEB
    private byte _clockwiseWinding;
    public bool clockwiseWinding { get => _clockwiseWinding != 0; set => _clockwiseWinding = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool clockwiseWinding;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3HeightFieldData
{
    public ulong version;
    public ulong hash;
    public int byteCount;
    public b3AABB aabb;
    public float minHeight;
    public float maxHeight;
    public float heightScale;
    public b3Vec3 scale;
    public int columnCount;
    public int rowCount;
    public int heightsOffset;
    public int materialOffset;
    public int flagsOffset;
    public int vertexFlagOffset;
    public byte clockwise;
    #pragma warning disable 169
    public struct paddingCollection
    {
        public ref byte this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private byte _item0;
        private byte _item1;
        private byte _item2;
    }
    #pragma warning restore 169
    public paddingCollection padding;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundCapsuleDef
{
    public b3Capsule capsule;
    public b3SurfaceMaterial material;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundHullDef
{
    public b3HullData* hull;
    public b3Transform transform;
    public b3SurfaceMaterial material;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundMeshDef
{
    public b3MeshData* meshData;
    public b3Transform transform;
    public b3Vec3 scale;
    public b3SurfaceMaterial* materials;
    public int materialCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundSphereDef
{
    public b3Sphere sphere;
    public b3SurfaceMaterial material;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundDef
{
    public b3CompoundCapsuleDef* capsules;
    public int capsuleCount;
    public b3CompoundHullDef* hulls;
    public int hullCount;
    public b3CompoundMeshDef* meshes;
    public int meshCount;
    public b3CompoundSphereDef* spheres;
    public int sphereCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundData
{
    public ulong version;
    public int byteCount;
    public b3AABB bounds;
    public int treeHeight;
    public int nodeOffset;
    public int nodeCount;
    public int materialOffset;
    public int materialCount;
    public int capsuleOffset;
    public int capsuleCount;
    public int hullOffset;
    public int hullCount;
    public int sharedHullCount;
    public int meshOffset;
    public int meshCount;
    public int sharedMeshCount;
    public int sphereOffset;
    public int sphereCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundCapsule
{
    public b3Capsule capsule;
    public ushort materialIndex;
    public ushort padding;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundHull
{
    public b3HullData* hull;
    public b3Transform transform;
    public ushort materialIndex;
    public ushort padding;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundMesh
{
    public b3MeshData* meshData;
    public b3Transform transform;
    public b3Vec3 scale;
    public ushort* materialIndices;
    public int materialCount;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3CompoundSphere
{
    public b3Sphere sphere;
    public ushort materialIndex;
    public ushort padding;
}
[StructLayout(LayoutKind.Explicit)]
public struct b3ChildShapeUnion
{
    [FieldOffset(0)] public b3Capsule capsule;
    [FieldOffset(0)] public b3HullData* hull;
    [FieldOffset(0)] public b3Mesh mesh;
    [FieldOffset(0)] public b3Sphere sphere;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ChildShape
{
    public b3ChildShapeUnion shape; // union { capsule; hull; mesh; sphere; }
    public b3Transform transform;
    public ushort* materialIndices;
    public int materialCount;
    public b3ShapeType type;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3ManifoldPoint
{
    public b3Vec3 anchorA;
    public b3Vec3 anchorB;
    public float separation;
    public float normalImpulse;
    public float totalNormalImpulse;
    public float normalVelocity;
    public float baseSeparation;
    public uint featureId;
    public int triangleIndex;
#if WEB
    private byte _persisted;
    public bool persisted { get => _persisted != 0; set => _persisted = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool persisted;
#endif
    public byte triangleFeature;
    public byte meshFlags;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3Manifold
{
    #pragma warning disable 169
    public struct pointsCollection
    {
        public ref b3ManifoldPoint this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private b3ManifoldPoint _item0;
        private b3ManifoldPoint _item1;
        private b3ManifoldPoint _item2;
        private b3ManifoldPoint _item3;
    }
    #pragma warning restore 169
    public pointsCollection points;
    public b3Vec3 normal;
    public float twistImpulse;
    public b3Vec3 frictionImpulse;
    public b3Vec3 rollingImpulse;
    public int pointCount;
}
public enum b3SeparatingFeature
{
    b3_invalidAxis = 0,
    b3_backsideAxis,
    b3_faceAxisA,
    b3_faceAxisB,
    b3_edgePairAxis,
    b3_closestPointsAxis,
    b3_manualFaceAxisA,
    b3_manualFaceAxisB,
    b3_manualEdgePairAxis,
}
public enum b3TriangleFeature
{
    b3_featureNone = 0,
    b3_featureTriangleFace,
    b3_featureHullFace,
    b3_featureEdge1,
    b3_featureEdge2,
    b3_featureEdge3,
    b3_featureVertex1,
    b3_featureVertex2,
    b3_featureVertex3,
}
public enum b3MeshContactFlags
{
    b3_meshContactHullFace = 1,
    b3_meshContactSnapped = 2,
    b3_meshContactDeep = 4,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3SATCache
{
    public float separation;
    public byte type;
    public byte indexA;
    public byte indexB;
    public byte hit;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3FeaturePair
{
    public byte owner1;
    public byte index1;
    public byte owner2;
    public byte index2;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3LocalManifoldPoint
{
    public b3Vec3 point;
    public float separation;
    public b3FeaturePair pair;
    public int triangleIndex;
    public byte triangleFeature;
    public byte meshFlags;
}
[StructLayout(LayoutKind.Sequential)]
public struct b3LocalManifold
{
    public b3Vec3 normal;
    public b3Vec3 triangleNormal;
    public b3LocalManifoldPoint* points;
    public int pointCount;
    public int triangleIndex;
    public b3TriangleFeature feature;
}
public enum b3HexColor
{
    b3_colorAliceBlue = 15792383,
    b3_colorAntiqueWhite = 16444375,
    b3_colorAqua = 65535,
    b3_colorAquamarine = 8388564,
    b3_colorAzure = 15794175,
    b3_colorBeige = 16119260,
    b3_colorBisque = 16770244,
    b3_colorBlack = 0,
    b3_colorBlanchedAlmond = 16772045,
    b3_colorBlue = 255,
    b3_colorBlueViolet = 9055202,
    b3_colorBrown = 10824234,
    b3_colorBurlywood = 14596231,
    b3_colorCadetBlue = 6266528,
    b3_colorChartreuse = 8388352,
    b3_colorChocolate = 13789470,
    b3_colorCoral = 16744272,
    b3_colorCornflowerBlue = 6591981,
    b3_colorCornsilk = 16775388,
    b3_colorCrimson = 14423100,
    b3_colorCyan = 65535,
    b3_colorDarkBlue = 139,
    b3_colorDarkCyan = 35723,
    b3_colorDarkGoldenRod = 12092939,
    b3_colorDarkGray = 11119017,
    b3_colorDarkGreen = 25600,
    b3_colorDarkKhaki = 12433259,
    b3_colorDarkMagenta = 9109643,
    b3_colorDarkOliveGreen = 5597999,
    b3_colorDarkOrange = 16747520,
    b3_colorDarkOrchid = 10040012,
    b3_colorDarkRed = 9109504,
    b3_colorDarkSalmon = 15308410,
    b3_colorDarkSeaGreen = 9419919,
    b3_colorDarkSlateBlue = 4734347,
    b3_colorDarkSlateGray = 3100495,
    b3_colorDarkTurquoise = 52945,
    b3_colorDarkViolet = 9699539,
    b3_colorDeepPink = 16716947,
    b3_colorDeepSkyBlue = 49151,
    b3_colorDimGray = 6908265,
    b3_colorDodgerBlue = 2003199,
    b3_colorFireBrick = 11674146,
    b3_colorFloralWhite = 16775920,
    b3_colorForestGreen = 2263842,
    b3_colorFuchsia = 16711935,
    b3_colorGainsboro = 14474460,
    b3_colorGhostWhite = 16316671,
    b3_colorGold = 16766720,
    b3_colorGoldenRod = 14329120,
    b3_colorGray = 8421504,
    b3_colorGreen = 32768,
    b3_colorGreenYellow = 11403055,
    b3_colorHoneyDew = 15794160,
    b3_colorHotPink = 16738740,
    b3_colorIndianRed = 13458524,
    b3_colorIndigo = 4915330,
    b3_colorIvory = 16777200,
    b3_colorKhaki = 15787660,
    b3_colorLavender = 15132410,
    b3_colorLavenderBlush = 16773365,
    b3_colorLawnGreen = 8190976,
    b3_colorLemonChiffon = 16775885,
    b3_colorLightBlue = 11393254,
    b3_colorLightCoral = 15761536,
    b3_colorLightCyan = 14745599,
    b3_colorLightGoldenRodYellow = 16448210,
    b3_colorLightGray = 13882323,
    b3_colorLightGreen = 9498256,
    b3_colorLightPink = 16758465,
    b3_colorLightSalmon = 16752762,
    b3_colorLightSeaGreen = 2142890,
    b3_colorLightSkyBlue = 8900346,
    b3_colorLightSlateGray = 7833753,
    b3_colorLightSteelBlue = 11584734,
    b3_colorLightYellow = 16777184,
    b3_colorLime = 65280,
    b3_colorLimeGreen = 3329330,
    b3_colorLinen = 16445670,
    b3_colorMagenta = 16711935,
    b3_colorMaroon = 8388608,
    b3_colorMediumAquaMarine = 6737322,
    b3_colorMediumBlue = 205,
    b3_colorMediumOrchid = 12211667,
    b3_colorMediumPurple = 9662683,
    b3_colorMediumSeaGreen = 3978097,
    b3_colorMediumSlateBlue = 8087790,
    b3_colorMediumSpringGreen = 64154,
    b3_colorMediumTurquoise = 4772300,
    b3_colorMediumVioletRed = 13047173,
    b3_colorMidnightBlue = 1644912,
    b3_colorMintCream = 16121850,
    b3_colorMistyRose = 16770273,
    b3_colorMoccasin = 16770229,
    b3_colorNavajoWhite = 16768685,
    b3_colorNavy = 128,
    b3_colorOldLace = 16643558,
    b3_colorOlive = 8421376,
    b3_colorOliveDrab = 7048739,
    b3_colorOrange = 16753920,
    b3_colorOrangeRed = 16729344,
    b3_colorOrchid = 14315734,
    b3_colorPaleGoldenRod = 15657130,
    b3_colorPaleGreen = 10025880,
    b3_colorPaleTurquoise = 11529966,
    b3_colorPaleVioletRed = 14381203,
    b3_colorPapayaWhip = 16773077,
    b3_colorPeachPuff = 16767673,
    b3_colorPeru = 13468991,
    b3_colorPink = 16761035,
    b3_colorPlum = 14524637,
    b3_colorPowderBlue = 11591910,
    b3_colorPurple = 8388736,
    b3_colorRebeccaPurple = 6697881,
    b3_colorRed = 16711680,
    b3_colorRosyBrown = 12357519,
    b3_colorRoyalBlue = 4286945,
    b3_colorSaddleBrown = 9127187,
    b3_colorSalmon = 16416882,
    b3_colorSandyBrown = 16032864,
    b3_colorSeaGreen = 3050327,
    b3_colorSeaShell = 16774638,
    b3_colorSienna = 10506797,
    b3_colorSilver = 12632256,
    b3_colorSkyBlue = 8900331,
    b3_colorSlateBlue = 6970061,
    b3_colorSlateGray = 7372944,
    b3_colorSnow = 16775930,
    b3_colorSpringGreen = 65407,
    b3_colorSteelBlue = 4620980,
    b3_colorTan = 13808780,
    b3_colorTeal = 32896,
    b3_colorThistle = 14204888,
    b3_colorTomato = 16737095,
    b3_colorTurquoise = 4251856,
    b3_colorViolet = 15631086,
    b3_colorWheat = 16113331,
    b3_colorWhite = 16777215,
    b3_colorWhiteSmoke = 16119285,
    b3_colorYellow = 16776960,
    b3_colorYellowGreen = 10145074,
    b3_colorBox2DRed = 14430514,
    b3_colorBox2DBlue = 3190463,
    b3_colorBox2DGreen = 9226532,
    b3_colorBox2DYellow = 16772748,
}
public enum b3DebugMaterial
{
    b3_debugMaterialDefault = 0,
    b3_debugMaterialMatte,
    b3_debugMaterialSoft,
    b3_debugMaterialDead,
    b3_debugMaterialGlossy,
    b3_debugMaterialMetallic,
}
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetGraphColor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetGraphColor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HexColor b3GetGraphColor(int index);

[StructLayout(LayoutKind.Sequential)]
public struct b3DebugShape
{
    public b3ShapeId shapeId;
    public b3ShapeType type;
    public void* shape; // union of shape pointers
}
[StructLayout(LayoutKind.Sequential)]
public struct b3DebugDraw
{
    public delegate* unmanaged<void*, b3Transform, b3HexColor, void*, void> DrawShapeFcn;
    public delegate* unmanaged<b3Vec3, b3Vec3, b3HexColor, void*, void> DrawSegmentFcn;
    public delegate* unmanaged<b3Transform, void*, void> DrawTransformFcn;
    public delegate* unmanaged<b3Vec3, float, b3HexColor, void*, void> DrawPointFcn;
    public delegate* unmanaged<b3Vec3, float, b3HexColor, float, void*, void> DrawSphereFcn;
    public delegate* unmanaged<b3Vec3, b3Vec3, float, b3HexColor, float, void*, void> DrawCapsuleFcn;
    public delegate* unmanaged<b3AABB, b3HexColor, void*, void> DrawBoundsFcn;
    public delegate* unmanaged<b3Vec3, b3Transform, b3HexColor, void*, void> DrawBoxFcn;
    public delegate* unmanaged<b3Vec3, byte*, b3HexColor, void*, void> DrawStringFcn;
    public b3AABB drawingBounds;
    public float forceScale;
    public float jointScale;
#if WEB
    private byte _drawShapes;
    public bool drawShapes { get => _drawShapes != 0; set => _drawShapes = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawShapes;
#endif
#if WEB
    private byte _drawJoints;
    public bool drawJoints { get => _drawJoints != 0; set => _drawJoints = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawJoints;
#endif
#if WEB
    private byte _drawJointExtras;
    public bool drawJointExtras { get => _drawJointExtras != 0; set => _drawJointExtras = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawJointExtras;
#endif
#if WEB
    private byte _drawBounds;
    public bool drawBounds { get => _drawBounds != 0; set => _drawBounds = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawBounds;
#endif
#if WEB
    private byte _drawMass;
    public bool drawMass { get => _drawMass != 0; set => _drawMass = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawMass;
#endif
#if WEB
    private byte _drawSleep;
    public bool drawSleep { get => _drawSleep != 0; set => _drawSleep = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawSleep;
#endif
#if WEB
    private byte _drawBodyNames;
    public bool drawBodyNames { get => _drawBodyNames != 0; set => _drawBodyNames = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawBodyNames;
#endif
#if WEB
    private byte _drawContacts;
    public bool drawContacts { get => _drawContacts != 0; set => _drawContacts = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawContacts;
#endif
#if WEB
    private byte _drawAnchorA;
    public bool drawAnchorA { get => _drawAnchorA != 0; set => _drawAnchorA = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawAnchorA;
#endif
#if WEB
    private byte _drawGraphColors;
    public bool drawGraphColors { get => _drawGraphColors != 0; set => _drawGraphColors = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawGraphColors;
#endif
#if WEB
    private byte _drawContactFeatures;
    public bool drawContactFeatures { get => _drawContactFeatures != 0; set => _drawContactFeatures = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawContactFeatures;
#endif
#if WEB
    private byte _drawContactNormals;
    public bool drawContactNormals { get => _drawContactNormals != 0; set => _drawContactNormals = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawContactNormals;
#endif
#if WEB
    private byte _drawContactForces;
    public bool drawContactForces { get => _drawContactForces != 0; set => _drawContactForces = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawContactForces;
#endif
#if WEB
    private byte _drawIslands;
    public bool drawIslands { get => _drawIslands != 0; set => _drawIslands = value ? (byte)1 : (byte)0; }
#else
    [M(U.I1)] public bool drawIslands;
#endif
    public void* context;
}
#if WEB
public static b3DebugDraw b3DefaultDebugDraw()
{
    b3DebugDraw result = default;
    b3DefaultDebugDraw_internal(ref result);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultDebugDraw", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultDebugDraw", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3DebugDraw b3DefaultDebugDraw();
#endif

#if WEB
public static b3DynamicTree b3DynamicTree_Create(int proxyCapacity)
{
    b3DynamicTree result = default;
    b3DynamicTree_Create_internal(ref result, proxyCapacity);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Create", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Create", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3DynamicTree b3DynamicTree_Create(int proxyCapacity);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Destroy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Destroy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_Destroy(b3DynamicTree* tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_CreateProxy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_CreateProxy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3DynamicTree_CreateProxy(b3DynamicTree* tree, b3AABB aabb, ulong categoryBits, ulong userData);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_DestroyProxy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_DestroyProxy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_DestroyProxy(b3DynamicTree* tree, int proxyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_MoveProxy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_MoveProxy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_MoveProxy(b3DynamicTree* tree, int proxyId, b3AABB aabb);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_EnlargeProxy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_EnlargeProxy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_EnlargeProxy(b3DynamicTree* tree, int proxyId, b3AABB aabb);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_SetCategoryBits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_SetCategoryBits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_SetCategoryBits(b3DynamicTree* tree, int proxyId, ulong categoryBits);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetCategoryBits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetCategoryBits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern ulong b3DynamicTree_GetCategoryBits(b3DynamicTree* tree, int proxyId);

#if WEB
public static b3TreeStats b3DynamicTree_Query(in b3DynamicTree tree, b3AABB aabb, ulong maskBits, bool requireAllBits, IntPtr callback, void* context)
{
    b3TreeStats result = default;
    b3DynamicTree_Query_internal(ref result, tree, aabb, maskBits, requireAllBits, callback, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Query", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Query", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3DynamicTree_Query(in b3DynamicTree tree, b3AABB aabb, ulong maskBits, bool requireAllBits, IntPtr callback, void* context);
#endif

#if WEB
public static b3TreeStats b3DynamicTree_QueryClosest(in b3DynamicTree tree, b3Vec3 point, ulong maskBits, bool requireAllBits, IntPtr callback, void* context, ref float minDistanceSqr)
{
    b3TreeStats result = default;
    b3DynamicTree_QueryClosest_internal(ref result, tree, point, maskBits, requireAllBits, callback, context, ref minDistanceSqr);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_QueryClosest", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_QueryClosest", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3DynamicTree_QueryClosest(in b3DynamicTree tree, b3Vec3 point, ulong maskBits, bool requireAllBits, IntPtr callback, void* context, ref float minDistanceSqr);
#endif

#if WEB
public static b3TreeStats b3DynamicTree_RayCast(in b3DynamicTree tree, in b3RayCastInput input, ulong maskBits, bool requireAllBits, IntPtr callback, void* context)
{
    b3TreeStats result = default;
    b3DynamicTree_RayCast_internal(ref result, tree, input, maskBits, requireAllBits, callback, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_RayCast", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_RayCast", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3DynamicTree_RayCast(in b3DynamicTree tree, in b3RayCastInput input, ulong maskBits, bool requireAllBits, IntPtr callback, void* context);
#endif

#if WEB
public static b3TreeStats b3DynamicTree_BoxCast(in b3DynamicTree tree, in b3BoxCastInput input, ulong maskBits, bool requireAllBits, IntPtr callback, void* context)
{
    b3TreeStats result = default;
    b3DynamicTree_BoxCast_internal(ref result, tree, input, maskBits, requireAllBits, callback, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_BoxCast", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_BoxCast", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3DynamicTree_BoxCast(in b3DynamicTree tree, in b3BoxCastInput input, ulong maskBits, bool requireAllBits, IntPtr callback, void* context);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetHeight", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetHeight", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3DynamicTree_GetHeight(in b3DynamicTree tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetAreaRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetAreaRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DynamicTree_GetAreaRatio(in b3DynamicTree tree);

#if WEB
public static b3AABB b3DynamicTree_GetRootBounds(in b3DynamicTree tree)
{
    b3AABB result = default;
    b3DynamicTree_GetRootBounds_internal(ref result, tree);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetRootBounds", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetRootBounds", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3DynamicTree_GetRootBounds(in b3DynamicTree tree);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetProxyCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetProxyCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3DynamicTree_GetProxyCount(in b3DynamicTree tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Rebuild", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Rebuild", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3DynamicTree_Rebuild(b3DynamicTree* tree, bool fullBuild);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetByteCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetByteCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3DynamicTree_GetByteCount(in b3DynamicTree tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Validate", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Validate", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_Validate(in b3DynamicTree tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_ValidateNoMoved", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_ValidateNoMoved", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_ValidateNoMoved(in b3DynamicTree tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Save", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Save", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_Save(in b3DynamicTree tree, [M(U.LPUTF8Str)] string fileName);

#if WEB
public static b3DynamicTree b3DynamicTree_Load([M(U.LPUTF8Str)] string fileName, float scale)
{
    b3DynamicTree result = default;
    b3DynamicTree_Load_internal(ref result, fileName, scale);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Load", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Load", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3DynamicTree b3DynamicTree_Load([M(U.LPUTF8Str)] string fileName, float scale);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateCylinder", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateCylinder", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CreateCylinder(float height, float radius, float yOffset, int sides);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateCone", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateCone", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CreateCone(float height, float radius1, float radius2, int slices);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateRock", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateRock", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CreateRock(float radius);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateComplexHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateComplexHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CreateComplexHull(float radius);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CreateHull(in b3Vec3 points, int pointCount, int maxVertexCount);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CloneHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CloneHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CloneHull(in b3HullData hull);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CloneAndTransformHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CloneAndTransformHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3CloneAndTransformHull(in b3HullData original, b3Transform transform, b3Vec3 scale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyHull(b3HullData* hull);

#if WEB
public static b3BoxHull b3MakeCubeHull(float halfWidth)
{
    b3BoxHull result = default;
    b3MakeCubeHull_internal(ref result, halfWidth);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeCubeHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeCubeHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BoxHull b3MakeCubeHull(float halfWidth);
#endif

#if WEB
public static b3BoxHull b3MakeBoxHull(float hx, float hy, float hz)
{
    b3BoxHull result = default;
    b3MakeBoxHull_internal(ref result, hx, hy, hz);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeBoxHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeBoxHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BoxHull b3MakeBoxHull(float hx, float hy, float hz);
#endif

#if WEB
public static b3BoxHull b3MakeOffsetBoxHull(float hx, float hy, float hz, b3Vec3 offset)
{
    b3BoxHull result = default;
    b3MakeOffsetBoxHull_internal(ref result, hx, hy, hz, offset);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeOffsetBoxHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeOffsetBoxHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BoxHull b3MakeOffsetBoxHull(float hx, float hy, float hz, b3Vec3 offset);
#endif

#if WEB
public static b3BoxHull b3MakeTransformedBoxHull(float hx, float hy, float hz, b3Transform transform)
{
    b3BoxHull result = default;
    b3MakeTransformedBoxHull_internal(ref result, hx, hy, hz, transform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeTransformedBoxHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeTransformedBoxHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BoxHull b3MakeTransformedBoxHull(float hx, float hy, float hz, b3Transform transform);
#endif

#if WEB
public static b3BoxHull b3MakeScaledBoxHull(b3Vec3 halfWidths, b3Transform transform, b3Vec3 postScale)
{
    b3BoxHull result = default;
    b3MakeScaledBoxHull_internal(ref result, halfWidths, transform, postScale);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeScaledBoxHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeScaledBoxHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BoxHull b3MakeScaledBoxHull(b3Vec3 halfWidths, b3Transform transform, b3Vec3 postScale);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ScaleBox", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ScaleBox", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ScaleBox(b3Vec3* halfWidths, b3Transform* transform, b3Vec3 postScale, float minHalfWidth);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateGridMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateGridMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreateGridMesh(int xCount, int zCount, float cellWidth, int materialCount, bool identifyEdges);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWaveMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWaveMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreateWaveMesh(int xCount, int zCount, float cellWidth, float amplitude, float rowFrequency, float columnFrequency);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateTorusMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateTorusMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreateTorusMesh(int radialResolution, int tubularResolution, float radius, float thickness);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateBoxMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateBoxMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreateBoxMesh(b3Vec3 center, b3Vec3 extent, bool identifyEdges);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHollowBoxMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHollowBoxMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreateHollowBoxMesh(b3Vec3 center, b3Vec3 extent);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreatePlatformMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreatePlatformMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreatePlatformMesh(b3Vec3 center, float height, float topWidth, float bottomWidth);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MeshData* b3CreateMesh(in b3MeshDef def, ref int degenerateTriangleIndices, int degenerateCapacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyMesh(b3MeshData* mesh);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetHeight", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetHeight", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3GetHeight(in b3MeshData mesh);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HeightFieldData* b3CreateHeightField(in b3HeightFieldDef data);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateGrid", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateGrid", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HeightFieldData* b3CreateGrid(int rowCount, int columnCount, b3Vec3 scale, bool makeHoles);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWave", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWave", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HeightFieldData* b3CreateWave(int rowCount, int columnCount, b3Vec3 scale, float rowFrequency, float columnFrequency, bool makeHoles);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyHeightField(b3HeightFieldData* heightField);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DumpHeightData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DumpHeightData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DumpHeightData(in b3HeightFieldDef data, [M(U.LPUTF8Str)] string fileName);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3LoadHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3LoadHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HeightFieldData* b3LoadHeightField([M(U.LPUTF8Str)] string fileName);

#if WEB
public static b3ChildShape b3GetCompoundChild(in b3CompoundData compound, int childIndex)
{
    b3ChildShape result = default;
    b3GetCompoundChild_internal(ref result, compound, childIndex);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundChild", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundChild", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ChildShape b3GetCompoundChild(in b3CompoundData compound, int childIndex);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3QueryCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3QueryCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3QueryCompound(in b3CompoundData compound, b3AABB aabb, IntPtr fcn, void* context);

#if WEB
public static b3CompoundCapsule b3GetCompoundCapsule(in b3CompoundData compound, int index)
{
    b3CompoundCapsule result = default;
    b3GetCompoundCapsule_internal(ref result, compound, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundCapsule b3GetCompoundCapsule(in b3CompoundData compound, int index);
#endif

#if WEB
public static b3CompoundHull b3GetCompoundHull(in b3CompoundData compound, int index)
{
    b3CompoundHull result = default;
    b3GetCompoundHull_internal(ref result, compound, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundHull b3GetCompoundHull(in b3CompoundData compound, int index);
#endif

#if WEB
public static b3CompoundMesh b3GetCompoundMesh(in b3CompoundData compound, int index)
{
    b3CompoundMesh result = default;
    b3GetCompoundMesh_internal(ref result, compound, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundMesh b3GetCompoundMesh(in b3CompoundData compound, int index);
#endif

#if WEB
public static b3CompoundSphere b3GetCompoundSphere(in b3CompoundData compound, int index)
{
    b3CompoundSphere result = default;
    b3GetCompoundSphere_internal(ref result, compound, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundSphere b3GetCompoundSphere(in b3CompoundData compound, int index);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundMaterials", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundMaterials", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SurfaceMaterial* b3GetCompoundMaterials(in b3CompoundData compound);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundData* b3CreateCompound(in b3CompoundDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyCompound(b3CompoundData* compound);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ValidateCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ValidateCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundData* b3ValidateCompound(in byte bytes, int byteCount);

#if WEB
public static b3MassData b3ComputeSphereMass(in b3Sphere shape, float density)
{
    b3MassData result = default;
    b3ComputeSphereMass_internal(ref result, shape, density);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeSphereMass", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeSphereMass", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MassData b3ComputeSphereMass(in b3Sphere shape, float density);
#endif

#if WEB
public static b3MassData b3ComputeCapsuleMass(in b3Capsule shape, float density)
{
    b3MassData result = default;
    b3ComputeCapsuleMass_internal(ref result, shape, density);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCapsuleMass", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCapsuleMass", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MassData b3ComputeCapsuleMass(in b3Capsule shape, float density);
#endif

#if WEB
public static b3MassData b3ComputeHullMass(in b3HullData shape, float density)
{
    b3MassData result = default;
    b3ComputeHullMass_internal(ref result, shape, density);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeHullMass", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeHullMass", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MassData b3ComputeHullMass(in b3HullData shape, float density);
#endif

#if WEB
public static b3AABB b3ComputeSphereAABB(in b3Sphere shape, b3Transform transform)
{
    b3AABB result = default;
    b3ComputeSphereAABB_internal(ref result, shape, transform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeSphereAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeSphereAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3ComputeSphereAABB(in b3Sphere shape, b3Transform transform);
#endif

#if WEB
public static b3AABB b3ComputeCapsuleAABB(in b3Capsule shape, b3Transform transform)
{
    b3AABB result = default;
    b3ComputeCapsuleAABB_internal(ref result, shape, transform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCapsuleAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCapsuleAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3ComputeCapsuleAABB(in b3Capsule shape, b3Transform transform);
#endif

#if WEB
public static b3AABB b3ComputeHullAABB(in b3HullData shape, b3Transform transform)
{
    b3AABB result = default;
    b3ComputeHullAABB_internal(ref result, shape, transform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeHullAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeHullAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3ComputeHullAABB(in b3HullData shape, b3Transform transform);
#endif

#if WEB
public static b3AABB b3ComputeMeshAABB(in b3MeshData shape, b3Transform transform, b3Vec3 scale)
{
    b3AABB result = default;
    b3ComputeMeshAABB_internal(ref result, shape, transform, scale);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeMeshAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeMeshAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3ComputeMeshAABB(in b3MeshData shape, b3Transform transform, b3Vec3 scale);
#endif

#if WEB
public static b3AABB b3ComputeHeightFieldAABB(in b3HeightFieldData shape, b3Transform transform)
{
    b3AABB result = default;
    b3ComputeHeightFieldAABB_internal(ref result, shape, transform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeHeightFieldAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeHeightFieldAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3ComputeHeightFieldAABB(in b3HeightFieldData shape, b3Transform transform);
#endif

#if WEB
public static b3AABB b3ComputeCompoundAABB(in b3CompoundData shape, b3Transform transform)
{
    b3AABB result = default;
    b3ComputeCompoundAABB_internal(ref result, shape, transform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCompoundAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCompoundAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3ComputeCompoundAABB(in b3CompoundData shape, b3Transform transform);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3IsValidRay", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3IsValidRay_native(in b3RayCastInput input);
public static bool b3IsValidRay(in b3RayCastInput input) => b3IsValidRay_native(input) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3IsValidRay", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3IsValidRay", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3IsValidRay(in b3RayCastInput input);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3OverlapCapsule", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3OverlapCapsule_native(in b3Capsule shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
public static bool b3OverlapCapsule(in b3Capsule shape, b3Transform shapeTransform, in b3ShapeProxy proxy) => b3OverlapCapsule_native(shape, shapeTransform, proxy) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3OverlapCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3OverlapCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3OverlapCapsule(in b3Capsule shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3OverlapCompound", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3OverlapCompound_native(in b3CompoundData shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
public static bool b3OverlapCompound(in b3CompoundData shape, b3Transform shapeTransform, in b3ShapeProxy proxy) => b3OverlapCompound_native(shape, shapeTransform, proxy) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3OverlapCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3OverlapCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3OverlapCompound(in b3CompoundData shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3OverlapHeightField", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3OverlapHeightField_native(in b3HeightFieldData shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
public static bool b3OverlapHeightField(in b3HeightFieldData shape, b3Transform shapeTransform, in b3ShapeProxy proxy) => b3OverlapHeightField_native(shape, shapeTransform, proxy) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3OverlapHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3OverlapHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3OverlapHeightField(in b3HeightFieldData shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3OverlapHull", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3OverlapHull_native(in b3HullData shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
public static bool b3OverlapHull(in b3HullData shape, b3Transform shapeTransform, in b3ShapeProxy proxy) => b3OverlapHull_native(shape, shapeTransform, proxy) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3OverlapHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3OverlapHull", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3OverlapHull(in b3HullData shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3OverlapMesh", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3OverlapMesh_native(in b3Mesh shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
public static bool b3OverlapMesh(in b3Mesh shape, b3Transform shapeTransform, in b3ShapeProxy proxy) => b3OverlapMesh_native(shape, shapeTransform, proxy) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3OverlapMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3OverlapMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3OverlapMesh(in b3Mesh shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3OverlapSphere", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3OverlapSphere_native(in b3Sphere shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
public static bool b3OverlapSphere(in b3Sphere shape, b3Transform shapeTransform, in b3ShapeProxy proxy) => b3OverlapSphere_native(shape, shapeTransform, proxy) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3OverlapSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3OverlapSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3OverlapSphere(in b3Sphere shape, b3Transform shapeTransform, in b3ShapeProxy proxy);
#endif

#if WEB
public static b3CastOutput b3RayCastSphere(in b3Sphere shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastSphere_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastSphere(in b3Sphere shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3RayCastHollowSphere(in b3Sphere shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastHollowSphere_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastHollowSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastHollowSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastHollowSphere(in b3Sphere shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3RayCastCapsule(in b3Capsule shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastCapsule_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastCapsule(in b3Capsule shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3RayCastCompound(in b3CompoundData shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastCompound_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastCompound(in b3CompoundData shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3RayCastHull(in b3HullData shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastHull_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastHull(in b3HullData shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3RayCastMesh(in b3Mesh shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastMesh_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastMesh(in b3Mesh shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3RayCastHeightField(in b3HeightFieldData shape, in b3RayCastInput input)
{
    b3CastOutput result = default;
    b3RayCastHeightField_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3RayCastHeightField(in b3HeightFieldData shape, in b3RayCastInput input);
#endif

#if WEB
public static b3CastOutput b3ShapeCastSphere(in b3Sphere shape, in b3ShapeCastInput input)
{
    b3CastOutput result = default;
    b3ShapeCastSphere_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCastSphere(in b3Sphere shape, in b3ShapeCastInput input);
#endif

#if WEB
public static b3CastOutput b3ShapeCastCapsule(in b3Capsule shape, in b3ShapeCastInput input)
{
    b3CastOutput result = default;
    b3ShapeCastCapsule_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCastCapsule(in b3Capsule shape, in b3ShapeCastInput input);
#endif

#if WEB
public static b3CastOutput b3ShapeCastCompound(in b3CompoundData shape, in b3ShapeCastInput input)
{
    b3CastOutput result = default;
    b3ShapeCastCompound_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCastCompound(in b3CompoundData shape, in b3ShapeCastInput input);
#endif

#if WEB
public static b3CastOutput b3ShapeCastHull(in b3HullData shape, in b3ShapeCastInput input)
{
    b3CastOutput result = default;
    b3ShapeCastHull_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCastHull(in b3HullData shape, in b3ShapeCastInput input);
#endif

#if WEB
public static b3CastOutput b3ShapeCastMesh(in b3Mesh shape, in b3ShapeCastInput input)
{
    b3CastOutput result = default;
    b3ShapeCastMesh_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCastMesh(in b3Mesh shape, in b3ShapeCastInput input);
#endif

#if WEB
public static b3CastOutput b3ShapeCastHeightField(in b3HeightFieldData shape, in b3ShapeCastInput input)
{
    b3CastOutput result = default;
    b3ShapeCastHeightField_internal(ref result, shape, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCastHeightField(in b3HeightFieldData shape, in b3ShapeCastInput input);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3QueryMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3QueryMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3QueryMesh(in b3Mesh mesh, b3AABB bounds, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3QueryHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3QueryHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3QueryHeightField(in b3HeightFieldData heightField, b3AABB bounds, IntPtr fcn, void* context);

#if WEB
public static b3DistanceOutput b3ShapeDistance(in b3DistanceInput input, b3SimplexCache* cache, b3Simplex* simplexes, int simplexCapacity)
{
    b3DistanceOutput result = default;
    b3ShapeDistance_internal(ref result, input, cache, simplexes, simplexCapacity);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeDistance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeDistance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3DistanceOutput b3ShapeDistance(in b3DistanceInput input, b3SimplexCache* cache, b3Simplex* simplexes, int simplexCapacity);
#endif

#if WEB
public static b3CastOutput b3ShapeCast(in b3ShapeCastPairInput input)
{
    b3CastOutput result = default;
    b3ShapeCast_internal(ref result, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCast", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCast", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3ShapeCast(in b3ShapeCastPairInput input);
#endif

#if WEB
public static b3Transform b3GetSweepTransform(in b3Sweep sweep, float time)
{
    b3Transform result = default;
    b3GetSweepTransform_internal(ref result, sweep, time);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetSweepTransform", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetSweepTransform", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Transform b3GetSweepTransform(in b3Sweep sweep, float time);
#endif

#if WEB
public static b3TOIOutput b3TimeOfImpact(in b3TOIInput input)
{
    b3TOIOutput result = default;
    b3TimeOfImpact_internal(ref result, input);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TimeOfImpact", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TimeOfImpact", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TOIOutput b3TimeOfImpact(in b3TOIInput input);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideSpheres", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideSpheres", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideSpheres(b3LocalManifold* manifold, int capacity, in b3Sphere sphereA, in b3Sphere sphereB, b3Transform transformBtoA);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideCapsuleAndSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideCapsuleAndSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideCapsuleAndSphere(b3LocalManifold* manifold, int capacity, in b3Capsule capsuleA, in b3Sphere sphereB, b3Transform transformBtoA);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideHullAndSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideHullAndSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideHullAndSphere(b3LocalManifold* manifold, int capacity, in b3HullData hullA, in b3Sphere sphereB, b3Transform transformBtoA, b3SimplexCache* cache);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideCapsules", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideCapsules", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideCapsules(b3LocalManifold* manifold, int capacity, in b3Capsule capsuleA, in b3Capsule capsuleB, b3Transform transformBtoA);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideHullAndCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideHullAndCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideHullAndCapsule(b3LocalManifold* manifold, int capacity, in b3HullData hullA, in b3Capsule capsuleB, b3Transform transformBtoA, b3SimplexCache* cache);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideHulls", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideHulls", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideHulls(b3LocalManifold* manifold, int capacity, in b3HullData hullA, in b3HullData hullB, b3Transform transformBtoA, b3SATCache* cache);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideTriangleAndCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideTriangleAndCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideTriangleAndCapsule(b3LocalManifold* manifold, int capacity, in b3Vec3 triangleA, in b3Capsule capsuleB, b3SimplexCache* cache);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideTriangleAndHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideTriangleAndHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideTriangleAndHull(b3LocalManifold* manifold, int capacity, b3Vec3 v1, b3Vec3 v2, b3Vec3 v3, in b3HullData hullB, b3SATCache* cache, bool enableSpeculative);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideTriangleAndSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideTriangleAndSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CollideTriangleAndSphere(b3LocalManifold* manifold, int capacity, in b3Vec3 triangleA, in b3Sphere sphereB);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideMeshAndHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideMeshAndHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3CollideMeshAndHull(b3Manifold* manifolds, int capacity, in b3Mesh mesh, in b3HullData hull, b3Transform transformBtoA, bool enableSpeculative, bool handleGhosts);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CollideMeshAndSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CollideMeshAndSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3CollideMeshAndSphere(b3Manifold* manifolds, int capacity, in b3Mesh mesh, in b3Sphere sphere, b3Transform transformBtoA, bool enableSpeculative, bool handleGhosts);

[StructLayout(LayoutKind.Sequential)]
public struct b3Point2D
{
    public b3Vec2 p;
    public float separation;
    public int originalIndex;
}
public enum b3Hull2DFlags
{
    b3_hull2DKeepCollinear = 1,
    b3_hull2DExactMerge = 2,
    b3_hull2DIndexOrder = 4,
}
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Hull2D", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Hull2D", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Hull2D(b3Point2D* pts, int count, b3Point2D* hull, int flags);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SimplifyHull2D", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SimplifyHull2D", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3SimplifyHull2D(b3Point2D* hull, int count, int target);

#if WEB
public static b3PlaneSolverResult b3SolvePlanes(b3Vec3 targetDelta, b3CollisionPlane* planes, int count)
{
    b3PlaneSolverResult result = default;
    b3SolvePlanes_internal(ref result, targetDelta, planes, count);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SolvePlanes", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SolvePlanes", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3PlaneSolverResult b3SolvePlanes(b3Vec3 targetDelta, b3CollisionPlane* planes, int count);
#endif

#if WEB
public static b3Vec3 b3ClipVector(b3Vec3 vector, in b3CollisionPlane planes, int count)
{
    b3Vec3 result = default;
    b3ClipVector_internal(ref result, vector, planes, count);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ClipVector", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ClipVector", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3ClipVector(b3Vec3 vector, in b3CollisionPlane planes, int count);
#endif

#if WEB
public static b3WorldId b3CreateWorld(in b3WorldDef def)
{
    b3WorldId result = default;
    b3CreateWorld_internal(ref result, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWorld", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWorld", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WorldId b3CreateWorld(in b3WorldDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyWorld", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyWorld", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyWorld(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetWorldCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetWorldCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3GetWorldCount();

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetMaxWorldCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetMaxWorldCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3GetMaxWorldCount();

#if WEB
[DllImport("box3d", EntryPoint = "b3World_IsValid", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3World_IsValid_native(b3WorldId id);
public static bool b3World_IsValid(b3WorldId id) => b3World_IsValid_native(id) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_IsValid", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_IsValid", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3World_IsValid(b3WorldId id);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_Step", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_Step", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_Step(b3WorldId worldId, float timeStep, int subStepCount);

#if WEB
public static b3TaskBatch b3World_BeginStep(b3WorldId worldId, float timeStep, int subStepCount)
{
    b3TaskBatch result = default;
    b3World_BeginStep_internal(ref result, worldId, timeStep, subStepCount);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_BeginStep", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_BeginStep", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TaskBatch b3World_BeginStep(b3WorldId worldId, float timeStep, int subStepCount);
#endif

#if WEB
public static b3TaskBatch b3World_ContinueStep(b3WorldId worldId)
{
    b3TaskBatch result = default;
    b3World_ContinueStep_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_ContinueStep", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_ContinueStep", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TaskBatch b3World_ContinueStep(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_Draw", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_Draw", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_Draw(b3WorldId worldId, b3DebugDraw* draw, ulong maskBits);

#if WEB
public static b3AABB b3World_GetBounds(b3WorldId worldId)
{
    b3AABB result = default;
    b3World_GetBounds_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetBounds", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetBounds", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3World_GetBounds(b3WorldId worldId);
#endif

#if WEB
public static b3BodyEvents b3World_GetBodyEvents(b3WorldId worldId)
{
    b3BodyEvents result = default;
    b3World_GetBodyEvents_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetBodyEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetBodyEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyEvents b3World_GetBodyEvents(b3WorldId worldId);
#endif

#if WEB
public static b3SensorEvents b3World_GetSensorEvents(b3WorldId worldId)
{
    b3SensorEvents result = default;
    b3World_GetSensorEvents_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetSensorEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetSensorEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SensorEvents b3World_GetSensorEvents(b3WorldId worldId);
#endif

#if WEB
public static b3ContactEvents b3World_GetContactEvents(b3WorldId worldId)
{
    b3ContactEvents result = default;
    b3World_GetContactEvents_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetContactEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetContactEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ContactEvents b3World_GetContactEvents(b3WorldId worldId);
#endif

#if WEB
public static b3JointEvents b3World_GetJointEvents(b3WorldId worldId)
{
    b3JointEvents result = default;
    b3World_GetJointEvents_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetJointEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetJointEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointEvents b3World_GetJointEvents(b3WorldId worldId);
#endif

#if WEB
public static b3TreeStats b3World_OverlapAABB(b3WorldId worldId, b3AABB aabb, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_OverlapAABB_internal(ref result, worldId, aabb, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_OverlapAABB(b3WorldId worldId, b3AABB aabb, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3TreeStats b3World_OverlapShape(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_OverlapShape_internal(ref result, worldId, origin, proxy, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_OverlapShape(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3TreeStats b3World_CastRay(b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_CastRay_internal(ref result, worldId, origin, translation, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastRay", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastRay", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_CastRay(b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3RayResult b3World_CastRayClosest(b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter)
{
    b3RayResult result = default;
    b3World_CastRayClosest_internal(ref result, worldId, origin, translation, filter);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastRayClosest", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastRayClosest", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3RayResult b3World_CastRayClosest(b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter);
#endif

#if WEB
public static b3TreeStats b3World_CastShape(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_CastShape_internal(ref result, worldId, origin, proxy, translation, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_CastShape(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3TreeStats b3World_OverlapAABB_Static(b3WorldId worldId, b3AABB aabb, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_OverlapAABB_Static_internal(ref result, worldId, aabb, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapAABB_Static", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapAABB_Static", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_OverlapAABB_Static(b3WorldId worldId, b3AABB aabb, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3TreeStats b3World_OverlapShape_Static(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_OverlapShape_Static_internal(ref result, worldId, origin, proxy, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapShape_Static", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapShape_Static", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_OverlapShape_Static(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3TreeStats b3World_CastRay_Static(b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_CastRay_Static_internal(ref result, worldId, origin, translation, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastRay_Static", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastRay_Static", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_CastRay_Static(b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if WEB
public static b3TreeStats b3World_CastShape_Static(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context)
{
    b3TreeStats result = default;
    b3World_CastShape_Static_internal(ref result, worldId, origin, proxy, translation, filter, fcn, context);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastShape_Static", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastShape_Static", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3TreeStats b3World_CastShape_Static(b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastMover", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastMover", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3World_CastMover(b3WorldId worldId, b3Vec3 origin, in b3Capsule mover, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CollideMover", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CollideMover", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_CollideMover(b3WorldId worldId, b3Vec3 origin, in b3Capsule mover, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_EnableSleeping", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_EnableSleeping", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_EnableSleeping(b3WorldId worldId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3World_IsSleepingEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3World_IsSleepingEnabled_native(b3WorldId worldId);
public static bool b3World_IsSleepingEnabled(b3WorldId worldId) => b3World_IsSleepingEnabled_native(worldId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_IsSleepingEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_IsSleepingEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3World_IsSleepingEnabled(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_EnableContinuous", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_EnableContinuous", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_EnableContinuous(b3WorldId worldId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3World_IsContinuousEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3World_IsContinuousEnabled_native(b3WorldId worldId);
public static bool b3World_IsContinuousEnabled(b3WorldId worldId) => b3World_IsContinuousEnabled_native(worldId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_IsContinuousEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_IsContinuousEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3World_IsContinuousEnabled(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetRestitutionThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetRestitutionThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetRestitutionThreshold(b3WorldId worldId, float value);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetRestitutionThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetRestitutionThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3World_GetRestitutionThreshold(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetRestitutionIterations", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetRestitutionIterations", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetRestitutionIterations(b3WorldId worldId, int iterations);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetRestitutionIterations", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetRestitutionIterations", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3World_GetRestitutionIterations(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_EnableRestitutionPropagation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_EnableRestitutionPropagation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_EnableRestitutionPropagation(b3WorldId worldId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3World_IsRestitutionPropagationEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3World_IsRestitutionPropagationEnabled_native(b3WorldId worldId);
public static bool b3World_IsRestitutionPropagationEnabled(b3WorldId worldId) => b3World_IsRestitutionPropagationEnabled_native(worldId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_IsRestitutionPropagationEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_IsRestitutionPropagationEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3World_IsRestitutionPropagationEnabled(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetHitEventThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetHitEventThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetHitEventThreshold(b3WorldId worldId, float value);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetHitEventThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetHitEventThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3World_GetHitEventThreshold(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetCustomFilterCallback", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetCustomFilterCallback", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetCustomFilterCallback(b3WorldId worldId, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetPreSolveCallback", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetPreSolveCallback", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetPreSolveCallback(b3WorldId worldId, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetGravity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetGravity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetGravity(b3WorldId worldId, b3Vec3 gravity);

#if WEB
public static b3Vec3 b3World_GetGravity(b3WorldId worldId)
{
    b3Vec3 result = default;
    b3World_GetGravity_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetGravity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetGravity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3World_GetGravity(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_Explode", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_Explode", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_Explode(b3WorldId worldId, in b3ExplosionDef explosionDef);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetContactTuning", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetContactTuning", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetContactTuning(b3WorldId worldId, float hertz, float dampingRatio, float contactSpeed);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetContactRecycleDistance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetContactRecycleDistance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetContactRecycleDistance(b3WorldId worldId, float recycleDistance);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetContactRecycleDistance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetContactRecycleDistance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3World_GetContactRecycleDistance(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetMaximumLinearSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetMaximumLinearSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetMaximumLinearSpeed(b3WorldId worldId, float maximumLinearSpeed);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetMaximumLinearSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetMaximumLinearSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3World_GetMaximumLinearSpeed(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetIsotropicInertiaTolerance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetIsotropicInertiaTolerance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetIsotropicInertiaTolerance(b3WorldId worldId, float tolerance);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetIsotropicInertiaTolerance", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetIsotropicInertiaTolerance", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3World_GetIsotropicInertiaTolerance(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_EnableWarmStarting", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_EnableWarmStarting", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_EnableWarmStarting(b3WorldId worldId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3World_IsWarmStartingEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3World_IsWarmStartingEnabled_native(b3WorldId worldId);
public static bool b3World_IsWarmStartingEnabled(b3WorldId worldId) => b3World_IsWarmStartingEnabled_native(worldId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_IsWarmStartingEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_IsWarmStartingEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3World_IsWarmStartingEnabled(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_EnableSSE2Fallback", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_EnableSSE2Fallback", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_EnableSSE2Fallback(b3WorldId worldId, bool flag);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetAwakeBodyCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetAwakeBodyCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3World_GetAwakeBodyCount(b3WorldId worldId);

#if WEB
public static b3Profile b3World_GetProfile(b3WorldId worldId)
{
    b3Profile result = default;
    b3World_GetProfile_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetProfile", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetProfile", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Profile b3World_GetProfile(b3WorldId worldId);
#endif

#if WEB
public static b3Counters b3World_GetCounters(b3WorldId worldId)
{
    b3Counters result = default;
    b3World_GetCounters_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetCounters", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetCounters", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Counters b3World_GetCounters(b3WorldId worldId);
#endif

#if WEB
public static b3Capacity b3World_GetMaxCapacity(b3WorldId worldId)
{
    b3Capacity result = default;
    b3World_GetMaxCapacity_internal(ref result, worldId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetMaxCapacity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetMaxCapacity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Capacity b3World_GetMaxCapacity(b3WorldId worldId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetUserData(b3WorldId worldId, void* userData);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* b3World_GetUserData(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetFrictionCallback", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetFrictionCallback", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetFrictionCallback(b3WorldId worldId, IntPtr callback);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetRestitutionCallback", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetRestitutionCallback", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetRestitutionCallback(b3WorldId worldId, IntPtr callback);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_SetWorkerCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_SetWorkerCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_SetWorkerCount(b3WorldId worldId, int count);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetWorkerCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetWorkerCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3World_GetWorkerCount(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_DumpMemoryStats", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_DumpMemoryStats", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_DumpMemoryStats(b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_EnableSpeculative", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_EnableSpeculative", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_EnableSpeculative(b3WorldId worldId, bool flag);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateRecording", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateRecording", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr b3CreateRecording(int byteCapacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyRecording", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyRecording", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyRecording(IntPtr recording);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Recording_GetData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Recording_GetData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern byte* b3Recording_GetData(IntPtr recording);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Recording_GetSize", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Recording_GetSize", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Recording_GetSize(IntPtr recording);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_StartRecording", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_StartRecording", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_StartRecording(b3WorldId worldId, IntPtr recording);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_StopRecording", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_StopRecording", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_StopRecording(b3WorldId worldId);

#if WEB
[DllImport("box3d", EntryPoint = "b3SaveRecordingToFile", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3SaveRecordingToFile_native(IntPtr recording, [M(U.LPUTF8Str)] string path);
public static bool b3SaveRecordingToFile(IntPtr recording, [M(U.LPUTF8Str)] string path) => b3SaveRecordingToFile_native(recording, path) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SaveRecordingToFile", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SaveRecordingToFile", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3SaveRecordingToFile(IntPtr recording, [M(U.LPUTF8Str)] string path);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3LoadRecordingFromFile", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3LoadRecordingFromFile", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr b3LoadRecordingFromFile([M(U.LPUTF8Str)] string path);

#if WEB
[DllImport("box3d", EntryPoint = "b3ValidateReplay", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3ValidateReplay_native(void* data, int size, int workerCount);
public static bool b3ValidateReplay(void* data, int size, int workerCount) => b3ValidateReplay_native(data, size, workerCount) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ValidateReplay", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ValidateReplay", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3ValidateReplay(void* data, int size, int workerCount);
#endif

[StructLayout(LayoutKind.Sequential)]
public struct b3RecPlayerInfo
{
    public int frameCount;
    public int workerCount;
    public float timeStep;
    public int subStepCount;
    public float lengthScale;
    public b3AABB bounds;
}
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreatePlayer", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreatePlayer", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr b3CreatePlayer(void* data, int size, int workerCount);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyPlayer", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyPlayer", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyPlayer(IntPtr player);

#if WEB
[DllImport("box3d", EntryPoint = "b3RecPlayer_StepFrame", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RecPlayer_StepFrame_native(IntPtr player);
public static bool b3RecPlayer_StepFrame(IntPtr player) => b3RecPlayer_StepFrame_native(player) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_StepFrame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_StepFrame", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RecPlayer_StepFrame(IntPtr player);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_SubStepFrame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_SubStepFrame", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_SubStepFrame(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_Restart", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_Restart", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_Restart(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_SeekFrame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_SeekFrame", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_SeekFrame(IntPtr player, int targetFrame);

#if WEB
public static b3WorldId b3RecPlayer_GetWorldId(IntPtr player)
{
    b3WorldId result = default;
    b3RecPlayer_GetWorldId_internal(ref result, player);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetWorldId", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetWorldId", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WorldId b3RecPlayer_GetWorldId(IntPtr player);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrame", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetFrame(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrameCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrameCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetFrameCount(IntPtr player);

#if WEB
[DllImport("box3d", EntryPoint = "b3RecPlayer_IsAtEnd", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RecPlayer_IsAtEnd_native(IntPtr player);
public static bool b3RecPlayer_IsAtEnd(IntPtr player) => b3RecPlayer_IsAtEnd_native(player) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_IsAtEnd", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_IsAtEnd", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RecPlayer_IsAtEnd(IntPtr player);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3RecPlayer_IsAtPreStep", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RecPlayer_IsAtPreStep_native(IntPtr player);
public static bool b3RecPlayer_IsAtPreStep(IntPtr player) => b3RecPlayer_IsAtPreStep_native(player) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_IsAtPreStep", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_IsAtPreStep", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RecPlayer_IsAtPreStep(IntPtr player);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3RecPlayer_HasDiverged", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RecPlayer_HasDiverged_native(IntPtr player);
public static bool b3RecPlayer_HasDiverged(IntPtr player) => b3RecPlayer_HasDiverged_native(player) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_HasDiverged", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_HasDiverged", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RecPlayer_HasDiverged(IntPtr player);
#endif

#if WEB
public static b3RecPlayerInfo b3RecPlayer_GetInfo(IntPtr player)
{
    b3RecPlayerInfo result = default;
    b3RecPlayer_GetInfo_internal(ref result, player);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetInfo", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetInfo", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3RecPlayerInfo b3RecPlayer_GetInfo(IntPtr player);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetDivergeFrame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetDivergeFrame", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetDivergeFrame(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_SetWorkerCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_SetWorkerCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_SetWorkerCount(IntPtr player, int count);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_SetKeyframePolicy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_SetKeyframePolicy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_SetKeyframePolicy(IntPtr player, nuint budgetBytes, int minIntervalFrames);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetKeyframeBudget", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetKeyframeBudget", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern nuint b3RecPlayer_GetKeyframeBudget(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetKeyframeMinInterval", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetKeyframeMinInterval", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetKeyframeMinInterval(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetKeyframeInterval", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetKeyframeInterval", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetKeyframeInterval(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetKeyframeBytes", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetKeyframeBytes", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern nuint b3RecPlayer_GetKeyframeBytes(IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetBodyCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetBodyCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetBodyCount(IntPtr player);

#if WEB
public static b3BodyId b3RecPlayer_GetBodyId(IntPtr player, int index)
{
    b3BodyId result = default;
    b3RecPlayer_GetBodyId_internal(ref result, player, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetBodyId", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetBodyId", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyId b3RecPlayer_GetBodyId(IntPtr player, int index);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_SetDebugShapeCallbacks", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_SetDebugShapeCallbacks", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_SetDebugShapeCallbacks(IntPtr player, IntPtr createDebugShape, IntPtr destroyDebugShape, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_DrawFrameQueries", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_DrawFrameQueries", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_DrawFrameQueries(IntPtr player, b3DebugDraw* draw, int queryIndex, int selectedIndex);

public enum b3RecQueryType
{
    b3_recQueryOverlapAABB,
    b3_recQueryOverlapShape,
    b3_recQueryCastRay,
    b3_recQueryCastShape,
    b3_recQueryCastRayClosest,
    b3_recQueryCastMover,
    b3_recQueryCollideMover,
}
[StructLayout(LayoutKind.Sequential)]
public struct b3RecQueryInfo
{
    public b3RecQueryType type;
    public b3QueryFilter filter;
    public b3AABB aabb;
    public b3Vec3 origin;
    public b3Vec3 translation;
    public int hitCount;
    public ulong key;
    public ulong id;
#if WEB
    private IntPtr _name;
    public string name { get => Marshal.PtrToStringAnsi(_name);  set { if (_name != IntPtr.Zero) { Marshal.FreeHGlobal(_name); _name = IntPtr.Zero; } if (value != null) { _name = Marshal.StringToHGlobalAnsi(value); } } }
#else
    [M(U.LPUTF8Str)] public string name;
#endif
}
[StructLayout(LayoutKind.Sequential)]
public struct b3RecQueryHit
{
    public b3ShapeId shape;
    public b3Vec3 point;
    public b3Vec3 normal;
    public float fraction;
}
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrameQueryCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrameQueryCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3RecPlayer_GetFrameQueryCount(IntPtr player);

#if WEB
public static b3RecQueryInfo b3RecPlayer_GetFrameQuery(IntPtr player, int index)
{
    b3RecQueryInfo result = default;
    b3RecPlayer_GetFrameQuery_internal(ref result, player, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrameQuery", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrameQuery", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3RecQueryInfo b3RecPlayer_GetFrameQuery(IntPtr player, int index);
#endif

#if WEB
public static b3RecQueryHit b3RecPlayer_GetFrameQueryHit(IntPtr player, int queryIndex, int hitIndex)
{
    b3RecQueryHit result = default;
    b3RecPlayer_GetFrameQueryHit_internal(ref result, player, queryIndex, hitIndex);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrameQueryHit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrameQueryHit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3RecQueryHit b3RecPlayer_GetFrameQueryHit(IntPtr player, int queryIndex, int hitIndex);
#endif

#if WEB
public static b3BodyId b3CreateBody(b3WorldId worldId, in b3BodyDef def)
{
    b3BodyId result = default;
    b3CreateBody_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateBody", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateBody", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyId b3CreateBody(b3WorldId worldId, in b3BodyDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyBody", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyBody", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyBody(b3BodyId bodyId);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsValid", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsValid_native(b3BodyId id);
public static bool b3Body_IsValid(b3BodyId id) => b3Body_IsValid_native(id) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsValid", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsValid", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsValid(b3BodyId id);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetType", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetType", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyType b3Body_GetType(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetType", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetType", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetType(b3BodyId bodyId, b3BodyType type);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetName", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetName", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetName(b3BodyId bodyId, [M(U.LPUTF8Str)] string name);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetName", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetName", CallingConvention = CallingConvention.Cdecl)]
#endif
private static extern IntPtr b3Body_GetName_native(b3BodyId bodyId);

public static string b3Body_GetName(b3BodyId bodyId)
{
    IntPtr ptr = b3Body_GetName_native(bodyId);
    if (ptr == IntPtr.Zero)
        return "";

    // Manual UTF-8 to string conversion to avoid marshalling corruption
    try
    {
        return Marshal.PtrToStringUTF8(ptr) ?? "";
    }
    catch
    {
        // Fallback in case of any marshalling issues
        return "";
    }
}

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetUserData(b3BodyId bodyId, void* userData);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* b3Body_GetUserData(b3BodyId bodyId);

#if WEB
public static b3Vec3 b3Body_GetPosition(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetPosition_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetPosition", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetPosition", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetPosition(b3BodyId bodyId);
#endif

#if WEB
public static b3Quat b3Body_GetRotation(b3BodyId bodyId)
{
    b3Quat result = default;
    b3Body_GetRotation_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Quat b3Body_GetRotation(b3BodyId bodyId);
#endif

#if WEB
public static b3Transform b3Body_GetTransform(b3BodyId bodyId)
{
    b3Transform result = default;
    b3Body_GetTransform_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetTransform", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetTransform", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Transform b3Body_GetTransform(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetTransform", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetTransform", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetTransform(b3BodyId bodyId, b3Vec3 position, b3Quat rotation);

#if WEB
public static b3Vec3 b3Body_GetLocalPoint(b3BodyId bodyId, b3Vec3 worldPoint)
{
    b3Vec3 result = default;
    b3Body_GetLocalPoint_internal(ref result, bodyId, worldPoint);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalPoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalPoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetLocalPoint(b3BodyId bodyId, b3Vec3 worldPoint);
#endif

#if WEB
public static b3Vec3 b3Body_GetWorldPoint(b3BodyId bodyId, b3Vec3 localPoint)
{
    b3Vec3 result = default;
    b3Body_GetWorldPoint_internal(ref result, bodyId, localPoint);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldPoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldPoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetWorldPoint(b3BodyId bodyId, b3Vec3 localPoint);
#endif

#if WEB
public static b3Vec3 b3Body_GetLocalVector(b3BodyId bodyId, b3Vec3 worldVector)
{
    b3Vec3 result = default;
    b3Body_GetLocalVector_internal(ref result, bodyId, worldVector);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalVector", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalVector", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetLocalVector(b3BodyId bodyId, b3Vec3 worldVector);
#endif

#if WEB
public static b3Vec3 b3Body_GetWorldVector(b3BodyId bodyId, b3Vec3 localVector)
{
    b3Vec3 result = default;
    b3Body_GetWorldVector_internal(ref result, bodyId, localVector);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldVector", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldVector", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetWorldVector(b3BodyId bodyId, b3Vec3 localVector);
#endif

#if WEB
public static b3Vec3 b3Body_GetLinearVelocity(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetLinearVelocity_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetLinearVelocity(b3BodyId bodyId);
#endif

#if WEB
public static b3Vec3 b3Body_GetAngularVelocity(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetAngularVelocity_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetAngularVelocity(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetLinearVelocity(b3BodyId bodyId, b3Vec3 linearVelocity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetAngularVelocity(b3BodyId bodyId, b3Vec3 angularVelocity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetTargetTransform", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetTargetTransform", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetTargetTransform(b3BodyId bodyId, b3Transform target, float timeStep, bool wake);

#if WEB
public static b3Vec3 b3Body_GetLocalPointVelocity(b3BodyId bodyId, b3Vec3 localPoint)
{
    b3Vec3 result = default;
    b3Body_GetLocalPointVelocity_internal(ref result, bodyId, localPoint);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalPointVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalPointVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetLocalPointVelocity(b3BodyId bodyId, b3Vec3 localPoint);
#endif

#if WEB
public static b3Vec3 b3Body_GetWorldPointVelocity(b3BodyId bodyId, b3Vec3 worldPoint)
{
    b3Vec3 result = default;
    b3Body_GetWorldPointVelocity_internal(ref result, bodyId, worldPoint);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldPointVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldPointVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetWorldPointVelocity(b3BodyId bodyId, b3Vec3 worldPoint);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyForce(b3BodyId bodyId, b3Vec3 force, b3Vec3 point, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyForceToCenter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyForceToCenter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyForceToCenter(b3BodyId bodyId, b3Vec3 force, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyTorque(b3BodyId bodyId, b3Vec3 torque, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyLinearImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyLinearImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyLinearImpulse(b3BodyId bodyId, b3Vec3 impulse, b3Vec3 point, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyLinearImpulseToCenter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyLinearImpulseToCenter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyLinearImpulseToCenter(b3BodyId bodyId, b3Vec3 impulse, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyAngularImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyAngularImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyAngularImpulse(b3BodyId bodyId, b3Vec3 impulse, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMass", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMass", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetMass(b3BodyId bodyId);

#if WEB
public static b3Matrix3 b3Body_GetLocalRotationalInertia(b3BodyId bodyId)
{
    b3Matrix3 result = default;
    b3Body_GetLocalRotationalInertia_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalRotationalInertia", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalRotationalInertia", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Matrix3 b3Body_GetLocalRotationalInertia(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetInverseMass", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetInverseMass", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetInverseMass(b3BodyId bodyId);

#if WEB
public static b3Matrix3 b3Body_GetWorldInverseRotationalInertia(b3BodyId bodyId)
{
    b3Matrix3 result = default;
    b3Body_GetWorldInverseRotationalInertia_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldInverseRotationalInertia", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldInverseRotationalInertia", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Matrix3 b3Body_GetWorldInverseRotationalInertia(b3BodyId bodyId);
#endif

#if WEB
public static b3Vec3 b3Body_GetLocalCenter(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetLocalCenter_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalCenter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalCenter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetLocalCenter(b3BodyId bodyId);
#endif

#if WEB
public static b3Vec3 b3Body_GetWorldCenter(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetWorldCenter_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldCenter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldCenter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetWorldCenter(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetMassData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetMassData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetMassData(b3BodyId bodyId, b3MassData massData);

#if WEB
public static b3MassData b3Body_GetMassData(b3BodyId bodyId)
{
    b3MassData result = default;
    b3Body_GetMassData_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMassData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMassData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MassData b3Body_GetMassData(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ApplyMassFromShapes", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ApplyMassFromShapes", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ApplyMassFromShapes(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetLinearDamping", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetLinearDamping", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetLinearDamping(b3BodyId bodyId, float linearDamping);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLinearDamping", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLinearDamping", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetLinearDamping(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetAngularDamping", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetAngularDamping", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetAngularDamping(b3BodyId bodyId, float angularDamping);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetAngularDamping", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetAngularDamping", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetAngularDamping(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetGravityScale", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetGravityScale", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetGravityScale(b3BodyId bodyId, float gravityScale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetGravityScale", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetGravityScale", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetGravityScale(b3BodyId bodyId);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsAwake", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsAwake_native(b3BodyId bodyId);
public static bool b3Body_IsAwake(b3BodyId bodyId) => b3Body_IsAwake_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsAwake", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsAwake", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsAwake(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetAwake", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetAwake", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetAwake(b3BodyId bodyId, bool awake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_EnableSleep", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_EnableSleep", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_EnableSleep(b3BodyId bodyId, bool enableSleep);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsSleepEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsSleepEnabled_native(b3BodyId bodyId);
public static bool b3Body_IsSleepEnabled(b3BodyId bodyId) => b3Body_IsSleepEnabled_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsSleepEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsSleepEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsSleepEnabled(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetSleepThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetSleepThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetSleepThreshold(b3BodyId bodyId, float sleepThreshold);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetSleepThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetSleepThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetSleepThreshold(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetSafetyFactor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetSafetyFactor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetSafetyFactor(b3BodyId bodyId, float safetyFactor);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetSafetyFactor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetSafetyFactor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetSafetyFactor(b3BodyId bodyId);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsEnabled_native(b3BodyId bodyId);
public static bool b3Body_IsEnabled(b3BodyId bodyId) => b3Body_IsEnabled_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsEnabled(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_Disable", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_Disable", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_Disable(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_Enable", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_Enable", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_Enable(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetFixedRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetFixedRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetFixedRotation(b3BodyId bodyId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsFixedRotation", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsFixedRotation_native(b3BodyId bodyId);
public static bool b3Body_IsFixedRotation(b3BodyId bodyId) => b3Body_IsFixedRotation_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsFixedRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsFixedRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsFixedRotation(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_SetBullet", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_SetBullet", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_SetBullet(b3BodyId bodyId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsBullet", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsBullet_native(b3BodyId bodyId);
public static bool b3Body_IsBullet(b3BodyId bodyId) => b3Body_IsBullet_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsBullet", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsBullet", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsBullet(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_AllowFastRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_AllowFastRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_AllowFastRotation(b3BodyId bodyId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsFastRotationAllowed", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsFastRotationAllowed_native(b3BodyId bodyId);
public static bool b3Body_IsFastRotationAllowed(b3BodyId bodyId) => b3Body_IsFastRotationAllowed_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsFastRotationAllowed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsFastRotationAllowed", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsFastRotationAllowed(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_EnableContactRecycling", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_EnableContactRecycling", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_EnableContactRecycling(b3BodyId bodyId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_IsContactRecyclingEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_IsContactRecyclingEnabled_native(b3BodyId bodyId);
public static bool b3Body_IsContactRecyclingEnabled(b3BodyId bodyId) => b3Body_IsContactRecyclingEnabled_native(bodyId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_IsContactRecyclingEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_IsContactRecyclingEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_IsContactRecyclingEnabled(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_EnableHitEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_EnableHitEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_EnableHitEvents(b3BodyId bodyId, bool flag);

#if WEB
public static b3WorldId b3Body_GetWorld(b3BodyId bodyId)
{
    b3WorldId result = default;
    b3Body_GetWorld_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorld", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorld", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WorldId b3Body_GetWorld(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetShapeCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetShapeCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_GetShapeCount(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetShapes", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetShapes", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_GetShapes(b3BodyId bodyId, b3ShapeId* shapeArray, int capacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetJointCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetJointCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_GetJointCount(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetJoints", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetJoints", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_GetJoints(b3BodyId bodyId, b3JointId* jointArray, int capacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetContactCapacity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetContactCapacity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_GetContactCapacity(b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetContactData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetContactData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_GetContactData(b3BodyId bodyId, b3ContactData* contactData, int capacity);

#if WEB
public static b3AABB b3Body_ComputeAABB(b3BodyId bodyId)
{
    b3AABB result = default;
    b3Body_ComputeAABB_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ComputeAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ComputeAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3Body_ComputeAABB(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMinExtent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMinExtent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetMinExtent(b3BodyId bodyId);

#if WEB
public static b3Vec3 b3Body_GetMaxExtent(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetMaxExtent_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMaxExtent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMaxExtent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetMaxExtent(b3BodyId bodyId);
#endif

#if WEB
public static b3Vec3 b3Body_GetMaxExtentOrigin(b3BodyId bodyId)
{
    b3Vec3 result = default;
    b3Body_GetMaxExtentOrigin_internal(ref result, bodyId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMaxExtentOrigin", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMaxExtentOrigin", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Body_GetMaxExtentOrigin(b3BodyId bodyId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetClosestPoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetClosestPoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Body_GetClosestPoint(b3BodyId bodyId, b3Vec3* result, b3Vec3 target);

#if WEB
public static b3BodyCastResult b3Body_CastRay(b3BodyId bodyId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, float maxFraction, b3Transform bodyTransform)
{
    b3BodyCastResult result = default;
    b3Body_CastRay_internal(ref result, bodyId, origin, translation, filter, maxFraction, bodyTransform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_CastRay", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_CastRay", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyCastResult b3Body_CastRay(b3BodyId bodyId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, float maxFraction, b3Transform bodyTransform);
#endif

#if WEB
public static b3BodyCastResult b3Body_CastShape(b3BodyId bodyId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, float maxFraction, bool canEncroach, b3Transform bodyTransform)
{
    b3BodyCastResult result = default;
    b3Body_CastShape_internal(ref result, bodyId, origin, proxy, translation, filter, maxFraction, canEncroach, bodyTransform);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_CastShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_CastShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyCastResult b3Body_CastShape(b3BodyId bodyId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, float maxFraction, bool canEncroach, b3Transform bodyTransform);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3Body_OverlapShape", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Body_OverlapShape_native(b3BodyId bodyId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, b3Transform bodyTransform);
public static bool b3Body_OverlapShape(b3BodyId bodyId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, b3Transform bodyTransform) => b3Body_OverlapShape_native(bodyId, origin, proxy, filter, bodyTransform) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_OverlapShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_OverlapShape", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Body_OverlapShape(b3BodyId bodyId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, b3Transform bodyTransform);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_CollideMover", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_CollideMover", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Body_CollideMover(b3BodyId bodyId, b3BodyPlaneResult* bodyPlanes, int planeCapacity, b3Vec3 origin, in b3Capsule mover, b3QueryFilter filter, b3Transform bodyTransform);

#if WEB
public static b3BodyTOIResult b3Body_TimeOfImpactMover(b3BodyId bodyId, b3Vec3 origin, in b3Capsule mover, b3Vec3 moverTranslation, b3QueryFilter filter, b3Transform bodyTransform1, b3Transform bodyTransform2)
{
    b3BodyTOIResult result = default;
    b3Body_TimeOfImpactMover_internal(ref result, bodyId, origin, mover, moverTranslation, filter, bodyTransform1, bodyTransform2);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_TimeOfImpactMover", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_TimeOfImpactMover", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyTOIResult b3Body_TimeOfImpactMover(b3BodyId bodyId, b3Vec3 origin, in b3Capsule mover, b3Vec3 moverTranslation, b3QueryFilter filter, b3Transform bodyTransform1, b3Transform bodyTransform2);
#endif

#if WEB
public static b3ShapeId b3CreateSphereShape(b3BodyId bodyId, in b3ShapeDef def, in b3Sphere sphere)
{
    b3ShapeId result = default;
    b3CreateSphereShape_internal(ref result, bodyId, def, sphere);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateSphereShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateSphereShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateSphereShape(b3BodyId bodyId, in b3ShapeDef def, in b3Sphere sphere);
#endif

#if WEB
public static b3ShapeId b3CreateCapsuleShape(b3BodyId bodyId, in b3ShapeDef def, in b3Capsule capsule)
{
    b3ShapeId result = default;
    b3CreateCapsuleShape_internal(ref result, bodyId, def, capsule);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateCapsuleShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateCapsuleShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateCapsuleShape(b3BodyId bodyId, in b3ShapeDef def, in b3Capsule capsule);
#endif

#if WEB
public static b3ShapeId b3CreateHullShape(b3BodyId bodyId, in b3ShapeDef def, in b3HullData hull)
{
    b3ShapeId result = default;
    b3CreateHullShape_internal(ref result, bodyId, def, hull);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHullShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHullShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateHullShape(b3BodyId bodyId, in b3ShapeDef def, in b3HullData hull);
#endif

#if WEB
public static b3ShapeId b3CreateTransformedHullShape(b3BodyId bodyId, in b3ShapeDef def, in b3HullData hull, b3Transform transform, b3Vec3 scale)
{
    b3ShapeId result = default;
    b3CreateTransformedHullShape_internal(ref result, bodyId, def, hull, transform, scale);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateTransformedHullShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateTransformedHullShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateTransformedHullShape(b3BodyId bodyId, in b3ShapeDef def, in b3HullData hull, b3Transform transform, b3Vec3 scale);
#endif

#if WEB
public static b3ShapeId b3CreateMeshShape(b3BodyId bodyId, in b3ShapeDef def, in b3MeshData mesh, b3Vec3 scale)
{
    b3ShapeId result = default;
    b3CreateMeshShape_internal(ref result, bodyId, def, mesh, scale);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMeshShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMeshShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateMeshShape(b3BodyId bodyId, in b3ShapeDef def, in b3MeshData mesh, b3Vec3 scale);
#endif

#if WEB
public static b3ShapeId b3CreateHeightFieldShape(b3BodyId bodyId, in b3ShapeDef def, in b3HeightFieldData heightField)
{
    b3ShapeId result = default;
    b3CreateHeightFieldShape_internal(ref result, bodyId, def, heightField);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHeightFieldShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHeightFieldShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateHeightFieldShape(b3BodyId bodyId, in b3ShapeDef def, in b3HeightFieldData heightField);
#endif

#if WEB
public static b3ShapeId b3CreateBakedCompoundShape(b3BodyId bodyId, b3ShapeDef* def, in b3CompoundData compound)
{
    b3ShapeId result = default;
    b3CreateBakedCompoundShape_internal(ref result, bodyId, def, compound);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateBakedCompoundShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateBakedCompoundShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeId b3CreateBakedCompoundShape(b3BodyId bodyId, b3ShapeDef* def, in b3CompoundData compound);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyShape", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyShape", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyShape(b3ShapeId shapeId, bool updateBodyMass);

#if WEB
[DllImport("box3d", EntryPoint = "b3Shape_IsValid", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Shape_IsValid_native(b3ShapeId id);
public static bool b3Shape_IsValid(b3ShapeId id) => b3Shape_IsValid_native(id) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_IsValid", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_IsValid", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Shape_IsValid(b3ShapeId id);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetType", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetType", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ShapeType b3Shape_GetType(b3ShapeId shapeId);

#if WEB
public static b3BodyId b3Shape_GetBody(b3ShapeId shapeId)
{
    b3BodyId result = default;
    b3Shape_GetBody_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetBody", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetBody", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyId b3Shape_GetBody(b3ShapeId shapeId);
#endif

#if WEB
public static b3WorldId b3Shape_GetWorld(b3ShapeId shapeId)
{
    b3WorldId result = default;
    b3Shape_GetWorld_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetWorld", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetWorld", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WorldId b3Shape_GetWorld(b3ShapeId shapeId);
#endif

#if WEB
[DllImport("box3d", EntryPoint = "b3Shape_IsSensor", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Shape_IsSensor_native(b3ShapeId shapeId);
public static bool b3Shape_IsSensor(b3ShapeId shapeId) => b3Shape_IsSensor_native(shapeId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_IsSensor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_IsSensor", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Shape_IsSensor(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetName", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetName", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetName(b3ShapeId shapeId, [M(U.LPUTF8Str)] string name);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetName", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetName", CallingConvention = CallingConvention.Cdecl)]
#endif
private static extern IntPtr b3Shape_GetName_native(b3ShapeId shapeId);

public static string b3Shape_GetName(b3ShapeId shapeId)
{
    IntPtr ptr = b3Shape_GetName_native(shapeId);
    if (ptr == IntPtr.Zero)
        return "";

    // Manual UTF-8 to string conversion to avoid marshalling corruption
    try
    {
        return Marshal.PtrToStringUTF8(ptr) ?? "";
    }
    catch
    {
        // Fallback in case of any marshalling issues
        return "";
    }
}

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetUserData(b3ShapeId shapeId, void* userData);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* b3Shape_GetUserData(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetDensity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetDensity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetDensity(b3ShapeId shapeId, float density, bool updateBodyMass);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetDensity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetDensity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Shape_GetDensity(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetFriction", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetFriction", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetFriction(b3ShapeId shapeId, float friction);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetFriction", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetFriction", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Shape_GetFriction(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetRestitution", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetRestitution", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetRestitution(b3ShapeId shapeId, float restitution);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetRestitution", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetRestitution", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Shape_GetRestitution(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetSurfaceMaterial(b3ShapeId shapeId, b3SurfaceMaterial surfaceMaterial);

#if WEB
public static b3SurfaceMaterial b3Shape_GetSurfaceMaterial(b3ShapeId shapeId)
{
    b3SurfaceMaterial result = default;
    b3Shape_GetSurfaceMaterial_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SurfaceMaterial b3Shape_GetSurfaceMaterial(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetMeshMaterialCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetMeshMaterialCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Shape_GetMeshMaterialCount(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetMeshMaterial", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetMeshMaterial", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetMeshMaterial(b3ShapeId shapeId, b3SurfaceMaterial surfaceMaterial, int index);

#if WEB
public static b3SurfaceMaterial b3Shape_GetMeshSurfaceMaterial(b3ShapeId shapeId, int index)
{
    b3SurfaceMaterial result = default;
    b3Shape_GetMeshSurfaceMaterial_internal(ref result, shapeId, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetMeshSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetMeshSurfaceMaterial", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3SurfaceMaterial b3Shape_GetMeshSurfaceMaterial(b3ShapeId shapeId, int index);
#endif

#if WEB
public static b3Filter b3Shape_GetFilter(b3ShapeId shapeId)
{
    b3Filter result = default;
    b3Shape_GetFilter_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetFilter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetFilter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Filter b3Shape_GetFilter(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetFilter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetFilter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetFilter(b3ShapeId shapeId, b3Filter filter, bool invokeContacts);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_EnableSensorEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_EnableSensorEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_EnableSensorEvents(b3ShapeId shapeId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Shape_AreSensorEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Shape_AreSensorEventsEnabled_native(b3ShapeId shapeId);
public static bool b3Shape_AreSensorEventsEnabled(b3ShapeId shapeId) => b3Shape_AreSensorEventsEnabled_native(shapeId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_AreSensorEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_AreSensorEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Shape_AreSensorEventsEnabled(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_EnableContactEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_EnableContactEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_EnableContactEvents(b3ShapeId shapeId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Shape_AreContactEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Shape_AreContactEventsEnabled_native(b3ShapeId shapeId);
public static bool b3Shape_AreContactEventsEnabled(b3ShapeId shapeId) => b3Shape_AreContactEventsEnabled_native(shapeId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_AreContactEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_AreContactEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Shape_AreContactEventsEnabled(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_EnablePreSolveEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_EnablePreSolveEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_EnablePreSolveEvents(b3ShapeId shapeId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Shape_ArePreSolveEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Shape_ArePreSolveEventsEnabled_native(b3ShapeId shapeId);
public static bool b3Shape_ArePreSolveEventsEnabled(b3ShapeId shapeId) => b3Shape_ArePreSolveEventsEnabled_native(shapeId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_ArePreSolveEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_ArePreSolveEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Shape_ArePreSolveEventsEnabled(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_EnableHitEvents", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_EnableHitEvents", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_EnableHitEvents(b3ShapeId shapeId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3Shape_AreHitEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Shape_AreHitEventsEnabled_native(b3ShapeId shapeId);
public static bool b3Shape_AreHitEventsEnabled(b3ShapeId shapeId) => b3Shape_AreHitEventsEnabled_native(shapeId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_AreHitEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_AreHitEventsEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Shape_AreHitEventsEnabled(b3ShapeId shapeId);
#endif

#if WEB
public static b3CastOutput b3Shape_RayCast(b3ShapeId shapeId, b3Vec3 origin, b3Vec3 translation)
{
    b3CastOutput result = default;
    b3Shape_RayCast_internal(ref result, shapeId, origin, translation);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_RayCast", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_RayCast", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CastOutput b3Shape_RayCast(b3ShapeId shapeId, b3Vec3 origin, b3Vec3 translation);
#endif

#if WEB
public static b3Sphere b3Shape_GetSphere(b3ShapeId shapeId)
{
    b3Sphere result = default;
    b3Shape_GetSphere_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Sphere b3Shape_GetSphere(b3ShapeId shapeId);
#endif

#if WEB
public static b3Capsule b3Shape_GetCapsule(b3ShapeId shapeId)
{
    b3Capsule result = default;
    b3Shape_GetCapsule_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Capsule b3Shape_GetCapsule(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HullData* b3Shape_GetHull(b3ShapeId shapeId);

#if WEB
public static b3Mesh b3Shape_GetMesh(b3ShapeId shapeId)
{
    b3Mesh result = default;
    b3Shape_GetMesh_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Mesh b3Shape_GetMesh(b3ShapeId shapeId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetHeightField", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetHeightField", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3HeightFieldData* b3Shape_GetHeightField(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetCompound", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetCompound", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3CompoundData* b3Shape_GetCompound(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetSphere", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetSphere", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetSphere(b3ShapeId shapeId, in b3Sphere sphere);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetCapsule", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetCapsule", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetCapsule(b3ShapeId shapeId, in b3Capsule capsule);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetHull", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetHull", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetHull(b3ShapeId shapeId, in b3HullData hull);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_SetMesh", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_SetMesh", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_SetMesh(b3ShapeId shapeId, in b3MeshData meshData, b3Vec3 scale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetContactCapacity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetContactCapacity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Shape_GetContactCapacity(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetContactData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetContactData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Shape_GetContactData(b3ShapeId shapeId, b3ContactData* contactData, int capacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetSensorCapacity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetSensorCapacity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Shape_GetSensorCapacity(b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetSensorData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetSensorData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int b3Shape_GetSensorData(b3ShapeId shapeId, b3ShapeId* visitorIds, int capacity);

#if WEB
public static b3AABB b3Shape_GetAABB(b3ShapeId shapeId)
{
    b3AABB result = default;
    b3Shape_GetAABB_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetAABB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetAABB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3AABB b3Shape_GetAABB(b3ShapeId shapeId);
#endif

#if WEB
public static b3MassData b3Shape_ComputeMassData(b3ShapeId shapeId)
{
    b3MassData result = default;
    b3Shape_ComputeMassData_internal(ref result, shapeId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_ComputeMassData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_ComputeMassData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3MassData b3Shape_ComputeMassData(b3ShapeId shapeId);
#endif

#if WEB
public static b3Vec3 b3Shape_GetClosestPoint(b3ShapeId shapeId, b3Vec3 target)
{
    b3Vec3 result = default;
    b3Shape_GetClosestPoint_internal(ref result, shapeId, target);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetClosestPoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetClosestPoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Shape_GetClosestPoint(b3ShapeId shapeId, b3Vec3 target);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_ApplyWind", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_ApplyWind", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_ApplyWind(b3ShapeId shapeId, b3Vec3 wind, float drag, float lift, float maxSpeed, bool wake);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DestroyJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DestroyJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DestroyJoint(b3JointId jointId, bool wakeAttached);

#if WEB
[DllImport("box3d", EntryPoint = "b3Joint_IsValid", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Joint_IsValid_native(b3JointId id);
public static bool b3Joint_IsValid(b3JointId id) => b3Joint_IsValid_native(id) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_IsValid", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_IsValid", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Joint_IsValid(b3JointId id);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetType", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetType", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointType b3Joint_GetType(b3JointId jointId);

#if WEB
public static b3BodyId b3Joint_GetBodyA(b3JointId jointId)
{
    b3BodyId result = default;
    b3Joint_GetBodyA_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetBodyA", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetBodyA", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyId b3Joint_GetBodyA(b3JointId jointId);
#endif

#if WEB
public static b3BodyId b3Joint_GetBodyB(b3JointId jointId)
{
    b3BodyId result = default;
    b3Joint_GetBodyB_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetBodyB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetBodyB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3BodyId b3Joint_GetBodyB(b3JointId jointId);
#endif

#if WEB
public static b3WorldId b3Joint_GetWorld(b3JointId jointId)
{
    b3WorldId result = default;
    b3Joint_GetWorld_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetWorld", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetWorld", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3WorldId b3Joint_GetWorld(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetLocalFrameA", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetLocalFrameA", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetLocalFrameA(b3JointId jointId, b3Transform localFrame);

#if WEB
public static b3Transform b3Joint_GetLocalFrameA(b3JointId jointId)
{
    b3Transform result = default;
    b3Joint_GetLocalFrameA_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetLocalFrameA", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetLocalFrameA", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Transform b3Joint_GetLocalFrameA(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetLocalFrameB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetLocalFrameB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetLocalFrameB(b3JointId jointId, b3Transform localFrame);

#if WEB
public static b3Transform b3Joint_GetLocalFrameB(b3JointId jointId)
{
    b3Transform result = default;
    b3Joint_GetLocalFrameB_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetLocalFrameB", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetLocalFrameB", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Transform b3Joint_GetLocalFrameB(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetCollideConnected", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetCollideConnected", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetCollideConnected(b3JointId jointId, bool shouldCollide);

#if WEB
[DllImport("box3d", EntryPoint = "b3Joint_GetCollideConnected", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Joint_GetCollideConnected_native(b3JointId jointId);
public static bool b3Joint_GetCollideConnected(b3JointId jointId) => b3Joint_GetCollideConnected_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetCollideConnected", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetCollideConnected", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Joint_GetCollideConnected(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetUserData(b3JointId jointId, void* userData);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetUserData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* b3Joint_GetUserData(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_WakeBodies", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_WakeBodies", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_WakeBodies(b3JointId jointId);

#if WEB
[DllImport("box3d", EntryPoint = "b3Joint_IsAwake", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Joint_IsAwake_native(b3JointId jointId);
public static bool b3Joint_IsAwake(b3JointId jointId) => b3Joint_IsAwake_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_IsAwake", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_IsAwake", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Joint_IsAwake(b3JointId jointId);
#endif

#if WEB
public static b3Vec3 b3Joint_GetConstraintForce(b3JointId jointId)
{
    b3Vec3 result = default;
    b3Joint_GetConstraintForce_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetConstraintForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetConstraintForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Joint_GetConstraintForce(b3JointId jointId);
#endif

#if WEB
public static b3Vec3 b3Joint_GetConstraintTorque(b3JointId jointId)
{
    b3Vec3 result = default;
    b3Joint_GetConstraintTorque_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetConstraintTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetConstraintTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3Joint_GetConstraintTorque(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetLinearSeparation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetLinearSeparation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Joint_GetLinearSeparation(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetAngularSeparation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetAngularSeparation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Joint_GetAngularSeparation(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetConstraintTuning", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetConstraintTuning", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetConstraintTuning(b3JointId jointId, float hertz, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetConstraintTuning", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetConstraintTuning", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetConstraintTuning(b3JointId jointId, ref float hertz, ref float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetForceThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetForceThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetForceThreshold(b3JointId jointId, float threshold);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetForceThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetForceThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Joint_GetForceThreshold(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_SetTorqueThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_SetTorqueThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_SetTorqueThreshold(b3JointId jointId, float threshold);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetTorqueThreshold", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetTorqueThreshold", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3Joint_GetTorqueThreshold(b3JointId jointId);

#if WEB
public static b3JointId b3CreateParallelJoint(b3WorldId worldId, in b3ParallelJointDef def)
{
    b3JointId result = default;
    b3CreateParallelJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateParallelJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateParallelJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateParallelJoint(b3WorldId worldId, in b3ParallelJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ParallelJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ParallelJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ParallelJoint_SetSpringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ParallelJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ParallelJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ParallelJoint_SetSpringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ParallelJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ParallelJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3ParallelJoint_GetSpringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ParallelJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ParallelJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3ParallelJoint_GetSpringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ParallelJoint_SetMaxTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ParallelJoint_SetMaxTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ParallelJoint_SetMaxTorque(b3JointId jointId, float force);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ParallelJoint_GetMaxTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ParallelJoint_GetMaxTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3ParallelJoint_GetMaxTorque(b3JointId jointId);

#if WEB
public static b3JointId b3CreateMotionLockJoint(b3WorldId worldId, in b3MotionLockJointDef def)
{
    b3JointId result = default;
    b3CreateMotionLockJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMotionLockJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMotionLockJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateMotionLockJoint(b3WorldId worldId, in b3MotionLockJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotionLockJoint_EnableLinearLock", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotionLockJoint_EnableLinearLock", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotionLockJoint_EnableLinearLock(b3JointId jointId, int axis, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3MotionLockJoint_IsLinearLockEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3MotionLockJoint_IsLinearLockEnabled_native(b3JointId jointId, int axis);
public static bool b3MotionLockJoint_IsLinearLockEnabled(b3JointId jointId, int axis) => b3MotionLockJoint_IsLinearLockEnabled_native(jointId, axis) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotionLockJoint_IsLinearLockEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotionLockJoint_IsLinearLockEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3MotionLockJoint_IsLinearLockEnabled(b3JointId jointId, int axis);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotionLockJoint_EnableAngularLock", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotionLockJoint_EnableAngularLock", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotionLockJoint_EnableAngularLock(b3JointId jointId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3MotionLockJoint_IsAngularLockEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3MotionLockJoint_IsAngularLockEnabled_native(b3JointId jointId);
public static bool b3MotionLockJoint_IsAngularLockEnabled(b3JointId jointId) => b3MotionLockJoint_IsAngularLockEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotionLockJoint_IsAngularLockEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotionLockJoint_IsAngularLockEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3MotionLockJoint_IsAngularLockEnabled(b3JointId jointId);
#endif

#if WEB
public static b3JointId b3CreateDistanceJoint(b3WorldId worldId, in b3DistanceJointDef def)
{
    b3JointId result = default;
    b3CreateDistanceJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateDistanceJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateDistanceJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateDistanceJoint(b3WorldId worldId, in b3DistanceJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetLength(b3JointId jointId, float length);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_EnableSpring(b3JointId jointId, bool enableSpring);

#if WEB
[DllImport("box3d", EntryPoint = "b3DistanceJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3DistanceJoint_IsSpringEnabled_native(b3JointId jointId);
public static bool b3DistanceJoint_IsSpringEnabled(b3JointId jointId) => b3DistanceJoint_IsSpringEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3DistanceJoint_IsSpringEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetSpringForceRange", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetSpringForceRange", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetSpringForceRange(b3JointId jointId, float lowerForce, float upperForce);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetSpringForceRange", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetSpringForceRange", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_GetSpringForceRange(b3JointId jointId, ref float lowerForce, ref float upperForce);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetSpringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetSpringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetSpringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetSpringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_EnableLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_EnableLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_EnableLimit(b3JointId jointId, bool enableLimit);

#if WEB
[DllImport("box3d", EntryPoint = "b3DistanceJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3DistanceJoint_IsLimitEnabled_native(b3JointId jointId);
public static bool b3DistanceJoint_IsLimitEnabled(b3JointId jointId) => b3DistanceJoint_IsLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3DistanceJoint_IsLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetLengthRange", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetLengthRange", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetLengthRange(b3JointId jointId, float minLength, float maxLength);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetMinLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetMinLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetMinLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetMaxLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetMaxLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetMaxLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetCurrentLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetCurrentLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetCurrentLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_EnableMotor(b3JointId jointId, bool enableMotor);

#if WEB
[DllImport("box3d", EntryPoint = "b3DistanceJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3DistanceJoint_IsMotorEnabled_native(b3JointId jointId);
public static bool b3DistanceJoint_IsMotorEnabled(b3JointId jointId) => b3DistanceJoint_IsMotorEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3DistanceJoint_IsMotorEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetMotorSpeed(b3JointId jointId, float motorSpeed);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetMotorSpeed(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_SetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_SetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DistanceJoint_SetMaxMotorForce(b3JointId jointId, float force);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetMaxMotorForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DistanceJoint_GetMotorForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DistanceJoint_GetMotorForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3DistanceJoint_GetMotorForce(b3JointId jointId);

#if WEB
public static b3JointId b3CreateMotorJoint(b3WorldId worldId, in b3MotorJointDef def)
{
    b3JointId result = default;
    b3CreateMotorJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMotorJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMotorJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateMotorJoint(b3WorldId worldId, in b3MotorJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetLinearVelocity(b3JointId jointId, b3Vec3 velocity);

#if WEB
public static b3Vec3 b3MotorJoint_GetLinearVelocity(b3JointId jointId)
{
    b3Vec3 result = default;
    b3MotorJoint_GetLinearVelocity_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3MotorJoint_GetLinearVelocity(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetAngularVelocity(b3JointId jointId, b3Vec3 velocity);

#if WEB
public static b3Vec3 b3MotorJoint_GetAngularVelocity(b3JointId jointId)
{
    b3Vec3 result = default;
    b3MotorJoint_GetAngularVelocity_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetAngularVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3MotorJoint_GetAngularVelocity(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetMaxVelocityForce(b3JointId jointId, float maxForce);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetMaxVelocityForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetMaxVelocityTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetMaxVelocityTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetMaxVelocityTorque(b3JointId jointId, float maxTorque);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetMaxVelocityTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetMaxVelocityTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetMaxVelocityTorque(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetLinearHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetLinearHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetLinearDampingRatio(b3JointId jointId, float damping);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetLinearDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetAngularHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetAngularHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetAngularDampingRatio(b3JointId jointId, float damping);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetAngularDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetMaxSpringForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetMaxSpringForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetMaxSpringForce(b3JointId jointId, float maxForce);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetMaxSpringForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetMaxSpringForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetMaxSpringForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_SetMaxSpringTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_SetMaxSpringTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_SetMaxSpringTorque(b3JointId jointId, float maxTorque);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetMaxSpringTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetMaxSpringTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MotorJoint_GetMaxSpringTorque(b3JointId jointId);

#if WEB
public static b3JointId b3CreateMoverJoint(b3WorldId worldId, in b3MoverJointDef def)
{
    b3JointId result = default;
    b3CreateMoverJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMoverJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMoverJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateMoverJoint(b3WorldId worldId, in b3MoverJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MoverJoint_SetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MoverJoint_SetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MoverJoint_SetLinearVelocity(b3JointId jointId, b3Vec3 velocity);

#if WEB
public static b3Vec3 b3MoverJoint_GetLinearVelocity(b3JointId jointId)
{
    b3Vec3 result = default;
    b3MoverJoint_GetLinearVelocity_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MoverJoint_GetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MoverJoint_GetLinearVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3MoverJoint_GetLinearVelocity(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MoverJoint_SetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MoverJoint_SetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MoverJoint_SetMaxVelocityForce(b3JointId jointId, float maxForce);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MoverJoint_GetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MoverJoint_GetMaxVelocityForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3MoverJoint_GetMaxVelocityForce(b3JointId jointId);

#if WEB
public static b3JointId b3CreatePogoJoint(b3WorldId worldId, in b3PogoJointDef def)
{
    b3JointId result = default;
    b3CreatePogoJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreatePogoJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreatePogoJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreatePogoJoint(b3WorldId worldId, in b3PogoJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_SetRestLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_SetRestLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_SetRestLength(b3JointId jointId, float length);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetRestLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetRestLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetRestLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_SetSpringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetSpringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_SetSpringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetSpringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_SetMaxTensionForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_SetMaxTensionForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_SetMaxTensionForce(b3JointId jointId, float force);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetMaxTensionForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetMaxTensionForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetMaxTensionForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_SetMaxCompressionForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_SetMaxCompressionForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_SetMaxCompressionForce(b3JointId jointId, float force);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetMaxCompressionForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetMaxCompressionForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetMaxCompressionForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_SetNormal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_SetNormal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_SetNormal(b3JointId jointId, b3Vec3 normal);

#if WEB
public static b3Vec3 b3PogoJoint_GetNormal(b3JointId jointId)
{
    b3Vec3 result = default;
    b3PogoJoint_GetNormal_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetNormal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetNormal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3PogoJoint_GetNormal(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetCurrentLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetCurrentLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetCurrentLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetCurrentSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetCurrentSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetCurrentSpeed(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PogoJoint_GetImpulse(b3JointId jointId);

#if WEB
public static b3JointId b3CreateFilterJoint(b3WorldId worldId, in b3FilterJointDef def)
{
    b3JointId result = default;
    b3CreateFilterJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateFilterJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateFilterJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateFilterJoint(b3WorldId worldId, in b3FilterJointDef def);
#endif

#if WEB
public static b3JointId b3CreatePrismaticJoint(b3WorldId worldId, in b3PrismaticJointDef def)
{
    b3JointId result = default;
    b3CreatePrismaticJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreatePrismaticJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreatePrismaticJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreatePrismaticJoint(b3WorldId worldId, in b3PrismaticJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_EnableSpring(b3JointId jointId, bool enableSpring);

#if WEB
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3PrismaticJoint_IsSpringEnabled_native(b3JointId jointId);
public static bool b3PrismaticJoint_IsSpringEnabled(b3JointId jointId) => b3PrismaticJoint_IsSpringEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3PrismaticJoint_IsSpringEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_SetSpringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetSpringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_SetSpringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetSpringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_SetTargetTranslation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_SetTargetTranslation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_SetTargetTranslation(b3JointId jointId, float targetTranslation);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetTargetTranslation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetTargetTranslation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetTargetTranslation(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_EnableLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_EnableLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_EnableLimit(b3JointId jointId, bool enableLimit);

#if WEB
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3PrismaticJoint_IsLimitEnabled_native(b3JointId jointId);
public static bool b3PrismaticJoint_IsLimitEnabled(b3JointId jointId) => b3PrismaticJoint_IsLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3PrismaticJoint_IsLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetLowerLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetLowerLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetLowerLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetUpperLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetUpperLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetUpperLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_SetLimits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_SetLimits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_SetLimits(b3JointId jointId, float lower, float upper);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_EnableMotor(b3JointId jointId, bool enableMotor);

#if WEB
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3PrismaticJoint_IsMotorEnabled_native(b3JointId jointId);
public static bool b3PrismaticJoint_IsMotorEnabled(b3JointId jointId) => b3PrismaticJoint_IsMotorEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3PrismaticJoint_IsMotorEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_SetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_SetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_SetMotorSpeed(b3JointId jointId, float motorSpeed);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetMotorSpeed(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_SetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_SetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PrismaticJoint_SetMaxMotorForce(b3JointId jointId, float force);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetMaxMotorForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetMaxMotorForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetMotorForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetMotorForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetMotorForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetTranslation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetTranslation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetTranslation(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PrismaticJoint_GetSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PrismaticJoint_GetSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3PrismaticJoint_GetSpeed(b3JointId jointId);

#if WEB
public static b3JointId b3CreateRevoluteJoint(b3WorldId worldId, in b3RevoluteJointDef def)
{
    b3JointId result = default;
    b3CreateRevoluteJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateRevoluteJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateRevoluteJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateRevoluteJoint(b3WorldId worldId, in b3RevoluteJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_EnableSpring(b3JointId jointId, bool enableSpring);

#if WEB
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RevoluteJoint_IsSpringEnabled_native(b3JointId jointId);
public static bool b3RevoluteJoint_IsSpringEnabled(b3JointId jointId) => b3RevoluteJoint_IsSpringEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RevoluteJoint_IsSpringEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_SetSpringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetSpringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_SetSpringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetSpringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_SetTargetAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_SetTargetAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_SetTargetAngle(b3JointId jointId, float targetRadians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetTargetAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetTargetAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetTargetAngle(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetAngle(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_EnableLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_EnableLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_EnableLimit(b3JointId jointId, bool enableLimit);

#if WEB
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RevoluteJoint_IsLimitEnabled_native(b3JointId jointId);
public static bool b3RevoluteJoint_IsLimitEnabled(b3JointId jointId) => b3RevoluteJoint_IsLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_IsLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RevoluteJoint_IsLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetLowerLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetLowerLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetLowerLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetUpperLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetUpperLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetUpperLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_SetLimits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_SetLimits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_SetLimits(b3JointId jointId, float lowerLimitRadians, float upperLimitRadians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_EnableMotor(b3JointId jointId, bool enableMotor);

#if WEB
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3RevoluteJoint_IsMotorEnabled_native(b3JointId jointId);
public static bool b3RevoluteJoint_IsMotorEnabled(b3JointId jointId) => b3RevoluteJoint_IsMotorEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3RevoluteJoint_IsMotorEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_SetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_SetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_SetMotorSpeed(b3JointId jointId, float motorSpeed);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetMotorSpeed(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetMotorTorque(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_SetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_SetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RevoluteJoint_SetMaxMotorTorque(b3JointId jointId, float torque);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RevoluteJoint_GetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RevoluteJoint_GetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3RevoluteJoint_GetMaxMotorTorque(b3JointId jointId);

#if WEB
public static b3JointId b3CreateSphericalJoint(b3WorldId worldId, in b3SphericalJointDef def)
{
    b3JointId result = default;
    b3CreateSphericalJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateSphericalJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateSphericalJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateSphericalJoint(b3WorldId worldId, in b3SphericalJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_EnableConeLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_EnableConeLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_EnableConeLimit(b3JointId jointId, bool enableLimit);

#if WEB
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsConeLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3SphericalJoint_IsConeLimitEnabled_native(b3JointId jointId);
public static bool b3SphericalJoint_IsConeLimitEnabled(b3JointId jointId) => b3SphericalJoint_IsConeLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_IsConeLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsConeLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3SphericalJoint_IsConeLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetConeLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetConeLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetConeLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetConeLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetConeLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetConeLimit(b3JointId jointId, float angleRadians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetConeAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetConeAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetConeAngle(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_EnableTwistLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_EnableTwistLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_EnableTwistLimit(b3JointId jointId, bool enableLimit);

#if WEB
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsTwistLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3SphericalJoint_IsTwistLimitEnabled_native(b3JointId jointId);
public static bool b3SphericalJoint_IsTwistLimitEnabled(b3JointId jointId) => b3SphericalJoint_IsTwistLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_IsTwistLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsTwistLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3SphericalJoint_IsTwistLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetLowerTwistLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetLowerTwistLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetLowerTwistLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetUpperTwistLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetUpperTwistLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetUpperTwistLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetTwistLimits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetTwistLimits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetTwistLimits(b3JointId jointId, float lowerLimitRadians, float upperLimitRadians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetTwistAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetTwistAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetTwistAngle(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_EnableSpring", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_EnableSpring(b3JointId jointId, bool enableSpring);

#if WEB
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3SphericalJoint_IsSpringEnabled_native(b3JointId jointId);
public static bool b3SphericalJoint_IsSpringEnabled(b3JointId jointId) => b3SphericalJoint_IsSpringEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsSpringEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3SphericalJoint_IsSpringEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetSpringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetSpringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetSpringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetSpringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetSpringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetSpringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetTargetRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetTargetRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetTargetRotation(b3JointId jointId, b3Quat targetRotation);

#if WEB
public static b3Quat b3SphericalJoint_GetTargetRotation(b3JointId jointId)
{
    b3Quat result = default;
    b3SphericalJoint_GetTargetRotation_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetTargetRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetTargetRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Quat b3SphericalJoint_GetTargetRotation(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_EnableMotor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_EnableMotor(b3JointId jointId, bool enableMotor);

#if WEB
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3SphericalJoint_IsMotorEnabled_native(b3JointId jointId);
public static bool b3SphericalJoint_IsMotorEnabled(b3JointId jointId) => b3SphericalJoint_IsMotorEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_IsMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3SphericalJoint_IsMotorEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetMotorVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetMotorVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetMotorVelocity(b3JointId jointId, b3Vec3 motorVelocity);

#if WEB
public static b3Vec3 b3SphericalJoint_GetMotorVelocity(b3JointId jointId)
{
    b3Vec3 result = default;
    b3SphericalJoint_GetMotorVelocity_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetMotorVelocity", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetMotorVelocity", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3SphericalJoint_GetMotorVelocity(b3JointId jointId);
#endif

#if WEB
public static b3Vec3 b3SphericalJoint_GetMotorTorque(b3JointId jointId)
{
    b3Vec3 result = default;
    b3SphericalJoint_GetMotorTorque_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3SphericalJoint_GetMotorTorque(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_SetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_SetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_SetMaxMotorTorque(b3JointId jointId, float torque);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetMaxMotorTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3SphericalJoint_GetMaxMotorTorque(b3JointId jointId);

#if WEB
public static b3JointId b3CreateTireJoint(b3WorldId worldId, in b3TireJointDef def)
{
    b3JointId result = default;
    b3CreateTireJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateTireJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateTireJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateTireJoint(b3WorldId worldId, in b3TireJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_SetContact", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_SetContact", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3TireJoint_SetContact(b3JointId jointId, b3Vec3 localPointA, b3Vec3 normal);

#if WEB
public static b3Vec3 b3TireJoint_GetNormal(b3JointId jointId)
{
    b3Vec3 result = default;
    b3TireJoint_GetNormal_internal(ref result, jointId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetNormal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetNormal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3Vec3 b3TireJoint_GetNormal(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_SetBrakeForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_SetBrakeForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3TireJoint_SetBrakeForce(b3JointId jointId, float force);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetBrakeForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetBrakeForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetBrakeForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetSuspensionLength", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetSuspensionLength", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetSuspensionLength(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetNormalForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetNormalForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetNormalForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetLateralForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetLateralForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetLateralForce(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetRollingForce", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetRollingForce", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetRollingForce(b3JointId jointId);

#if WEB
[DllImport("box3d", EntryPoint = "b3TireJoint_IsSaturated", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3TireJoint_IsSaturated_native(b3JointId jointId);
public static bool b3TireJoint_IsSaturated(b3JointId jointId) => b3TireJoint_IsSaturated_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_IsSaturated", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_IsSaturated", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3TireJoint_IsSaturated(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetSuspensionImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetSuspensionImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetSuspensionImpulse(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetStopImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetStopImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetStopImpulse(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetLateralImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetLateralImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetLateralImpulse(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetRollingImpulse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetRollingImpulse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3TireJoint_GetRollingImpulse(b3JointId jointId);

#if WEB
public static b3JointId b3CreateWeldJoint(b3WorldId worldId, in b3WeldJointDef def)
{
    b3JointId result = default;
    b3CreateWeldJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWeldJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWeldJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateWeldJoint(b3WorldId worldId, in b3WeldJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_SetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_SetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WeldJoint_SetLinearHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_GetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_GetLinearHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WeldJoint_GetLinearHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_SetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_SetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WeldJoint_SetLinearDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_GetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_GetLinearDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WeldJoint_GetLinearDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_SetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_SetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WeldJoint_SetAngularHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_GetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_GetAngularHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WeldJoint_GetAngularHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_SetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_SetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WeldJoint_SetAngularDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WeldJoint_GetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WeldJoint_GetAngularDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WeldJoint_GetAngularDampingRatio(b3JointId jointId);

#if WEB
public static b3JointId b3CreateWheelJoint(b3WorldId worldId, in b3WheelJointDef def)
{
    b3JointId result = default;
    b3CreateWheelJoint_internal(ref result, worldId, def);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWheelJoint", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWheelJoint", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3JointId b3CreateWheelJoint(b3WorldId worldId, in b3WheelJointDef def);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_EnableSuspension", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_EnableSuspension", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_EnableSuspension(b3JointId jointId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSuspensionEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3WheelJoint_IsSuspensionEnabled_native(b3JointId jointId);
public static bool b3WheelJoint_IsSuspensionEnabled(b3JointId jointId) => b3WheelJoint_IsSuspensionEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_IsSuspensionEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSuspensionEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3WheelJoint_IsSuspensionEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSuspensionHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSuspensionHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSuspensionHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSuspensionHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSuspensionHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSuspensionHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSuspensionDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSuspensionDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSuspensionDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSuspensionDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSuspensionDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSuspensionDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_EnableSuspensionLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_EnableSuspensionLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_EnableSuspensionLimit(b3JointId jointId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSuspensionLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3WheelJoint_IsSuspensionLimitEnabled_native(b3JointId jointId);
public static bool b3WheelJoint_IsSuspensionLimitEnabled(b3JointId jointId) => b3WheelJoint_IsSuspensionLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_IsSuspensionLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSuspensionLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3WheelJoint_IsSuspensionLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetLowerSuspensionLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetLowerSuspensionLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetLowerSuspensionLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetUpperSuspensionLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetUpperSuspensionLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetUpperSuspensionLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSuspensionLimits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSuspensionLimits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSuspensionLimits(b3JointId jointId, float lower, float upper);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_EnableSpinMotor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_EnableSpinMotor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_EnableSpinMotor(b3JointId jointId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSpinMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3WheelJoint_IsSpinMotorEnabled_native(b3JointId jointId);
public static bool b3WheelJoint_IsSpinMotorEnabled(b3JointId jointId) => b3WheelJoint_IsSpinMotorEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_IsSpinMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSpinMotorEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3WheelJoint_IsSpinMotorEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSpinMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSpinMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSpinMotorSpeed(b3JointId jointId, float speed);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSpinMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSpinMotorSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSpinMotorSpeed(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetMaxSpinTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetMaxSpinTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetMaxSpinTorque(b3JointId jointId, float torque);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetMaxSpinTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetMaxSpinTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetMaxSpinTorque(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSpinSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSpinSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSpinSpeed(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSpinTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSpinTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSpinTorque(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_EnableSteering", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_EnableSteering", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_EnableSteering(b3JointId jointId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSteeringEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3WheelJoint_IsSteeringEnabled_native(b3JointId jointId);
public static bool b3WheelJoint_IsSteeringEnabled(b3JointId jointId) => b3WheelJoint_IsSteeringEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_IsSteeringEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSteeringEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3WheelJoint_IsSteeringEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSteeringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSteeringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSteeringHertz(b3JointId jointId, float hertz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSteeringHertz", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSteeringHertz", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSteeringHertz(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSteeringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSteeringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSteeringDampingRatio(b3JointId jointId, float dampingRatio);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSteeringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSteeringDampingRatio", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSteeringDampingRatio(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetMaxSteeringTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetMaxSteeringTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetMaxSteeringTorque(b3JointId jointId, float torque);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetMaxSteeringTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetMaxSteeringTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetMaxSteeringTorque(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_EnableSteeringLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_EnableSteeringLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_EnableSteeringLimit(b3JointId jointId, bool flag);

#if WEB
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSteeringLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3WheelJoint_IsSteeringLimitEnabled_native(b3JointId jointId);
public static bool b3WheelJoint_IsSteeringLimitEnabled(b3JointId jointId) => b3WheelJoint_IsSteeringLimitEnabled_native(jointId) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_IsSteeringLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_IsSteeringLimitEnabled", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3WheelJoint_IsSteeringLimitEnabled(b3JointId jointId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetLowerSteeringLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetLowerSteeringLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetLowerSteeringLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetUpperSteeringLimit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetUpperSteeringLimit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetUpperSteeringLimit(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetSteeringLimits", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetSteeringLimits", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetSteeringLimits(b3JointId jointId, float lowerRadians, float upperRadians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_SetTargetSteeringAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_SetTargetSteeringAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3WheelJoint_SetTargetSteeringAngle(b3JointId jointId, float radians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetTargetSteeringAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetTargetSteeringAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetTargetSteeringAngle(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSteeringAngle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSteeringAngle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSteeringAngle(b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3WheelJoint_GetSteeringTorque", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3WheelJoint_GetSteeringTorque", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float b3WheelJoint_GetSteeringTorque(b3JointId jointId);

#if WEB
[DllImport("box3d", EntryPoint = "b3Contact_IsValid", CallingConvention = CallingConvention.Cdecl)]
private static extern int b3Contact_IsValid_native(b3ContactId id);
public static bool b3Contact_IsValid(b3ContactId id) => b3Contact_IsValid_native(id) != 0;
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Contact_IsValid", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Contact_IsValid", CallingConvention = CallingConvention.Cdecl)]
#endif
[return: M(U.I1)]
public static extern bool b3Contact_IsValid(b3ContactId id);
#endif

#if WEB
public static b3ContactData b3Contact_GetData(b3ContactId contactId)
{
    b3ContactData result = default;
    b3Contact_GetData_internal(ref result, contactId);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Contact_GetData", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Contact_GetData", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern b3ContactData b3Contact_GetData(b3ContactId contactId);
#endif

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetVersion_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetVersion_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetVersion_internal(ref b3Version result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCosSin_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCosSin_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeCosSin_internal(ref b3CosSin result, float radians);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeQuatFromMatrix_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeQuatFromMatrix_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MakeQuatFromMatrix_internal(ref b3Quat result, in b3Matrix3 m);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeQuatBetweenUnitVectors_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeQuatBetweenUnitVectors_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeQuatBetweenUnitVectors_internal(ref b3Quat result, b3Vec3 v1, b3Vec3 v2);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Steiner_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Steiner_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Steiner_internal(ref b3Matrix3 result, float mass, b3Vec3 origin);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PointToSegmentDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PointToSegmentDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PointToSegmentDistance_internal(ref b3Vec3 result, b3Vec3 a, b3Vec3 b, b3Vec3 q);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3LineDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3LineDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3LineDistance_internal(ref b3SegmentDistanceResult result, b3Vec3 p1, b3Vec3 d1, b3Vec3 p2, b3Vec3 d2);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SegmentDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SegmentDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SegmentDistance_internal(ref b3SegmentDistanceResult result, b3Vec3 p1, b3Vec3 q1, b3Vec3 p2, b3Vec3 q2);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultWorldDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultWorldDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultWorldDef_internal(ref b3WorldDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultBodyDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultBodyDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultBodyDef_internal(ref b3BodyDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultFilter_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultFilter_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultFilter_internal(ref b3Filter result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultSurfaceMaterial_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultSurfaceMaterial_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultSurfaceMaterial_internal(ref b3SurfaceMaterial result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultShapeDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultShapeDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultShapeDef_internal(ref b3ShapeDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultDistanceJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultDistanceJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultDistanceJointDef_internal(ref b3DistanceJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultMotorJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultMotorJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultMotorJointDef_internal(ref b3MotorJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultMoverJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultMoverJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultMoverJointDef_internal(ref b3MoverJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultPogoJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultPogoJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultPogoJointDef_internal(ref b3PogoJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultFilterJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultFilterJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultFilterJointDef_internal(ref b3FilterJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultParallelJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultParallelJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultParallelJointDef_internal(ref b3ParallelJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultMotionLockJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultMotionLockJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultMotionLockJointDef_internal(ref b3MotionLockJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultPrismaticJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultPrismaticJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultPrismaticJointDef_internal(ref b3PrismaticJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultRevoluteJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultRevoluteJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultRevoluteJointDef_internal(ref b3RevoluteJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultSphericalJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultSphericalJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultSphericalJointDef_internal(ref b3SphericalJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultTireJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultTireJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultTireJointDef_internal(ref b3TireJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultWeldJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultWeldJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultWeldJointDef_internal(ref b3WeldJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultWheelJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultWheelJointDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultWheelJointDef_internal(ref b3WheelJointDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultExplosionDef_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultExplosionDef_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultExplosionDef_internal(ref b3ExplosionDef result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultQueryFilter_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultQueryFilter_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultQueryFilter_internal(ref b3QueryFilter result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DefaultDebugDraw_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DefaultDebugDraw_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DefaultDebugDraw_internal(ref b3DebugDraw result);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Create_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Create_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_Create_internal(ref b3DynamicTree result, int proxyCapacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Query_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Query_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_Query_internal(ref b3TreeStats result, in b3DynamicTree tree, b3AABB aabb, ulong maskBits, bool requireAllBits, IntPtr callback, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_QueryClosest_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_QueryClosest_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_QueryClosest_internal(ref b3TreeStats result, in b3DynamicTree tree, b3Vec3 point, ulong maskBits, bool requireAllBits, IntPtr callback, void* context, ref float minDistanceSqr);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_RayCast_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_RayCast_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_RayCast_internal(ref b3TreeStats result, in b3DynamicTree tree, in b3RayCastInput input, ulong maskBits, bool requireAllBits, IntPtr callback, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_BoxCast_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_BoxCast_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_BoxCast_internal(ref b3TreeStats result, in b3DynamicTree tree, in b3BoxCastInput input, ulong maskBits, bool requireAllBits, IntPtr callback, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_GetRootBounds_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_GetRootBounds_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_GetRootBounds_internal(ref b3AABB result, in b3DynamicTree tree);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3DynamicTree_Load_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3DynamicTree_Load_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3DynamicTree_Load_internal(ref b3DynamicTree result, [M(U.LPUTF8Str)] string fileName, float scale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeCubeHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeCubeHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MakeCubeHull_internal(ref b3BoxHull result, float halfWidth);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MakeBoxHull_internal(ref b3BoxHull result, float hx, float hy, float hz);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeOffsetBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeOffsetBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MakeOffsetBoxHull_internal(ref b3BoxHull result, float hx, float hy, float hz, b3Vec3 offset);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeTransformedBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeTransformedBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MakeTransformedBoxHull_internal(ref b3BoxHull result, float hx, float hy, float hz, b3Transform transform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MakeScaledBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MakeScaledBoxHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MakeScaledBoxHull_internal(ref b3BoxHull result, b3Vec3 halfWidths, b3Transform transform, b3Vec3 postScale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundChild_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundChild_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetCompoundChild_internal(ref b3ChildShape result, in b3CompoundData compound, int childIndex);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetCompoundCapsule_internal(ref b3CompoundCapsule result, in b3CompoundData compound, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetCompoundHull_internal(ref b3CompoundHull result, in b3CompoundData compound, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetCompoundMesh_internal(ref b3CompoundMesh result, in b3CompoundData compound, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetCompoundSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetCompoundSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetCompoundSphere_internal(ref b3CompoundSphere result, in b3CompoundData compound, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeSphereMass_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeSphereMass_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeSphereMass_internal(ref b3MassData result, in b3Sphere shape, float density);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCapsuleMass_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCapsuleMass_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeCapsuleMass_internal(ref b3MassData result, in b3Capsule shape, float density);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeHullMass_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeHullMass_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeHullMass_internal(ref b3MassData result, in b3HullData shape, float density);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeSphereAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeSphereAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeSphereAABB_internal(ref b3AABB result, in b3Sphere shape, b3Transform transform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCapsuleAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCapsuleAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeCapsuleAABB_internal(ref b3AABB result, in b3Capsule shape, b3Transform transform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeHullAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeHullAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeHullAABB_internal(ref b3AABB result, in b3HullData shape, b3Transform transform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeMeshAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeMeshAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeMeshAABB_internal(ref b3AABB result, in b3MeshData shape, b3Transform transform, b3Vec3 scale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeHeightFieldAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeHeightFieldAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeHeightFieldAABB_internal(ref b3AABB result, in b3HeightFieldData shape, b3Transform transform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ComputeCompoundAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ComputeCompoundAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ComputeCompoundAABB_internal(ref b3AABB result, in b3CompoundData shape, b3Transform transform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastSphere_internal(ref b3CastOutput result, in b3Sphere shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastHollowSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastHollowSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastHollowSphere_internal(ref b3CastOutput result, in b3Sphere shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastCapsule_internal(ref b3CastOutput result, in b3Capsule shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastCompound_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastCompound_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastCompound_internal(ref b3CastOutput result, in b3CompoundData shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastHull_internal(ref b3CastOutput result, in b3HullData shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastMesh_internal(ref b3CastOutput result, in b3Mesh shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RayCastHeightField_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RayCastHeightField_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RayCastHeightField_internal(ref b3CastOutput result, in b3HeightFieldData shape, in b3RayCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCastSphere_internal(ref b3CastOutput result, in b3Sphere shape, in b3ShapeCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCastCapsule_internal(ref b3CastOutput result, in b3Capsule shape, in b3ShapeCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastCompound_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastCompound_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCastCompound_internal(ref b3CastOutput result, in b3CompoundData shape, in b3ShapeCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastHull_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastHull_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCastHull_internal(ref b3CastOutput result, in b3HullData shape, in b3ShapeCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCastMesh_internal(ref b3CastOutput result, in b3Mesh shape, in b3ShapeCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCastHeightField_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCastHeightField_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCastHeightField_internal(ref b3CastOutput result, in b3HeightFieldData shape, in b3ShapeCastInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeDistance_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeDistance_internal(ref b3DistanceOutput result, in b3DistanceInput input, b3SimplexCache* cache, b3Simplex* simplexes, int simplexCapacity);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ShapeCast_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ShapeCast_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ShapeCast_internal(ref b3CastOutput result, in b3ShapeCastPairInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3GetSweepTransform_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3GetSweepTransform_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3GetSweepTransform_internal(ref b3Transform result, in b3Sweep sweep, float time);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TimeOfImpact_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TimeOfImpact_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3TimeOfImpact_internal(ref b3TOIOutput result, in b3TOIInput input);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SolvePlanes_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SolvePlanes_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SolvePlanes_internal(ref b3PlaneSolverResult result, b3Vec3 targetDelta, b3CollisionPlane* planes, int count);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3ClipVector_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3ClipVector_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3ClipVector_internal(ref b3Vec3 result, b3Vec3 vector, in b3CollisionPlane planes, int count);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateWorld_internal(ref b3WorldId result, in b3WorldDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_BeginStep_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_BeginStep_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_BeginStep_internal(ref b3TaskBatch result, b3WorldId worldId, float timeStep, int subStepCount);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_ContinueStep_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_ContinueStep_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_ContinueStep_internal(ref b3TaskBatch result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetBounds_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetBounds_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetBounds_internal(ref b3AABB result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetBodyEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetBodyEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetBodyEvents_internal(ref b3BodyEvents result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetSensorEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetSensorEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetSensorEvents_internal(ref b3SensorEvents result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetContactEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetContactEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetContactEvents_internal(ref b3ContactEvents result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetJointEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetJointEvents_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetJointEvents_internal(ref b3JointEvents result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_OverlapAABB_internal(ref b3TreeStats result, b3WorldId worldId, b3AABB aabb, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_OverlapShape_internal(ref b3TreeStats result, b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastRay_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastRay_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_CastRay_internal(ref b3TreeStats result, b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastRayClosest_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastRayClosest_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_CastRayClosest_internal(ref b3RayResult result, b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_CastShape_internal(ref b3TreeStats result, b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapAABB_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapAABB_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_OverlapAABB_Static_internal(ref b3TreeStats result, b3WorldId worldId, b3AABB aabb, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_OverlapShape_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_OverlapShape_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_OverlapShape_Static_internal(ref b3TreeStats result, b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastRay_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastRay_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_CastRay_Static_internal(ref b3TreeStats result, b3WorldId worldId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_CastShape_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_CastShape_Static_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_CastShape_Static_internal(ref b3TreeStats result, b3WorldId worldId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, IntPtr fcn, void* context);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetGravity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetGravity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetGravity_internal(ref b3Vec3 result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetProfile_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetProfile_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetProfile_internal(ref b3Profile result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetCounters_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetCounters_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetCounters_internal(ref b3Counters result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3World_GetMaxCapacity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3World_GetMaxCapacity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3World_GetMaxCapacity_internal(ref b3Capacity result, b3WorldId worldId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetWorldId_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetWorldId_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_GetWorldId_internal(ref b3WorldId result, IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetInfo_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetInfo_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_GetInfo_internal(ref b3RecPlayerInfo result, IntPtr player);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetBodyId_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetBodyId_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_GetBodyId_internal(ref b3BodyId result, IntPtr player, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrameQuery_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrameQuery_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_GetFrameQuery_internal(ref b3RecQueryInfo result, IntPtr player, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3RecPlayer_GetFrameQueryHit_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3RecPlayer_GetFrameQueryHit_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3RecPlayer_GetFrameQueryHit_internal(ref b3RecQueryHit result, IntPtr player, int queryIndex, int hitIndex);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateBody_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateBody_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateBody_internal(ref b3BodyId result, b3WorldId worldId, in b3BodyDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetPosition_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetPosition_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetPosition_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetRotation_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetRotation_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetRotation_internal(ref b3Quat result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetTransform_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetTransform_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetTransform_internal(ref b3Transform result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalPoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalPoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetLocalPoint_internal(ref b3Vec3 result, b3BodyId bodyId, b3Vec3 worldPoint);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldPoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldPoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetWorldPoint_internal(ref b3Vec3 result, b3BodyId bodyId, b3Vec3 localPoint);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalVector_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalVector_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetLocalVector_internal(ref b3Vec3 result, b3BodyId bodyId, b3Vec3 worldVector);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldVector_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldVector_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetWorldVector_internal(ref b3Vec3 result, b3BodyId bodyId, b3Vec3 localVector);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLinearVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLinearVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetLinearVelocity_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetAngularVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetAngularVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetAngularVelocity_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalPointVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalPointVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetLocalPointVelocity_internal(ref b3Vec3 result, b3BodyId bodyId, b3Vec3 localPoint);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldPointVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldPointVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetWorldPointVelocity_internal(ref b3Vec3 result, b3BodyId bodyId, b3Vec3 worldPoint);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalRotationalInertia_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalRotationalInertia_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetLocalRotationalInertia_internal(ref b3Matrix3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldInverseRotationalInertia_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldInverseRotationalInertia_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetWorldInverseRotationalInertia_internal(ref b3Matrix3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetLocalCenter_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetLocalCenter_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetLocalCenter_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorldCenter_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorldCenter_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetWorldCenter_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMassData_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMassData_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetMassData_internal(ref b3MassData result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetWorld_internal(ref b3WorldId result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_ComputeAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_ComputeAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_ComputeAABB_internal(ref b3AABB result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMaxExtent_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMaxExtent_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetMaxExtent_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_GetMaxExtentOrigin_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_GetMaxExtentOrigin_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_GetMaxExtentOrigin_internal(ref b3Vec3 result, b3BodyId bodyId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_CastRay_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_CastRay_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_CastRay_internal(ref b3BodyCastResult result, b3BodyId bodyId, b3Vec3 origin, b3Vec3 translation, b3QueryFilter filter, float maxFraction, b3Transform bodyTransform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_CastShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_CastShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_CastShape_internal(ref b3BodyCastResult result, b3BodyId bodyId, b3Vec3 origin, in b3ShapeProxy proxy, b3Vec3 translation, b3QueryFilter filter, float maxFraction, bool canEncroach, b3Transform bodyTransform);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Body_TimeOfImpactMover_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Body_TimeOfImpactMover_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Body_TimeOfImpactMover_internal(ref b3BodyTOIResult result, b3BodyId bodyId, b3Vec3 origin, in b3Capsule mover, b3Vec3 moverTranslation, b3QueryFilter filter, b3Transform bodyTransform1, b3Transform bodyTransform2);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateSphereShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateSphereShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateSphereShape_internal(ref b3ShapeId result, b3BodyId bodyId, in b3ShapeDef def, in b3Sphere sphere);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateCapsuleShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateCapsuleShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateCapsuleShape_internal(ref b3ShapeId result, b3BodyId bodyId, in b3ShapeDef def, in b3Capsule capsule);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHullShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHullShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateHullShape_internal(ref b3ShapeId result, b3BodyId bodyId, in b3ShapeDef def, in b3HullData hull);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateTransformedHullShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateTransformedHullShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateTransformedHullShape_internal(ref b3ShapeId result, b3BodyId bodyId, in b3ShapeDef def, in b3HullData hull, b3Transform transform, b3Vec3 scale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMeshShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMeshShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateMeshShape_internal(ref b3ShapeId result, b3BodyId bodyId, in b3ShapeDef def, in b3MeshData mesh, b3Vec3 scale);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateHeightFieldShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateHeightFieldShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateHeightFieldShape_internal(ref b3ShapeId result, b3BodyId bodyId, in b3ShapeDef def, in b3HeightFieldData heightField);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateBakedCompoundShape_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateBakedCompoundShape_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateBakedCompoundShape_internal(ref b3ShapeId result, b3BodyId bodyId, b3ShapeDef* def, in b3CompoundData compound);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetBody_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetBody_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetBody_internal(ref b3BodyId result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetWorld_internal(ref b3WorldId result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetSurfaceMaterial_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetSurfaceMaterial_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetSurfaceMaterial_internal(ref b3SurfaceMaterial result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetMeshSurfaceMaterial_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetMeshSurfaceMaterial_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetMeshSurfaceMaterial_internal(ref b3SurfaceMaterial result, b3ShapeId shapeId, int index);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetFilter_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetFilter_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetFilter_internal(ref b3Filter result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_RayCast_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_RayCast_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_RayCast_internal(ref b3CastOutput result, b3ShapeId shapeId, b3Vec3 origin, b3Vec3 translation);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetSphere_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetSphere_internal(ref b3Sphere result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetCapsule_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetCapsule_internal(ref b3Capsule result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetMesh_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetMesh_internal(ref b3Mesh result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetAABB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetAABB_internal(ref b3AABB result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_ComputeMassData_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_ComputeMassData_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_ComputeMassData_internal(ref b3MassData result, b3ShapeId shapeId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Shape_GetClosestPoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Shape_GetClosestPoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Shape_GetClosestPoint_internal(ref b3Vec3 result, b3ShapeId shapeId, b3Vec3 target);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetBodyA_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetBodyA_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetBodyA_internal(ref b3BodyId result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetBodyB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetBodyB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetBodyB_internal(ref b3BodyId result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetWorld_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetWorld_internal(ref b3WorldId result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetLocalFrameA_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetLocalFrameA_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetLocalFrameA_internal(ref b3Transform result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetLocalFrameB_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetLocalFrameB_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetLocalFrameB_internal(ref b3Transform result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetConstraintForce_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetConstraintForce_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetConstraintForce_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Joint_GetConstraintTorque_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Joint_GetConstraintTorque_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Joint_GetConstraintTorque_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateParallelJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateParallelJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateParallelJoint_internal(ref b3JointId result, b3WorldId worldId, in b3ParallelJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMotionLockJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMotionLockJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateMotionLockJoint_internal(ref b3JointId result, b3WorldId worldId, in b3MotionLockJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateDistanceJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateDistanceJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateDistanceJoint_internal(ref b3JointId result, b3WorldId worldId, in b3DistanceJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMotorJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMotorJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateMotorJoint_internal(ref b3JointId result, b3WorldId worldId, in b3MotorJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetLinearVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetLinearVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_GetLinearVelocity_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MotorJoint_GetAngularVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MotorJoint_GetAngularVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MotorJoint_GetAngularVelocity_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateMoverJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateMoverJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateMoverJoint_internal(ref b3JointId result, b3WorldId worldId, in b3MoverJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3MoverJoint_GetLinearVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3MoverJoint_GetLinearVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3MoverJoint_GetLinearVelocity_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreatePogoJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreatePogoJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreatePogoJoint_internal(ref b3JointId result, b3WorldId worldId, in b3PogoJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3PogoJoint_GetNormal_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3PogoJoint_GetNormal_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3PogoJoint_GetNormal_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateFilterJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateFilterJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateFilterJoint_internal(ref b3JointId result, b3WorldId worldId, in b3FilterJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreatePrismaticJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreatePrismaticJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreatePrismaticJoint_internal(ref b3JointId result, b3WorldId worldId, in b3PrismaticJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateRevoluteJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateRevoluteJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateRevoluteJoint_internal(ref b3JointId result, b3WorldId worldId, in b3RevoluteJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateSphericalJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateSphericalJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateSphericalJoint_internal(ref b3JointId result, b3WorldId worldId, in b3SphericalJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetTargetRotation_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetTargetRotation_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_GetTargetRotation_internal(ref b3Quat result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetMotorVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetMotorVelocity_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_GetMotorVelocity_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3SphericalJoint_GetMotorTorque_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3SphericalJoint_GetMotorTorque_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3SphericalJoint_GetMotorTorque_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateTireJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateTireJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateTireJoint_internal(ref b3JointId result, b3WorldId worldId, in b3TireJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3TireJoint_GetNormal_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3TireJoint_GetNormal_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3TireJoint_GetNormal_internal(ref b3Vec3 result, b3JointId jointId);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWeldJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWeldJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateWeldJoint_internal(ref b3JointId result, b3WorldId worldId, in b3WeldJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3CreateWheelJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3CreateWheelJoint_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3CreateWheelJoint_internal(ref b3JointId result, b3WorldId worldId, in b3WheelJointDef def);

#if __IOS__
[DllImport("@rpath/box3d.framework/box3d", EntryPoint = "b3Contact_GetData_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("box3d", EntryPoint = "b3Contact_GetData_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void b3Contact_GetData_internal(ref b3ContactData result, b3ContactId contactId);

}
}
