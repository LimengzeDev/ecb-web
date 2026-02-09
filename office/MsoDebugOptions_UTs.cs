using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000100 RID: 256
	[TypeLibType(4176)]
	[Guid("000C038A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MsoDebugOptions_UTs : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600092F RID: 2351
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000930 RID: 2352
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F0 RID: 1264
		[DispId(0)]
		MsoDebugOptions_UT this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000932 RID: 2354
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000933 RID: 2355
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000934 RID: 2356
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MsoDebugOptions_UTs GetUnitTestsInCollection([MarshalAs(UnmanagedType.BStr)] [In] string bstrCollectionName);

		// Token: 0x06000935 RID: 2357
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MsoDebugOptions_UT GetUnitTest([MarshalAs(UnmanagedType.BStr)] [In] string bstrCollectionName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrUnitTestName);

		// Token: 0x06000936 RID: 2358
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MsoDebugOptions_UTs GetMatchingUnitTestsInCollection([MarshalAs(UnmanagedType.BStr)] [In] string bstrCollectionName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrUnitTestNameFilter);
	}
}
