using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000144 RID: 324
	[TypeLibType(4112)]
	[Guid("000208D0-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartObjects : IEnumerable
	{
		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06001615 RID: 5653
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06001616 RID: 5654
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06001617 RID: 5655
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001618 RID: 5656
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy3();

		// Token: 0x06001619 RID: 5657
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x0600161A RID: 5658
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x0600161B RID: 5659
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x0600161C RID: 5660
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x0600161D RID: 5661
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x0600161E RID: 5662
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x0600161F RID: 5663
		// (set) Token: 0x06001620 RID: 5664
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001621 RID: 5665
		// (set) Token: 0x06001622 RID: 5666
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001623 RID: 5667
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy12();

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001624 RID: 5668
		// (set) Token: 0x06001625 RID: 5669
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001626 RID: 5670
		// (set) Token: 0x06001627 RID: 5671
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001628 RID: 5672
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy15();

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06001629 RID: 5673
		// (set) Token: 0x0600162A RID: 5674
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x0600162B RID: 5675
		// (set) Token: 0x0600162C RID: 5676
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x0600162D RID: 5677
		// (set) Token: 0x0600162E RID: 5678
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600162F RID: 5679
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001630 RID: 5680
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001631 RID: 5681
		// (set) Token: 0x06001632 RID: 5682
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001633 RID: 5683
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy22();

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001634 RID: 5684
		// (set) Token: 0x06001635 RID: 5685
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001636 RID: 5686
		// (set) Token: 0x06001637 RID: 5687
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001638 RID: 5688
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy25();

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001639 RID: 5689
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600163A RID: 5690
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy27();

		// Token: 0x0600163B RID: 5691
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy28();

		// Token: 0x0600163C RID: 5692
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy29();

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x0600163D RID: 5693
		// (set) Token: 0x0600163E RID: 5694
		[DispId(619)]
		bool RoundedCorners { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x0600163F RID: 5695
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001640 RID: 5696
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06001641 RID: 5697
		// (set) Token: 0x06001642 RID: 5698
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001643 RID: 5699
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ChartObject Add([In] double Left, [In] double Top, [In] double Width, [In] double Height);

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06001644 RID: 5700
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001645 RID: 5701
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GroupObject Group();

		// Token: 0x06001646 RID: 5702
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001647 RID: 5703
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
