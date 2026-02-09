using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000DE RID: 222
	[Guid("000208D7-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Sheets : IEnumerable
	{
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600055C RID: 1372
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600055D RID: 1373
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600055E RID: 1374
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600055F RID: 1375
		[DispId(181)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x06000560 RID: 1376
		[DispId(551)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000561 RID: 1377
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000562 RID: 1378
		[DispId(117)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000563 RID: 1379
		[DispId(469)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FillAcrossSheets([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] XlFillWith Type = XlFillWith.xlFillWithAll);

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000564 RID: 1380
		[DispId(170)]
		object Item { [DispId(170)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000565 RID: 1381
		[DispId(637)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06000566 RID: 1382
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000567 RID: 1383
		[LCIDConversion(7)]
		[DispId(905)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06000568 RID: 1384
		[LCIDConversion(1)]
		[DispId(281)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06000569 RID: 1385
		[LCIDConversion(1)]
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600056A RID: 1386
		[DispId(1418)]
		HPageBreaks HPageBreaks { [DispId(1418)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600056B RID: 1387
		[DispId(1419)]
		VPageBreaks VPageBreaks { [DispId(1419)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600056C RID: 1388
		// (set) Token: 0x0600056D RID: 1389
		[DispId(558)]
		object Visible { [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000246 RID: 582
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x0600056F RID: 1391
		[LCIDConversion(8)]
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);
	}
}
