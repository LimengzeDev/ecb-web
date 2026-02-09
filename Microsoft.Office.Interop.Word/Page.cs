using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025A RID: 602
	[TypeLibType(4288)]
	[Guid("352840A9-AF7D-4CA4-87FC-21C68FDAB3E4")]
	[ComImport]
	public interface Page
	{
		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06001B3E RID: 6974
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06001B3F RID: 6975
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06001B40 RID: 6976
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06001B41 RID: 6977
		[DispId(2)]
		int Left { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06001B42 RID: 6978
		[DispId(3)]
		int Top { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06001B43 RID: 6979
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06001B44 RID: 6980
		[DispId(5)]
		int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06001B45 RID: 6981
		[DispId(6)]
		Rectangles Rectangles { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06001B46 RID: 6982
		[DispId(7)]
		Breaks Breaks { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
