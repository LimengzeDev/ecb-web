using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000252 RID: 594
	[InterfaceType(2)]
	[Guid("000208B3-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface DataLabels
	{
		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x0600337F RID: 13183
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700195E RID: 6494
		// (get) Token: 0x06003380 RID: 13184
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700195F RID: 6495
		// (get) Token: 0x06003381 RID: 13185
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001960 RID: 6496
		// (get) Token: 0x06003382 RID: 13186
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003383 RID: 13187
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x06003384 RID: 13188
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003385 RID: 13189
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x06003386 RID: 13190
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x06003387 RID: 13191
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003388 RID: 13192
		[TypeLibFunc(1089)]
		[DispId(65545)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy9();

		// Token: 0x06003389 RID: 13193
		[DispId(65546)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy10();

		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x0600338A RID: 13194
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x0600338B RID: 13195
		// (set) Token: 0x0600338C RID: 13196
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600338D RID: 13197
		[TypeLibFunc(1089)]
		[DispId(65549)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy13();

		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x0600338E RID: 13198
		// (set) Token: 0x0600338F RID: 13199
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x06003390 RID: 13200
		// (set) Token: 0x06003391 RID: 13201
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003392 RID: 13202
		[DispId(65552)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy16();

		// Token: 0x06003393 RID: 13203
		[DispId(65553)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy17();

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x06003394 RID: 13204
		// (set) Token: 0x06003395 RID: 13205
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x06003396 RID: 13206
		// (set) Token: 0x06003397 RID: 13207
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x06003398 RID: 13208
		// (set) Token: 0x06003399 RID: 13209
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x0600339A RID: 13210
		// (set) Token: 0x0600339B RID: 13211
		[DispId(135)]
		bool AutoText { [DispId(135)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x0600339C RID: 13212
		// (set) Token: 0x0600339D RID: 13213
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x0600339E RID: 13214
		// (set) Token: 0x0600339F RID: 13215
		[DispId(194)]
		bool NumberFormatLinked { [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700196E RID: 6510
		// (get) Token: 0x060033A0 RID: 13216
		// (set) Token: 0x060033A1 RID: 13217
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700196F RID: 6511
		// (get) Token: 0x060033A2 RID: 13218
		// (set) Token: 0x060033A3 RID: 13219
		[DispId(171)]
		bool ShowLegendKey { [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001970 RID: 6512
		// (get) Token: 0x060033A4 RID: 13220
		// (set) Token: 0x060033A5 RID: 13221
		[DispId(108)]
		object Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001971 RID: 6513
		// (get) Token: 0x060033A6 RID: 13222
		// (set) Token: 0x060033A7 RID: 13223
		[DispId(133)]
		XlDataLabelPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001972 RID: 6514
		// (get) Token: 0x060033A8 RID: 13224
		// (set) Token: 0x060033A9 RID: 13225
		[DispId(2022)]
		bool ShowSeriesName { [DispId(2022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001973 RID: 6515
		// (get) Token: 0x060033AA RID: 13226
		// (set) Token: 0x060033AB RID: 13227
		[DispId(2023)]
		bool ShowCategoryName { [DispId(2023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001974 RID: 6516
		// (get) Token: 0x060033AC RID: 13228
		// (set) Token: 0x060033AD RID: 13229
		[DispId(2024)]
		bool ShowValue { [DispId(2024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001975 RID: 6517
		// (get) Token: 0x060033AE RID: 13230
		// (set) Token: 0x060033AF RID: 13231
		[DispId(2025)]
		bool ShowPercentage { [DispId(2025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001976 RID: 6518
		// (get) Token: 0x060033B0 RID: 13232
		// (set) Token: 0x060033B1 RID: 13233
		[DispId(2026)]
		bool ShowBubbleSize { [DispId(2026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001977 RID: 6519
		// (get) Token: 0x060033B2 RID: 13234
		// (set) Token: 0x060033B3 RID: 13235
		[DispId(2027)]
		object Separator { [DispId(2027)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2027)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001978 RID: 6520
		// (get) Token: 0x060033B4 RID: 13236
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060033B5 RID: 13237
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060033B6 RID: 13238
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
