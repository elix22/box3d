// Sokol.NET: the same scene as sokol/checks/probe/probe.c, driven through the generated C# bindings; prints the lines
// of sokol/checks/expected_hashes.txt. Run with the built library beside the program (dotnet run, then copy it in).
using System;
using System.Diagnostics;
using Sokol;
using static Sokol.Box3D;

static unsafe class P
{
    static uint rng;
    static uint Next() { rng ^= rng << 13; rng ^= rng >> 17; rng ^= rng << 5; return rng; }
    static uint Mix(uint h, float* p, int n) { byte* b = (byte*)p; for (int i = 0; i < n * 4; ++i) h = (h ^ b[i]) * 16777619u; return h; }
    static b3Vec3 V(float x, float y, float z) => new b3Vec3 { x = x, y = y, z = z };

    static void StaticBox(b3WorldId w, b3Vec3 c, float hx, float hy, float hz, float rest)
    {
        var bd = b3DefaultBodyDef(); bd.position = c;
        var b = b3CreateBody(w, bd);
        var sd = b3DefaultShapeDef(); sd.baseMaterial.restitution = rest; sd.baseMaterial.friction = 0.6f;
        var box = b3MakeBoxHull(hx, hy, hz);
        b3CreateHullShape(b, sd, in box._base);
    }

