using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001DF RID: 479
	[TypeLibType(4288)]
	[Guid("000C03C6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SmartArt : _IMsoDispObj
	{
		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060010D7 RID: 4311
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060010D8 RID: 4312
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x060010D9 RID: 4313
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060010DA RID: 4314
		[DispId(2)]
		SmartArtNodes AllNodes { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x060010DB RID: 4315
		[DispId(3)]
		SmartArtNodes Nodes { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060010DC RID: 4316
		// (set) Token: 0x060010DD RID: 4317
		[DispId(4)]
		SmartArtLayout Layout { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060010DE RID: 4318
		// (set) Token: 0x060010DF RID: 4319
		[DispId(5)]
		SmartArtQuickStyle QuickStyle { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060010E0 RID: 4320
		// (set) Token: 0x060010E1 RID: 4321
		[DispId(6)]
		SmartArtColor Color { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060010E2 RID: 4322
		// (set) Token: 0x060010E3 RID: 4323
		[DispId(7)]
		MsoTriState Reverse { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060010E4 RID: 4324
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();
	}
}
