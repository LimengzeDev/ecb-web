using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001EF RID: 495
	[Guid("00020876-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface PivotItem
	{
		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06002453 RID: 9299
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06002454 RID: 9300
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06002455 RID: 9301
		[DispId(150)]
		PivotField Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06002456 RID: 9302
		[DispId(730)]
		object ChildItems { [DispId(730)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06002457 RID: 9303
		[DispId(720)]
		Range DataRange { [DispId(720)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06002458 RID: 9304
		// (set) Token: 0x06002459 RID: 9305
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x0600245A RID: 9306
		[DispId(719)]
		Range LabelRange { [DispId(719)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x0600245B RID: 9307
		// (set) Token: 0x0600245C RID: 9308
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x0600245D RID: 9309
		[DispId(741)]
		PivotItem ParentItem { [DispId(741)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600245E RID: 9310
		[DispId(739)]
		bool ParentShowDetail { [DispId(739)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x0600245F RID: 9311
		// (set) Token: 0x06002460 RID: 9312
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06002461 RID: 9313
		// (set) Token: 0x06002462 RID: 9314
		[DispId(585)]
		bool ShowDetail { [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06002463 RID: 9315
		[DispId(721)]
		object SourceName { [DispId(721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06002464 RID: 9316
		// (set) Token: 0x06002465 RID: 9317
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06002466 RID: 9318
		// (set) Token: 0x06002467 RID: 9319
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002468 RID: 9320
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06002469 RID: 9321
		[DispId(1512)]
		bool IsCalculated { [DispId(1512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x0600246A RID: 9322
		[DispId(1478)]
		int RecordCount { [DispId(1478)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x0600246B RID: 9323
		// (set) Token: 0x0600246C RID: 9324
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x0600246D RID: 9325
		// (set) Token: 0x0600246E RID: 9326
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x0600246F RID: 9327
		// (set) Token: 0x06002470 RID: 9328
		[DispId(1850)]
		bool DrilledDown { [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06002471 RID: 9329
		// (set) Token: 0x06002472 RID: 9330
		[DispId(2084)]
		string StandardFormula { [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06002473 RID: 9331
		[DispId(2148)]
		string SourceNameStandard { [DispId(2148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
