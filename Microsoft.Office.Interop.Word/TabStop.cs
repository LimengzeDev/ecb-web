using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E3 RID: 227
	[Guid("00020954-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TabStop
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060005E2 RID: 1506
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060005E3 RID: 1507
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060005E4 RID: 1508
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060005E5 RID: 1509
		// (set) Token: 0x060005E6 RID: 1510
		[DispId(100)]
		WdTabAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060005E7 RID: 1511
		// (set) Token: 0x060005E8 RID: 1512
		[DispId(101)]
		WdTabLeader Leader { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060005E9 RID: 1513
		// (set) Token: 0x060005EA RID: 1514
		[DispId(102)]
		float Position { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060005EB RID: 1515
		[DispId(103)]
		bool CustomTab { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060005EC RID: 1516
		[DispId(104)]
		TabStop Next { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060005ED RID: 1517
		[DispId(105)]
		TabStop Previous { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005EE RID: 1518
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
