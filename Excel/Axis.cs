using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000247 RID: 583
	[Guid("00020848-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Axis
	{
		// Token: 0x1700187D RID: 6269
		// (get) Token: 0x060031E9 RID: 12777
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700187E RID: 6270
		// (get) Token: 0x060031EA RID: 12778
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x060031EB RID: 12779
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x060031EC RID: 12780
		// (set) Token: 0x060031ED RID: 12781
		[DispId(45)]
		bool AxisBetweenCategories { [DispId(45)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x060031EE RID: 12782
		[DispId(47)]
		XlAxisGroup AxisGroup { [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x060031EF RID: 12783
		[DispId(82)]
		AxisTitle AxisTitle { [DispId(82)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x060031F0 RID: 12784
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001884 RID: 6276
		// (get) Token: 0x060031F1 RID: 12785
		// (set) Token: 0x060031F2 RID: 12786
		[DispId(156)]
		object CategoryNames { [DispId(156)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(156)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001885 RID: 6277
		// (get) Token: 0x060031F3 RID: 12787
		// (set) Token: 0x060031F4 RID: 12788
		[DispId(42)]
		XlAxisCrosses Crosses { [DispId(42)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001886 RID: 6278
		// (get) Token: 0x060031F5 RID: 12789
		// (set) Token: 0x060031F6 RID: 12790
		[DispId(43)]
		double CrossesAt { [DispId(43)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060031F7 RID: 12791
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001887 RID: 6279
		// (get) Token: 0x060031F8 RID: 12792
		// (set) Token: 0x060031F9 RID: 12793
		[DispId(24)]
		bool HasMajorGridlines { [DispId(24)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001888 RID: 6280
		// (get) Token: 0x060031FA RID: 12794
		// (set) Token: 0x060031FB RID: 12795
		[DispId(25)]
		bool HasMinorGridlines { [DispId(25)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001889 RID: 6281
		// (get) Token: 0x060031FC RID: 12796
		// (set) Token: 0x060031FD RID: 12797
		[DispId(54)]
		bool HasTitle { [DispId(54)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(54)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188A RID: 6282
		// (get) Token: 0x060031FE RID: 12798
		[DispId(89)]
		Gridlines MajorGridlines { [DispId(89)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x060031FF RID: 12799
		// (set) Token: 0x06003200 RID: 12800
		[DispId(26)]
		XlTickMark MajorTickMark { [DispId(26)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x06003201 RID: 12801
		// (set) Token: 0x06003202 RID: 12802
		[DispId(37)]
		double MajorUnit { [DispId(37)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188D RID: 6285
		// (get) Token: 0x06003203 RID: 12803
		// (set) Token: 0x06003204 RID: 12804
		[DispId(38)]
		bool MajorUnitIsAuto { [DispId(38)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x06003205 RID: 12805
		// (set) Token: 0x06003206 RID: 12806
		[DispId(35)]
		double MaximumScale { [DispId(35)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x06003207 RID: 12807
		// (set) Token: 0x06003208 RID: 12808
		[DispId(36)]
		bool MaximumScaleIsAuto { [DispId(36)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x06003209 RID: 12809
		// (set) Token: 0x0600320A RID: 12810
		[DispId(33)]
		double MinimumScale { [DispId(33)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x0600320B RID: 12811
		// (set) Token: 0x0600320C RID: 12812
		[DispId(34)]
		bool MinimumScaleIsAuto { [DispId(34)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x0600320D RID: 12813
		[DispId(90)]
		Gridlines MinorGridlines { [DispId(90)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x0600320E RID: 12814
		// (set) Token: 0x0600320F RID: 12815
		[DispId(27)]
		XlTickMark MinorTickMark { [DispId(27)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x06003210 RID: 12816
		// (set) Token: 0x06003211 RID: 12817
		[DispId(39)]
		double MinorUnit { [DispId(39)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(39)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x06003212 RID: 12818
		// (set) Token: 0x06003213 RID: 12819
		[DispId(40)]
		bool MinorUnitIsAuto { [DispId(40)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x06003214 RID: 12820
		// (set) Token: 0x06003215 RID: 12821
		[DispId(44)]
		bool ReversePlotOrder { [DispId(44)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x06003216 RID: 12822
		// (set) Token: 0x06003217 RID: 12823
		[DispId(41)]
		XlScaleType ScaleType { [DispId(41)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003218 RID: 12824
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x06003219 RID: 12825
		// (set) Token: 0x0600321A RID: 12826
		[DispId(28)]
		XlTickLabelPosition TickLabelPosition { [DispId(28)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x0600321B RID: 12827
		[DispId(91)]
		TickLabels TickLabels { [DispId(91)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x0600321C RID: 12828
		// (set) Token: 0x0600321D RID: 12829
		[DispId(29)]
		int TickLabelSpacing { [DispId(29)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x0600321E RID: 12830
		// (set) Token: 0x0600321F RID: 12831
		[DispId(31)]
		int TickMarkSpacing { [DispId(31)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x06003220 RID: 12832
		// (set) Token: 0x06003221 RID: 12833
		[DispId(108)]
		XlAxisType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x06003222 RID: 12834
		// (set) Token: 0x06003223 RID: 12835
		[DispId(1647)]
		XlTimeUnit BaseUnit { [DispId(1647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x06003224 RID: 12836
		// (set) Token: 0x06003225 RID: 12837
		[DispId(1648)]
		bool BaseUnitIsAuto { [DispId(1648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x06003226 RID: 12838
		// (set) Token: 0x06003227 RID: 12839
		[DispId(1649)]
		XlTimeUnit MajorUnitScale { [DispId(1649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x06003228 RID: 12840
		// (set) Token: 0x06003229 RID: 12841
		[DispId(1650)]
		XlTimeUnit MinorUnitScale { [DispId(1650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x0600322A RID: 12842
		// (set) Token: 0x0600322B RID: 12843
		[DispId(1651)]
		XlCategoryType CategoryType { [DispId(1651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x0600322C RID: 12844
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x0600322D RID: 12845
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x0600322E RID: 12846
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x0600322F RID: 12847
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018A6 RID: 6310
		// (get) Token: 0x06003230 RID: 12848
		// (set) Token: 0x06003231 RID: 12849
		[DispId(1886)]
		XlDisplayUnit DisplayUnit { [DispId(1886)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1886)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x06003232 RID: 12850
		// (set) Token: 0x06003233 RID: 12851
		[DispId(1887)]
		double DisplayUnitCustom { [DispId(1887)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1887)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x06003234 RID: 12852
		// (set) Token: 0x06003235 RID: 12853
		[DispId(1888)]
		bool HasDisplayUnitLabel { [DispId(1888)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1888)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06003236 RID: 12854
		[DispId(1889)]
		DisplayUnitLabel DisplayUnitLabel { [DispId(1889)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
