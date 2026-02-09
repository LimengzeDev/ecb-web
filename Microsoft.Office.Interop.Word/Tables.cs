using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EA RID: 234
	[Guid("0002094D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Tables : IEnumerable
	{
		// Token: 0x0600073E RID: 1854
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600073F RID: 1855
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000740 RID: 1856
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000741 RID: 1857
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000742 RID: 1858
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003CA RID: 970
		[DispId(0)]
		Table this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000744 RID: 1860
		[TypeLibFunc(64)]
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] int NumRows, [In] int NumColumns);

		// Token: 0x06000745 RID: 1861
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] int NumRows, [In] int NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior);

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000746 RID: 1862
		[DispId(100)]
		int NestingLevel { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
