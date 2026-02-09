using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002AA RID: 682
	[Guid("59191DA1-EA47-11CE-A51F-00AA0061507F")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Excel.RefreshEvents\0\0")]
	[TypeLibType(2)]
	[ComImport]
	public class QueryTableClass : _QueryTable, QueryTable, RefreshEvents_Event
	{
		// Token: 0x06003873 RID: 14451
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern QueryTableClass();

		// Token: 0x17001C85 RID: 7301
		// (get) Token: 0x06003874 RID: 14452
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C86 RID: 7302
		// (get) Token: 0x06003875 RID: 14453
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C87 RID: 7303
		// (get) Token: 0x06003876 RID: 14454
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C88 RID: 7304
		// (get) Token: 0x06003877 RID: 14455
		// (set) Token: 0x06003878 RID: 14456
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C89 RID: 7305
		// (get) Token: 0x06003879 RID: 14457
		// (set) Token: 0x0600387A RID: 14458
		[DispId(1584)]
		public virtual extern bool FieldNames { [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C8A RID: 7306
		// (get) Token: 0x0600387B RID: 14459
		// (set) Token: 0x0600387C RID: 14460
		[DispId(1585)]
		public virtual extern bool RowNumbers { [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C8B RID: 7307
		// (get) Token: 0x0600387D RID: 14461
		// (set) Token: 0x0600387E RID: 14462
		[DispId(1586)]
		public virtual extern bool FillAdjacentFormulas { [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C8C RID: 7308
		// (get) Token: 0x0600387F RID: 14463
		// (set) Token: 0x06003880 RID: 14464
		[DispId(695)]
		public virtual extern bool HasAutoFormat { [DispId(695)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C8D RID: 7309
		// (get) Token: 0x06003881 RID: 14465
		// (set) Token: 0x06003882 RID: 14466
		[DispId(1479)]
		public virtual extern bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C8E RID: 7310
		// (get) Token: 0x06003883 RID: 14467
		[DispId(1587)]
		public virtual extern bool Refreshing { [DispId(1587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C8F RID: 7311
		// (get) Token: 0x06003884 RID: 14468
		[DispId(1588)]
		public virtual extern bool FetchedRowOverflow { [DispId(1588)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C90 RID: 7312
		// (get) Token: 0x06003885 RID: 14469
		// (set) Token: 0x06003886 RID: 14470
		[DispId(1427)]
		public virtual extern bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003887 RID: 14471
		[DispId(1589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void CancelRefresh();

		// Token: 0x17001C91 RID: 7313
		// (get) Token: 0x06003888 RID: 14472
		// (set) Token: 0x06003889 RID: 14473
		[DispId(1590)]
		public virtual extern XlCellInsertionMode RefreshStyle { [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C92 RID: 7314
		// (get) Token: 0x0600388A RID: 14474
		// (set) Token: 0x0600388B RID: 14475
		[DispId(1477)]
		public virtual extern bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C93 RID: 7315
		// (get) Token: 0x0600388C RID: 14476
		// (set) Token: 0x0600388D RID: 14477
		[DispId(1481)]
		public virtual extern bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C94 RID: 7316
		// (get) Token: 0x0600388E RID: 14478
		[DispId(681)]
		public virtual extern Range Destination { [DispId(681)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C95 RID: 7317
		// (get) Token: 0x0600388F RID: 14479
		// (set) Token: 0x06003890 RID: 14480
		[DispId(1432)]
		public virtual extern object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C96 RID: 7318
		// (get) Token: 0x06003891 RID: 14481
		// (set) Token: 0x06003892 RID: 14482
		[DispId(1480)]
		public virtual extern object Sql { [TypeLibFunc(64)] [DispId(1480)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1480)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C97 RID: 7319
		// (get) Token: 0x06003893 RID: 14483
		// (set) Token: 0x06003894 RID: 14484
		[DispId(1591)]
		public virtual extern string PostText { [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C98 RID: 7320
		// (get) Token: 0x06003895 RID: 14485
		[DispId(1592)]
		public virtual extern Range ResultRange { [DispId(1592)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003896 RID: 14486
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x06003897 RID: 14487
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern bool Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery);

		// Token: 0x17001C99 RID: 7321
		// (get) Token: 0x06003898 RID: 14488
		[DispId(1593)]
		public virtual extern Parameters Parameters { [DispId(1593)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C9A RID: 7322
		// (get) Token: 0x06003899 RID: 14489
		// (set) Token: 0x0600389A RID: 14490
		[DispId(1165)]
		public virtual extern object Recordset { [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17001C9B RID: 7323
		// (get) Token: 0x0600389B RID: 14491
		// (set) Token: 0x0600389C RID: 14492
		[DispId(692)]
		public virtual extern bool SaveData { [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C9C RID: 7324
		// (get) Token: 0x0600389D RID: 14493
		// (set) Token: 0x0600389E RID: 14494
		[DispId(1594)]
		public virtual extern bool TablesOnlyFromHTML { [DispId(1594)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1594)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C9D RID: 7325
		// (get) Token: 0x0600389F RID: 14495
		// (set) Token: 0x060038A0 RID: 14496
		[DispId(1595)]
		public virtual extern bool EnableEditing { [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C9E RID: 7326
		// (get) Token: 0x060038A1 RID: 14497
		// (set) Token: 0x060038A2 RID: 14498
		[DispId(1855)]
		public virtual extern int TextFilePlatform { [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C9F RID: 7327
		// (get) Token: 0x060038A3 RID: 14499
		// (set) Token: 0x060038A4 RID: 14500
		[DispId(1856)]
		public virtual extern int TextFileStartRow { [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA0 RID: 7328
		// (get) Token: 0x060038A5 RID: 14501
		// (set) Token: 0x060038A6 RID: 14502
		[DispId(1857)]
		public virtual extern XlTextParsingType TextFileParseType { [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA1 RID: 7329
		// (get) Token: 0x060038A7 RID: 14503
		// (set) Token: 0x060038A8 RID: 14504
		[DispId(1858)]
		public virtual extern XlTextQualifier TextFileTextQualifier { [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA2 RID: 7330
		// (get) Token: 0x060038A9 RID: 14505
		// (set) Token: 0x060038AA RID: 14506
		[DispId(1859)]
		public virtual extern bool TextFileConsecutiveDelimiter { [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA3 RID: 7331
		// (get) Token: 0x060038AB RID: 14507
		// (set) Token: 0x060038AC RID: 14508
		[DispId(1860)]
		public virtual extern bool TextFileTabDelimiter { [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA4 RID: 7332
		// (get) Token: 0x060038AD RID: 14509
		// (set) Token: 0x060038AE RID: 14510
		[DispId(1861)]
		public virtual extern bool TextFileSemicolonDelimiter { [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA5 RID: 7333
		// (get) Token: 0x060038AF RID: 14511
		// (set) Token: 0x060038B0 RID: 14512
		[DispId(1862)]
		public virtual extern bool TextFileCommaDelimiter { [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA6 RID: 7334
		// (get) Token: 0x060038B1 RID: 14513
		// (set) Token: 0x060038B2 RID: 14514
		[DispId(1863)]
		public virtual extern bool TextFileSpaceDelimiter { [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CA7 RID: 7335
		// (get) Token: 0x060038B3 RID: 14515
		// (set) Token: 0x060038B4 RID: 14516
		[DispId(1864)]
		public virtual extern string TextFileOtherDelimiter { [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CA8 RID: 7336
		// (get) Token: 0x060038B5 RID: 14517
		// (set) Token: 0x060038B6 RID: 14518
		[DispId(1865)]
		public virtual extern object TextFileColumnDataTypes { [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001CA9 RID: 7337
		// (get) Token: 0x060038B7 RID: 14519
		// (set) Token: 0x060038B8 RID: 14520
		[DispId(1866)]
		public virtual extern object TextFileFixedColumnWidths { [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001CAA RID: 7338
		// (get) Token: 0x060038B9 RID: 14521
		// (set) Token: 0x060038BA RID: 14522
		[DispId(1867)]
		public virtual extern bool PreserveColumnInfo { [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CAB RID: 7339
		// (get) Token: 0x060038BB RID: 14523
		// (set) Token: 0x060038BC RID: 14524
		[DispId(1500)]
		public virtual extern bool PreserveFormatting { [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CAC RID: 7340
		// (get) Token: 0x060038BD RID: 14525
		// (set) Token: 0x060038BE RID: 14526
		[DispId(1868)]
		public virtual extern bool AdjustColumnWidth { [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CAD RID: 7341
		// (get) Token: 0x060038BF RID: 14527
		// (set) Token: 0x060038C0 RID: 14528
		[DispId(1829)]
		public virtual extern object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001CAE RID: 7342
		// (get) Token: 0x060038C1 RID: 14529
		// (set) Token: 0x060038C2 RID: 14530
		[DispId(1830)]
		public virtual extern XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CAF RID: 7343
		// (get) Token: 0x060038C3 RID: 14531
		// (set) Token: 0x060038C4 RID: 14532
		[DispId(1869)]
		public virtual extern bool TextFilePromptOnRefresh { [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x060038C5 RID: 14533
		[DispId(1831)]
		public virtual extern XlQueryType QueryType { [DispId(1831)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x060038C6 RID: 14534
		// (set) Token: 0x060038C7 RID: 14535
		[DispId(1832)]
		public virtual extern bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x060038C8 RID: 14536
		// (set) Token: 0x060038C9 RID: 14537
		[DispId(1870)]
		public virtual extern string TextFileDecimalSeparator { [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CB3 RID: 7347
		// (get) Token: 0x060038CA RID: 14538
		// (set) Token: 0x060038CB RID: 14539
		[DispId(1871)]
		public virtual extern string TextFileThousandsSeparator { [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CB4 RID: 7348
		// (get) Token: 0x060038CC RID: 14540
		// (set) Token: 0x060038CD RID: 14541
		[DispId(1833)]
		public virtual extern int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060038CE RID: 14542
		[DispId(1834)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void ResetTimer();

		// Token: 0x17001CB5 RID: 7349
		// (get) Token: 0x060038CF RID: 14543
		// (set) Token: 0x060038D0 RID: 14544
		[DispId(1872)]
		public virtual extern XlWebSelectionType WebSelectionType { [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CB6 RID: 7350
		// (get) Token: 0x060038D1 RID: 14545
		// (set) Token: 0x060038D2 RID: 14546
		[DispId(1873)]
		public virtual extern XlWebFormatting WebFormatting { [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CB7 RID: 7351
		// (get) Token: 0x060038D3 RID: 14547
		// (set) Token: 0x060038D4 RID: 14548
		[DispId(1874)]
		public virtual extern string WebTables { [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CB8 RID: 7352
		// (get) Token: 0x060038D5 RID: 14549
		// (set) Token: 0x060038D6 RID: 14550
		[DispId(1875)]
		public virtual extern bool WebPreFormattedTextToColumns { [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CB9 RID: 7353
		// (get) Token: 0x060038D7 RID: 14551
		// (set) Token: 0x060038D8 RID: 14552
		[DispId(1876)]
		public virtual extern bool WebSingleBlockTextImport { [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBA RID: 7354
		// (get) Token: 0x060038D9 RID: 14553
		// (set) Token: 0x060038DA RID: 14554
		[DispId(1877)]
		public virtual extern bool WebDisableDateRecognition { [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBB RID: 7355
		// (get) Token: 0x060038DB RID: 14555
		// (set) Token: 0x060038DC RID: 14556
		[DispId(1878)]
		public virtual extern bool WebConsecutiveDelimitersAsOne { [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBC RID: 7356
		// (get) Token: 0x060038DD RID: 14557
		// (set) Token: 0x060038DE RID: 14558
		[DispId(2162)]
		public virtual extern bool WebDisableRedirections { [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBD RID: 7357
		// (get) Token: 0x060038DF RID: 14559
		// (set) Token: 0x060038E0 RID: 14560
		[DispId(2163)]
		public virtual extern object EditWebPage { [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001CBE RID: 7358
		// (get) Token: 0x060038E1 RID: 14561
		// (set) Token: 0x060038E2 RID: 14562
		[DispId(2079)]
		public virtual extern string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CBF RID: 7359
		// (get) Token: 0x060038E3 RID: 14563
		// (set) Token: 0x060038E4 RID: 14564
		[DispId(2080)]
		public virtual extern string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CC0 RID: 7360
		// (get) Token: 0x060038E5 RID: 14565
		// (set) Token: 0x060038E6 RID: 14566
		[DispId(2081)]
		public virtual extern XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC1 RID: 7361
		// (get) Token: 0x060038E7 RID: 14567
		// (set) Token: 0x060038E8 RID: 14568
		[DispId(2164)]
		public virtual extern bool TextFileTrailingMinusNumbers { [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060038E9 RID: 14569
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17001CC2 RID: 7362
		// (get) Token: 0x060038EA RID: 14570
		[DispId(2257)]
		public virtual extern ListObject ListObject { [DispId(2257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CC3 RID: 7363
		// (get) Token: 0x060038EB RID: 14571
		// (set) Token: 0x060038EC RID: 14572
		[DispId(2245)]
		public virtual extern XlTextVisualLayoutType TextFileVisualLayout { [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060038ED RID: 14573
		// (remove) Token: 0x060038EE RID: 14574
		public virtual extern event RefreshEvents_BeforeRefreshEventHandler BeforeRefresh;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060038EF RID: 14575
		// (remove) Token: 0x060038F0 RID: 14576
		public virtual extern event RefreshEvents_AfterRefreshEventHandler AfterRefresh;
	}
}
