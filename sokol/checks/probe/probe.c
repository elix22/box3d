// Sokol.NET determinism probe: a 90 s ball-game scene (4 player capsules, 2 spinning balls with a curve force, posts, walls),
// one thread, 60 Hz, 4 sub-steps; every body hashed after every step. sokol/checks/expected_hashes.txt holds the answer: every
// platform and build must print the same three hashes (a different one = a compiler flag or a code change broke determinism).
#include "box3d/box3d.h"
#include <stdio.h>
#include <stdint.h>
#include <string.h>
#include <time.h>

static uint32_t rng;
static uint32_t Next( void ) { rng ^= rng << 13; rng ^= rng >> 17; rng ^= rng << 5; return rng; }
static uint32_t Mix( uint32_t h, const void* p, int n ) { const uint8_t* b = p; for ( int i = 0; i < n; ++i ) { h = ( h ^ b[i] ) * 16777619u; } return h; }

static void StaticBox( b3WorldId w, b3Vec3 c, float hx, float hy, float hz, float rest )
{
	b3BodyDef bd = b3DefaultBodyDef(); bd.position = c;
	b3BodyId b = b3CreateBody( w, &bd );
	b3ShapeDef sd = b3DefaultShapeDef(); sd.baseMaterial.restitution = rest; sd.baseMaterial.friction = 0.6f;
	b3BoxHull box = b3MakeBoxHull( hx, hy, hz );
	b3CreateHullShape( b, &sd, &box.base );
}

