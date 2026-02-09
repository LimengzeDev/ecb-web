using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000270 RID: 624
	[Guid("00024440-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ControlFormat
	{
		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x060035E2 RID: 13794
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x060035E3 RID: 13795
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x060035E4 RID: 13796
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060035E5 RID: 13797
		[DispId(851)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddItem([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060035E6 RID: 13798
		[DispId(853)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RemoveAllItems();

		// Token: 0x060035E7 RID: 13799
		[DispId(852)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x060035E8 RID: 13800
		// (set) Token: 0x060035E9 RID: 13801
		[DispId(848)]
		int DropDownLines { [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x060035EA RID: 13802
		// (set) Token: 0x060035EB RID: 13803
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x060035EC RID: 13804
		// (set) Token: 0x060035ED RID: 13805
		[DispId(845)]
		int LargeChange { [DispId(845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x060035EE RID: 13806
		// (set) Token: 0x060035EF RID: 13807
		[DispId(1058)]
		string LinkedCell { [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x060035F0 RID: 13808
		[DispId(861)]
		object List { [DispId(861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x060035F1 RID: 13809
		// (set) Token: 0x060035F2 RID: 13810
		[DispId(849)]
		int ListCount { [DispId(849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x060035F3 RID: 13811
		// (set) Token: 0x060035F4 RID: 13812
		[DispId(847)]
		string ListFillRange { [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x060035F5 RID: 13813
		// (set) Token: 0x060035F6 RID: 13814
		[DispId(850)]
		int ListIndex { [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x060035F7 RID: 13815
		// (set) Token: 0x060035F8 RID: 13816
		[DispId(616)]
		bool LockedText { [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x060035F9 RID: 13817
		// (set) Token: 0x060035FA RID: 13818
		[DispId(842)]
		int Max { [DispId(842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x060035FB RID: 13819
		// (set) Token: 0x060035FC RID: 13820
		[DispId(843)]
		int Min { [DispId(843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x060035FD RID: 13821
		// (set) Token: 0x060035FE RID: 13822
		[DispId(32)]
		int MultiSelect { [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x060035FF RID: 13823
		// (set) Token: 0x06003600 RID: 13824
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x06003601 RID: 13825
		// (set) Token: 0x06003602 RID: 13826
		[DispId(844)]
		int SmallChange { [DispId(844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x06003603 RID: 13827
		// (set) Token: 0x06003604 RID: 13828
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD4 RID: 6868
		// (get) Token: 0x06003605 RID: 13829
		// (set) Token: 0x06003606 RID: 13830
		[DispId(6)]
		int Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
