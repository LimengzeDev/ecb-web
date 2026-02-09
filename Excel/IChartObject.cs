using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000143 RID: 323
	[TypeLibType(4112)]
	[Guid("000208CF-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartObject
	{
		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x060015E5 RID: 5605
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x060015E6 RID: 5606
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x060015E7 RID: 5607
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x060015E8 RID: 5608
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060015E9 RID: 5609
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x060015EA RID: 5610
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060015EB RID: 5611
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x060015EC RID: 5612
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x060015ED RID: 5613
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060015EE RID: 5614
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x060015EF RID: 5615
		// (set) Token: 0x060015F0 RID: 5616
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x060015F1 RID: 5617
		// (set) Token: 0x060015F2 RID: 5618
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x060015F3 RID: 5619
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x060015F4 RID: 5620
		// (set) Token: 0x060015F5 RID: 5621
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060015F6 RID: 5622
		// (set) Token: 0x060015F7 RID: 5623
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060015F8 RID: 5624
		// (set) Token: 0x060015F9 RID: 5625
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060015FA RID: 5626
		// (set) Token: 0x060015FB RID: 5627
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060015FC RID: 5628
		// (set) Token: 0x060015FD RID: 5629
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060015FE RID: 5630
		// (set) Token: 0x060015FF RID: 5631
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001600 RID: 5632
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001601 RID: 5633
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06001602 RID: 5634
		// (set) Token: 0x06001603 RID: 5635
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06001604 RID: 5636
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06001605 RID: 5637
		// (set) Token: 0x06001606 RID: 5638
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06001607 RID: 5639
		// (set) Token: 0x06001608 RID: 5640
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06001609 RID: 5641
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x0600160A RID: 5642
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600160B RID: 5643
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600160C RID: 5644
		[DispId(7)]
		Chart Chart { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600160D RID: 5645
		// (set) Token: 0x0600160E RID: 5646
		[DispId(1529)]
		bool ProtectChartObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x0600160F RID: 5647
		// (set) Token: 0x06001610 RID: 5648
		[DispId(619)]
		bool RoundedCorners { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06001611 RID: 5649
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06001612 RID: 5650
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06001613 RID: 5651
		// (set) Token: 0x06001614 RID: 5652
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
