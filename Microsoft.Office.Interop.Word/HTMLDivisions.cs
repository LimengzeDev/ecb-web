using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200021F RID: 543
	[TypeLibType(4288)]
	[Guid("000209E8-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HTMLDivisions : IEnumerable
	{
		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x060019BD RID: 6589
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x060019BE RID: 6590
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x060019BF RID: 6591
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060019C0 RID: 6592
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x060019C1 RID: 6593
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x060019C2 RID: 6594
		[DispId(2)]
		int NestingLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019C3 RID: 6595
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLDivision Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x17000CFA RID: 3322
		[DispId(0)]
		HTMLDivision this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
