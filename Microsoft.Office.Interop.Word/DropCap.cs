using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E1 RID: 225
	[TypeLibType(4288)]
	[Guid("00020956-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DropCap
	{
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060005CB RID: 1483
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060005CC RID: 1484
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060005CD RID: 1485
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060005CE RID: 1486
		// (set) Token: 0x060005CF RID: 1487
		[DispId(10)]
		WdDropPosition Position { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060005D0 RID: 1488
		// (set) Token: 0x060005D1 RID: 1489
		[DispId(11)]
		string FontName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060005D2 RID: 1490
		// (set) Token: 0x060005D3 RID: 1491
		[DispId(12)]
		int LinesToDrop { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060005D4 RID: 1492
		// (set) Token: 0x060005D5 RID: 1493
		[DispId(13)]
		float DistanceFromText { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005D6 RID: 1494
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x060005D7 RID: 1495
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Enable();
	}
}