// mode 0 = 3D, 1 = plane locked (2D), 2 = 3D + snapshot-less "recreate" check is not possible; 2 = 3D with a torus-mesh hoop
static uint32_t Run( int mode, int steps, double* maxOffPlane, int* hits )
{
	rng = 20261128u;
	b3WorldDef wd = b3DefaultWorldDef(); wd.gravity = (b3Vec3){ 0, -9.81f, 0 }; wd.workerCount = 1;
	b3WorldId w = b3CreateWorld( &wd );
	StaticBox( w, (b3Vec3){ 0, -1, 0 }, 12, 1, 8, 0.6f );
	StaticBox( w, (b3Vec3){ -12, 4, 0 }, 0.5f, 5, 8, 0.7f ); StaticBox( w, (b3Vec3){ 12, 4, 0 }, 0.5f, 5, 8, 0.7f );
	StaticBox( w, (b3Vec3){ 0, 4, -8 }, 12, 5, 0.5f, 0.7f ); StaticBox( w, (b3Vec3){ 0, 4, 8 }, 12, 5, 0.5f, 0.7f );
	StaticBox( w, (b3Vec3){ 0, 9.5f, 0 }, 12, 0.5f, 8, 0.5f );
	// posts and bars (capsules)
	for ( int s = -1; s <= 1; s += 2 )
	{
		b3BodyDef bd = b3DefaultBodyDef(); b3BodyId b = b3CreateBody( w, &bd );
		b3ShapeDef sd = b3DefaultShapeDef(); sd.baseMaterial.restitution = 0.75f;
		b3Capsule p1 = { { s * 10.0f, 0, -1.5f }, { s * 10.0f, 2.4f, -1.5f }, 0.06f }, p2 = { { s * 10.0f, 0, 1.5f }, { s * 10.0f, 2.4f, 1.5f }, 0.06f },
				  bar = { { s * 10.0f, 2.4f, -1.5f }, { s * 10.0f, 2.4f, 1.5f }, 0.06f };
		b3CreateCapsuleShape( b, &sd, &p1 ); b3CreateCapsuleShape( b, &sd, &p2 ); b3CreateCapsuleShape( b, &sd, &bar );
	}
	b3MeshData* torus = NULL;
	if ( mode == 2 )
	{
		torus = b3CreateTorusMesh( 24, 8, 0.45f, 0.04f );
		b3BodyDef bd = b3DefaultBodyDef(); bd.position = (b3Vec3){ 0, 3.05f, 0 };
		b3BodyId b = b3CreateBody( w, &bd );
		b3ShapeDef sd = b3DefaultShapeDef(); sd.baseMaterial.restitution = 0.5f;
		b3CreateMeshShape( b, &sd, torus, (b3Vec3){ 1, 1, 1 } );
	}
	b3BodyDef gd = b3DefaultBodyDef(); b3BodyId ground = b3CreateBody( w, &gd );

	enum { Players = 4, Balls = 2, N = Players + Balls };
	b3BodyId body[N];
	for ( int i = 0; i < N; ++i )
	{
		bool ball = i >= Players;
		b3BodyDef bd = b3DefaultBodyDef(); bd.type = b3_dynamicBody; bd.enableSleep = false;
		float z = mode == 1 ? 0.0f : ( i % 2 ? 1.5f : -1.5f );
		bd.position = (b3Vec3){ -6.0f + 2.4f * i, ball ? 4.0f : 1.0f, z };
		bd.isBullet = ball; bd.allowFastRotation = ball; bd.linearDamping = ball ? 0.05f : 0.0f;
		body[i] = b3CreateBody( w, &bd );
		b3ShapeDef sd = b3DefaultShapeDef(); sd.enableHitEvents = true;
		if ( ball ) { sd.density = 9.0f; sd.baseMaterial.restitution = 0.78f; sd.baseMaterial.friction = 0.5f; sd.baseMaterial.rollingResistance = 0.02f;
			b3Sphere s = { { 0, 0, 0 }, 0.12f }; b3CreateSphereShape( body[i], &sd, &s ); }
		else { sd.density = 300.0f; sd.baseMaterial.restitution = 0.3f; b3Capsule c = { { 0, -0.5f, 0 }, { 0, 0.5f, 0 }, 0.35f }; b3CreateCapsuleShape( body[i], &sd, &c ); }
		if ( mode == 1 )
		{
			b3MotionLockJointDef jd = b3DefaultMotionLockJointDef(); jd.base.bodyIdA = ground; jd.base.bodyIdB = body[i];
			jd.lockLinearZ = true; jd.lockAngularXY = true; b3CreateMotionLockJoint( w, &jd );
		}
	}
	uint32_t h = 2166136261u; *maxOffPlane = 0; *hits = 0;
	for ( int t = 0; t < steps; ++t )
	{
		for ( int i = 0; i < Players; ++i )
		{
			if ( t % 20 != i * 5 ) continue;
			uint32_t r = Next();
			b3Vec3 v = b3Body_GetLinearVelocity( body[i] );
			v.x = ( (int)( r & 7 ) - 3.5f ) * 1.7f; if ( mode != 1 ) v.z = ( (int)( ( r >> 3 ) & 7 ) - 3.5f ) * 1.1f;
			if ( ( r & 0x300 ) == 0 ) v.y = 5.5f;
			b3Body_SetLinearVelocity( body[i], v ); b3Body_SetAngularVelocity( body[i], (b3Vec3){ 0, 0, 0 } );
		}
		for ( int i = Players; i < N; ++i )
		{
			if ( ( t + i * 17 ) % 75 == 0 )	// a kick or a shot with spin
			{
				uint32_t r = Next();
				b3Vec3 v = { ( (int)( r & 15 ) - 7.5f ) * 3.6f, 3.0f + ( ( r >> 4 ) & 7 ) * 1.3f, mode == 1 ? 0.0f : ( (int)( ( r >> 7 ) & 15 ) - 7.5f ) * 1.5f };
				b3Body_SetLinearVelocity( body[i], v );
				b3Body_SetAngularVelocity( body[i], (b3Vec3){ 0, mode == 1 ? 0.0f : ( (int)( ( r >> 11 ) & 15 ) - 7.5f ) * 6.0f, ( (int)( ( r >> 15 ) & 15 ) - 7.5f ) * 6.0f } );
			}
			// curve: force = k (spin x velocity), + - x only
			b3Vec3 v = b3Body_GetLinearVelocity( body[i] ), o = b3Body_GetAngularVelocity( body[i] );
			float k = 0.0022f;
			b3Vec3 f = { k * ( o.y * v.z - o.z * v.y ), k * ( o.z * v.x - o.x * v.z ), k * ( o.x * v.y - o.y * v.x ) };
			if ( mode == 1 ) f.z = 0;
			b3Body_ApplyForceToCenter( body[i], f, true );
		}
		b3World_Step( w, 1.0f / 60.0f, 4 );
		*hits += b3World_GetContactEvents( w ).hitCount;
		for ( int i = 0; i < N; ++i )
		{
			b3Pos p = b3Body_GetPosition( body[i] ); b3Quat q = b3Body_GetRotation( body[i] );
			b3Vec3 v = b3Body_GetLinearVelocity( body[i] ), o = b3Body_GetAngularVelocity( body[i] );
			float a[13] = { p.x, p.y, p.z, q.v.x, q.v.y, q.v.z, q.s, v.x, v.y, v.z, o.x, o.y, o.z };
			h = Mix( h, a, sizeof a );
			if ( mode == 1 ) { double d = p.z < 0 ? -p.z : p.z; if ( d > *maxOffPlane ) *maxOffPlane = d; }
		}
		
	}
	b3DestroyWorld( w );
	if ( torus ) b3DestroyMesh( torus );
	return h;
}

int main( void )
{
	fprintf( stderr, "ptr=%d bytes\n", (int)sizeof( void* ) );
	const char* names[3] = { "3D", "2D plane lock", "3D + torus hoop mesh" };
	const char* keys[3] = { "3d", "2d", "hoop" };
	for ( int m = 0; m < 3; ++m )
	{
		double off; int hits; clock_t c = clock();
		uint32_t h = Run( m, 5400, &off, &hits );
		double ms = 1000.0 * ( clock() - c ) / CLOCKS_PER_SEC;
		printf( "%s hash=%08x\n", keys[m], h );
		fprintf( stderr, "%-22s hits=%d  %.4f ms/step  offPlane=%.6f m\n", names[m], hits, ms / 5400.0, off );
	}
	return 0;
}
