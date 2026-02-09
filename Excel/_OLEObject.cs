using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200021A RID: 538
	[InterfaceType(2)]
	[Guid("000208A2-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface _OLEObject
	{
		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06002C89 RID: 11401
		[DispId(-2147417964)]
		Application Application { [DispId(-2147417964)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06002C8A RID: 11402
		[DispId(-2147417963)]
		XlCreator Creator { [DispId(-2147417963)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06002C8B RID: 11403
		[DispId(-2147417962)]
		object Parent { [DispId(-2147417962)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06002C8C RID: 11404
		[DispId(-2147417497)]
		Range BottomRightCell { [DispId(-2147417497)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002C8D RID: 11405
		[DispId(-2147417510)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06002C8E RID: 11406
		[DispId(-2147417561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06002C8F RID: 11407
		[DispId(-2147417899)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06002C90 RID: 11408
		[DispId(-2147417547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06002C91 RID: 11409
		[DispId(-2147417995)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002C92 RID: 11410
		[DispId(-2147417073)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06002C93 RID: 11411
		// (set) Token: 0x06002C94 RID: 11412
		[DispId(-2147417512)]
		bool Enabled { [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06002C95 RID: 11413
		// (set) Token: 0x06002C96 RID: 11414
		[DispId(-2147417989)]
		double Height { [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06002C97 RID: 11415
		[DispId(-2147417626)]
		int Index { [DispId(-2147417626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06002C98 RID: 11416
		// (set) Token: 0x06002C99 RID: 11417
		[DispId(-2147417985)]
		double Left { [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x06002C9A RID: 11418
		// (set) Token: 0x06002C9B RID: 11419
		[DispId(-2147417843)]
		bool Locked { [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06002C9C RID: 11420
		// (set) Token: 0x06002C9D RID: 11421
		[DispId(-2147418002)]
		string Name { [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06002C9E RID: 11422
		// (set) Token: 0x06002C9F RID: 11423
		[DispId(-2147417516)]
		string OnAction { [TypeLibFunc(64)] [DispId(-2147417516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(-2147417516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06002CA0 RID: 11424
		// (set) Token: 0x06002CA1 RID: 11425
		[DispId(-2147417495)]
		object Placement { [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06002CA2 RID: 11426
		// (set) Token: 0x06002CA3 RID: 11427
		[DispId(-2147417494)]
		bool PrintObject { [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002CA4 RID: 11428
		[DispId(-2147417877)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06002CA5 RID: 11429
		[DispId(-2147417507)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06002CA6 RID: 11430
		// (set) Token: 0x06002CA7 RID: 11431
		[DispId(-2147417986)]
		double Top { [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06002CA8 RID: 11432
		[DispId(-2147417492)]
		Range TopLeftCell { [DispId(-2147417492)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06002CA9 RID: 11433
		// (set) Token: 0x06002CAA RID: 11434
		[DispId(-2147417554)]
		bool Visible { [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06002CAB RID: 11435
		// (set) Token: 0x06002CAC RID: 11436
		[DispId(-2147417990)]
		double Width { [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06002CAD RID: 11437
		[DispId(-2147417490)]
		int ZOrder { [DispId(-2147417490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06002CAE RID: 11438
		[DispId(-2147416584)]
		ShapeRange ShapeRange { [DispId(-2147416584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06002CAF RID: 11439
		[DispId(-2147417984)]
		Border Border { [DispId(-2147417984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06002CB0 RID: 11440
		[DispId(-2147417983)]
		Interior Interior { [DispId(-2147417983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06002CB1 RID: 11441
		// (set) Token: 0x06002CB2 RID: 11442
		[DispId(-2147418009)]
		bool Shadow { [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002CB3 RID: 11443
		[DispId(-2147417808)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06002CB4 RID: 11444
		// (set) Token: 0x06002CB5 RID: 11445
		[DispId(-2147416926)]
		bool AutoLoad { [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06002CB6 RID: 11446
		// (set) Token: 0x06002CB7 RID: 11447
		[DispId(-2147417064)]
		bool AutoUpdate { [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06002CB8 RID: 11448
		[DispId(-2147417063)]
		object Object { [DispId(-2147417063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06002CB9 RID: 11449
		[DispId(-2147417058)]
		object OLEType { [DispId(-2147417058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06002CBA RID: 11450
		// (set) Token: 0x06002CBB RID: 11451
		[DispId(-2147417391)]
		string SourceName { [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002CBC RID: 11452
		[DispId(-2147417432)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Update();

		// Token: 0x06002CBD RID: 11453
		[DispId(-2147417506)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Verb([In] XlOLEVerb Verb = XlOLEVerb.xlVerbPrimary);

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06002CBE RID: 11454
		// (set) Token: 0x06002CBF RID: 11455
		[DispId(-2147417054)]
		string LinkedCell { [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06002CC0 RID: 11456
		// (set) Token: 0x06002CC1 RID: 11457
		[DispId(-2147417265)]
		string ListFillRange { [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06002CC2 RID: 11458
		[DispId(-2147416589)]
		string progID { [DispId(-2147416589)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06002CC3 RID: 11459
		// (set) Token: 0x06002CC4 RID: 11460
		[DispId(-2147416259)]
		string AltHTML { [DispId(-2147416259)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147416259)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