    static uint Run(int mode, int steps, out int hits)
    {
        rng = 20261128u;
        var wd = b3DefaultWorldDef(); wd.gravity = V(0, -9.81f, 0); wd.workerCount = 1;
        var w = b3CreateWorld(wd);
        StaticBox(w, V(0, -1, 0), 12, 1, 8, 0.6f);
        StaticBox(w, V(-12, 4, 0), 0.5f, 5, 8, 0.7f); StaticBox(w, V(12, 4, 0), 0.5f, 5, 8, 0.7f);
        StaticBox(w, V(0, 4, -8), 12, 5, 0.5f, 0.7f); StaticBox(w, V(0, 4, 8), 12, 5, 0.5f, 0.7f);
        StaticBox(w, V(0, 9.5f, 0), 12, 0.5f, 8, 0.5f);
        for (int s = -1; s <= 1; s += 2)
        {
            var bd = b3DefaultBodyDef(); var b = b3CreateBody(w, bd);
            var sd = b3DefaultShapeDef(); sd.baseMaterial.restitution = 0.75f;
            b3CreateCapsuleShape(b, sd, new b3Capsule { center1 = V(s * 10.0f, 0, -1.5f), center2 = V(s * 10.0f, 2.4f, -1.5f), radius = 0.06f });
            b3CreateCapsuleShape(b, sd, new b3Capsule { center1 = V(s * 10.0f, 0, 1.5f), center2 = V(s * 10.0f, 2.4f, 1.5f), radius = 0.06f });
            b3CreateCapsuleShape(b, sd, new b3Capsule { center1 = V(s * 10.0f, 2.4f, -1.5f), center2 = V(s * 10.0f, 2.4f, 1.5f), radius = 0.06f });
        }
        b3MeshData* torus = null;
        if (mode == 2)
        {
            torus = b3CreateTorusMesh(24, 8, 0.45f, 0.04f);
            var bd = b3DefaultBodyDef(); bd.position = V(0, 3.05f, 0);
            var b = b3CreateBody(w, bd);
            var sd = b3DefaultShapeDef(); sd.baseMaterial.restitution = 0.5f;
            b3CreateMeshShape(b, sd, in *torus, V(1, 1, 1));
        }
        var gd = b3DefaultBodyDef(); var ground = b3CreateBody(w, gd);
        const int Players = 4, Balls = 2, N = Players + Balls;
        var body = new b3BodyId[N];
        for (int i = 0; i < N; ++i)
        {
            bool ball = i >= Players;
            var bd = b3DefaultBodyDef(); bd.type = b3BodyType.b3_dynamicBody; bd.enableSleep = false;
            float z = mode == 1 ? 0.0f : (i % 2 != 0 ? 1.5f : -1.5f);
            bd.position = V(-6.0f + 2.4f * i, ball ? 4.0f : 1.0f, z);
            bd.isBullet = ball; bd.allowFastRotation = ball; bd.linearDamping = ball ? 0.05f : 0.0f;
            body[i] = b3CreateBody(w, bd);
            var sd = b3DefaultShapeDef(); sd.enableHitEvents = true;
            if (ball)
            {
                sd.density = 9.0f; sd.baseMaterial.restitution = 0.78f; sd.baseMaterial.friction = 0.5f; sd.baseMaterial.rollingResistance = 0.02f;
                b3CreateSphereShape(body[i], sd, new b3Sphere { center = V(0, 0, 0), radius = 0.12f });
            }
            else
            {
                sd.density = 300.0f; sd.baseMaterial.restitution = 0.3f;
                b3CreateCapsuleShape(body[i], sd, new b3Capsule { center1 = V(0, -0.5f, 0), center2 = V(0, 0.5f, 0), radius = 0.35f });
            }
            if (mode == 1)
            {
                var jd = b3DefaultMotionLockJointDef(); jd._base.bodyIdA = ground; jd._base.bodyIdB = body[i];
                jd.lockLinearZ = true; jd.lockAngularXY = true; b3CreateMotionLockJoint(w, jd);
            }
        }
        uint h = 2166136261u; hits = 0;
        float* a = stackalloc float[13];
        for (int t = 0; t < steps; ++t)
        {
            for (int i = 0; i < Players; ++i)
            {
                if (t % 20 != i * 5) continue;
                uint r = Next();
                var v = b3Body_GetLinearVelocity(body[i]);
                v.x = ((int)(r & 7) - 3.5f) * 1.7f; if (mode != 1) v.z = ((int)((r >> 3) & 7) - 3.5f) * 1.1f;
                if ((r & 0x300) == 0) v.y = 5.5f;
                b3Body_SetLinearVelocity(body[i], v); b3Body_SetAngularVelocity(body[i], V(0, 0, 0));
            }
            for (int i = Players; i < N; ++i)
            {
                if ((t + i * 17) % 75 == 0)
                {
                    uint r = Next();
                    var kv = V(((int)(r & 15) - 7.5f) * 3.6f, 3.0f + ((r >> 4) & 7) * 1.3f, mode == 1 ? 0.0f : ((int)((r >> 7) & 15) - 7.5f) * 1.5f);
                    b3Body_SetLinearVelocity(body[i], kv);
                    b3Body_SetAngularVelocity(body[i], V(0, mode == 1 ? 0.0f : ((int)((r >> 11) & 15) - 7.5f) * 6.0f, ((int)((r >> 15) & 15) - 7.5f) * 6.0f));
                }
                var v = b3Body_GetLinearVelocity(body[i]); var o = b3Body_GetAngularVelocity(body[i]);
                float k = 0.0022f;
                var f = V(k * (o.y * v.z - o.z * v.y), k * (o.z * v.x - o.x * v.z), k * (o.x * v.y - o.y * v.x));
                if (mode == 1) f.z = 0;
                b3Body_ApplyForceToCenter(body[i], f, true);
            }
            b3World_Step(w, 1.0f / 60.0f, 4);
            hits += b3World_GetContactEvents(w).hitCount;
            for (int i = 0; i < N; ++i)
            {
                var p = b3Body_GetPosition(body[i]); var q = b3Body_GetRotation(body[i]);
                var v = b3Body_GetLinearVelocity(body[i]); var o = b3Body_GetAngularVelocity(body[i]);
                a[0] = p.x; a[1] = p.y; a[2] = p.z; a[3] = q.v.x; a[4] = q.v.y; a[5] = q.v.z; a[6] = q.s;
                a[7] = v.x; a[8] = v.y; a[9] = v.z; a[10] = o.x; a[11] = o.y; a[12] = o.z;
                h = Mix(h, a, 13);
            }
        }
        b3DestroyWorld(w);
        if (torus != null) b3DestroyMesh(torus);
        return h;
    }

    static void Main()
    {
        string[] keys = { "3d", "2d", "hoop" };
        for (int m = 0; m < 3; ++m)
        {
            var sw = Stopwatch.StartNew();
            uint h = Run(m, 5400, out int hits);
            Console.WriteLine($"{keys[m]} hash={h:x8}");
            Console.Error.WriteLine($"{keys[m]} hits={hits} {sw.Elapsed.TotalMilliseconds / 5400:F4} ms/step");
        }
    }
}
