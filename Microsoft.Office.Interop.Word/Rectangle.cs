using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000256 RID: 598
	[Guid("ADD4EDF3-2F33-4734-9CE6-D476097C5ADA")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Rectangle
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06001B23 RID: 6947
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06001B24 RID: 6948
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06001B25 RID: 6949
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06001B26 RID: 6950
		[DispId(2)]
		WdRectangleType RectangleType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06001B27 RID: 6951
		[DispId(3)]
		int Left { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06001B28 RID: 6952
		[DispId(4)]
		int Top { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06001B29 RID: 6953
		[DispId(5)]
		int Width { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06001B2A RID: 6954
		[DispId(6)]
		int Height { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06001B2B RID: 6955
		[DispId(7)]
		Range Range { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06001B2C RID: 6956
		[DispId(8)]
		Lines Lines { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
