using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000193 RID: 403
	[Guid("0002444C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CubeField
	{
		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06001C9A RID: 7322
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06001C9B RID: 7323
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06001C9C RID: 7324
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06001C9D RID: 7325
		[DispId(1918)]
		XlCubeFieldType CubeFieldType { [DispId(1918)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06001C9E RID: 7326
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06001C9F RID: 7327
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06001CA0 RID: 7328
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06001CA1 RID: 7329
		// (set) Token: 0x06001CA2 RID: 7330
		[DispId(134)]
		XlPivotFieldOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06001CA3 RID: 7331
		// (set) Token: 0x06001CA4 RID: 7332
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06001CA5 RID: 7333
		[DispId(1919)]
		TreeviewControl TreeviewControl { [DispId(1919)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06001CA6 RID: 7334
		// (set) Token: 0x06001CA7 RID: 7335
		[DispId(1508)]
		bool DragToColumn { [DispId(1508)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1508)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06001CA8 RID: 7336
		// (set) Token: 0x06001CA9 RID: 7337
		[DispId(1509)]
		bool DragToHide { [DispId(1509)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1509)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06001CAA RID: 7338
		// (set) Token: 0x06001CAB RID: 7339
		[DispId(1510)]
		bool DragToPage { [DispId(1510)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1510)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06001CAC RID: 7340
		// (set) Token: 0x06001CAD RID: 7341
		[DispId(1511)]
		bool DragToRow { [DispId(1511)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1511)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06001CAE RID: 7342
		// (set) Token: 0x06001CAF RID: 7343
		[DispId(1844)]
		bool DragToData { [DispId(1844)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1844)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06001CB0 RID: 7344
		// (set) Token: 0x06001CB1 RID: 7345
		[DispId(1920)]
		int HiddenLevels { [DispId(1920)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1920)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06001CB2 RID: 7346
		[DispId(2181)]
		bool HasMemberProperties { [DispId(2181)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06001CB3 RID: 7347
		// (set) Token: 0x06001CB4 RID: 7348
		[DispId(1848)]
		XlLayoutFormType LayoutForm { [DispId(1848)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06001CB5 RID: 7349
		[DispId(718)]
		PivotFields PivotFields { [DispId(718)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CB6 RID: 7350
		[DispId(2182)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMemberPropertyField([MarshalAs(UnmanagedType.BStr)] [In] string Property, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PropertyOrder);

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06001CB7 RID: 7351
		// (set) Token: 0x06001CB8 RID: 7352
		[DispId(2184)]
		bool EnableMultiplePageItems { [DispId(2184)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2184)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06001CB9 RID: 7353
		// (set) Token: 0x06001CBA RID: 7354
		[DispId(1846)]
		XlSubtototalLocationType LayoutSubtotalLocation { [DispId(1846)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06001CBB RID: 7355
		// (set) Token: 0x06001CBC RID: 7356
		[DispId(2185)]
		bool ShowInFieldList { [DispId(2185)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2185)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001CBD RID: 7357
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
