using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000137 RID: 311
	[Guid("00020981-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Revision
	{
		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000D24 RID: 3364
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06000D25 RID: 3365
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06000D26 RID: 3366
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06000D27 RID: 3367
		[DispId(1)]
		string Author { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06000D28 RID: 3368
		[DispId(2)]
		DateTime Date { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06000D29 RID: 3369
		[DispId(3)]
		Range Range { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06000D2A RID: 3370
		[DispId(4)]
		WdRevisionType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000D2B RID: 3371
		[DispId(5)]
		int Index { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D2C RID: 3372
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Accept();

		// Token: 0x06000D2D RID: 3373
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reject();

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000D2E RID: 3374
		[DispId(8)]
		Style Style { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000D2F RID: 3375
		[DispId(9)]
		string FormatDescription { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
