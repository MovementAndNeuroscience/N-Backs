#include "pch-c.h"
#ifndef _MSC_VER
# include <alloca.h>
#else
# include <malloc.h>
#endif


#include "codegen/il2cpp-codegen-metadata.h"





// 0x00000001 T System.Runtime.CompilerServices.Unsafe::ReadUnaligned(System.Byte&)
// 0x00000002 System.Void System.Runtime.CompilerServices.Unsafe::WriteUnaligned(System.Byte&,T)
// 0x00000003 System.Void* System.Runtime.CompilerServices.Unsafe::AsPointer(T&)
// 0x00000004 T System.Runtime.CompilerServices.Unsafe::As(System.Object)
// 0x00000005 TTo& System.Runtime.CompilerServices.Unsafe::As(TFrom&)
// 0x00000006 T& System.Runtime.CompilerServices.Unsafe::Add(T&,System.Int32)
// 0x00000007 T& System.Runtime.CompilerServices.Unsafe::Add(T&,System.IntPtr)
// 0x00000008 T& System.Runtime.CompilerServices.Unsafe::AddByteOffset(T&,System.IntPtr)
// 0x00000009 System.Void System.Runtime.Versioning.NonVersionableAttribute::.ctor()
extern void NonVersionableAttribute__ctor_m0ADAC9DE3EE89069011DA00E4AF296F598A6B91E (void);
static Il2CppMethodPointer s_methodPointers[9] = 
{
	NULL,
	NULL,
	NULL,
	NULL,
	NULL,
	NULL,
	NULL,
	NULL,
	NonVersionableAttribute__ctor_m0ADAC9DE3EE89069011DA00E4AF296F598A6B91E,
};
static const int32_t s_InvokerIndices[9] = 
{
	0,
	0,
	0,
	0,
	0,
	0,
	0,
	0,
	1930,
};
static const Il2CppTokenRangePair s_rgctxIndices[8] = 
{
	{ 0x06000001, { 0, 1 } },
	{ 0x06000002, { 1, 1 } },
	{ 0x06000003, { 2, 1 } },
	{ 0x06000004, { 3, 1 } },
	{ 0x06000005, { 4, 2 } },
	{ 0x06000006, { 6, 2 } },
	{ 0x06000007, { 8, 2 } },
	{ 0x06000008, { 10, 1 } },
};
extern const uint32_t g_rgctx_T_tDE7AA7A8648D1FD55DD75C433A4D61C8F290C5FC;
extern const uint32_t g_rgctx_T_t2936250BA9E7F8F06D0D42C381F0153C3B250575;
extern const uint32_t g_rgctx_TU26_t268528F0711B2C3E2128BB802453812570C4BC9B;
extern const uint32_t g_rgctx_T_tCDCFC348129ACE6D96C1B23BF710BB543FFE1F88;
extern const uint32_t g_rgctx_TFromU26_t37908A1D17C54579A6A9DE9D364DA5B89123F1E7;
extern const uint32_t g_rgctx_TToU26_tAFAFB2727A0290A1270FB11861567A4609684062;
extern const uint32_t g_rgctx_TU26_t0E6B9F6A23C66C2331B9D6CCE1552300B5C79475;
extern const uint32_t g_rgctx_T_t0751EA185D309022CCF4CB3F8B442D74ECBF47AB;
extern const uint32_t g_rgctx_TU26_tFAB28423CDA19E068C942224421E7EFA216FAE3B;
extern const uint32_t g_rgctx_T_t4F225CF7BE98D9ABD2BF4216CC897B8665745ED5;
extern const uint32_t g_rgctx_TU26_t590B9BCB5E4A777A3D6C21550D3811F702D4CC1E;
static const Il2CppRGCTXDefinition s_rgctxValues[11] = 
{
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_T_tDE7AA7A8648D1FD55DD75C433A4D61C8F290C5FC },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_T_t2936250BA9E7F8F06D0D42C381F0153C3B250575 },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_TU26_t268528F0711B2C3E2128BB802453812570C4BC9B },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_T_tCDCFC348129ACE6D96C1B23BF710BB543FFE1F88 },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_TFromU26_t37908A1D17C54579A6A9DE9D364DA5B89123F1E7 },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_TToU26_tAFAFB2727A0290A1270FB11861567A4609684062 },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_TU26_t0E6B9F6A23C66C2331B9D6CCE1552300B5C79475 },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_T_t0751EA185D309022CCF4CB3F8B442D74ECBF47AB },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_TU26_tFAB28423CDA19E068C942224421E7EFA216FAE3B },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_T_t4F225CF7BE98D9ABD2BF4216CC897B8665745ED5 },
	{ (Il2CppRGCTXDataType)2, (const void *)&g_rgctx_TU26_t590B9BCB5E4A777A3D6C21550D3811F702D4CC1E },
};
IL2CPP_EXTERN_C const Il2CppCodeGenModule g_System_Runtime_CompilerServices_Unsafe_CodeGenModule;
const Il2CppCodeGenModule g_System_Runtime_CompilerServices_Unsafe_CodeGenModule = 
{
	"System.Runtime.CompilerServices.Unsafe.dll",
	9,
	s_methodPointers,
	0,
	NULL,
	s_InvokerIndices,
	0,
	NULL,
	8,
	s_rgctxIndices,
	11,
	s_rgctxValues,
	NULL,
	NULL, // module initializer,
	NULL,
	NULL,
	NULL,
};
