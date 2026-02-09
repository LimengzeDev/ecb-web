using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Excel
{
	// Token: 0x020000F3 RID: 243
	[TypeLibType(4160)]
	[Guid("000208DA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Workbook
	{
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000737 RID: 1847
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000738 RID: 1848
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000739 RID: 1849
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x0600073A RID: 1850
		// (set) Token: 0x0600073B RID: 1851
		[DispId(1441)]
		bool AcceptLabelsInFormulas { [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600073C RID: 1852
		[DispId(304)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600073D RID: 1853
		[DispId(183)]
		Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x0600073E RID: 1854
		[DispId(307)]
		object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600073F RID: 1855
		// (set) Token: 0x06000740 RID: 1856
		[DispId(574)]
		string Author { [DispId(574)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(574)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000741 RID: 1857
		// (set) Token: 0x06000742 RID: 1858
		[DispId(1442)]
		int AutoUpdateFrequency { [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000743 RID: 1859
		// (set) Token: 0x06000744 RID: 1860
		[DispId(1443)]
		bool AutoUpdateSaveChanges { [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000745 RID: 1861
		// (set) Token: 0x06000746 RID: 1862
		[DispId(1444)]
		int ChangeHistoryDuration { [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000747 RID: 1863
		[DispId(1176)]
		object BuiltinDocumentProperties { [DispId(1176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000748 RID: 1864
		[DispId(989)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeFileAccess([In] XlFileAccess Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Notify);

		// Token: 0x06000749 RID: 1865
		[LCIDConversion(3)]
		[DispId(802)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] XlLinkType Type = XlLinkType.xlLinkTypeExcelLinks);

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600074A RID: 1866
		[DispId(121)]
		Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600074B RID: 1867
		[DispId(277)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600074C RID: 1868
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600074D RID: 1869
		// (set) Token: 0x0600074E RID: 1870
		[DispId(-2147418112)]
		string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600074F RID: 1871
		// (set) Token: 0x06000750 RID: 1872
		[DispId(286)]
		object Colors { [DispId(286)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(1)] [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000751 RID: 1873
		[DispId(1439)]
		CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000752 RID: 1874
		// (set) Token: 0x06000753 RID: 1875
		[DispId(575)]
		string Comments { [DispId(575)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(575)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000754 RID: 1876
		// (set) Token: 0x06000755 RID: 1877
		[DispId(1175)]
		XlSaveConflictResolution ConflictResolution { [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000756 RID: 1878
		[DispId(1190)]
		object Container { [DispId(1190)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000757 RID: 1879
		[DispId(287)]
		bool CreateBackup { [LCIDConversion(0)] [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000758 RID: 1880
		[DispId(1177)]
		object CustomDocumentProperties { [DispId(1177)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000759 RID: 1881
		// (set) Token: 0x0600075A RID: 1882
		[DispId(403)]
		bool Date1904 { [DispId(403)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(403)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600075B RID: 1883
		[LCIDConversion(1)]
		[DispId(397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteNumberFormat([MarshalAs(UnmanagedType.BStr)] [In] string NumberFormat);

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600075C RID: 1884
		[DispId(764)]
		Sheets DialogSheets { [DispId(764)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600075D RID: 1885
		// (set) Token: 0x0600075E RID: 1886
		[DispId(404)]
		XlDisplayDrawingObjects DisplayDrawingObjects { [DispId(404)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600075F RID: 1887
		[DispId(1168)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ExclusiveAccess();

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000760 RID: 1888
		[DispId(288)]
		XlFileFormat FileFormat { [LCIDConversion(0)] [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000761 RID: 1889
		[DispId(973)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ForwardMailer();

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000762 RID: 1890
		[DispId(289)]
		string FullName { [DispId(289)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000763 RID: 1891
		// (set) Token: 0x06000764 RID: 1892
		[DispId(976)]
		bool HasMailer { [TypeLibFunc(64)] [DispId(976)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(976)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000765 RID: 1893
		[DispId(290)]
		bool HasPassword { [LCIDConversion(0)] [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000766 RID: 1894
		// (set) Token: 0x06000767 RID: 1895
		[DispId(950)]
		bool HasRoutingSlip { [LCIDConversion(0)] [DispId(950)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(950)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000768 RID: 1896
		// (set) Token: 0x06000769 RID: 1897
		[DispId(1445)]
		bool IsAddin { [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600076A RID: 1898
		// (set) Token: 0x0600076B RID: 1899
		[DispId(577)]
		string Keywords { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(577)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(577)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600076C RID: 1900
		[DispId(807)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LinkInfo([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkInfo LinkInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EditionRef);

		// Token: 0x0600076D RID: 1901
		[DispId(808)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LinkSources([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600076E RID: 1902
		[DispId(979)]
		Mailer Mailer { [DispId(979)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600076F RID: 1903
		[DispId(1446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MergeWorkbook([MarshalAs(UnmanagedType.Struct)] [In] object Filename);

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000770 RID: 1904
		[DispId(582)]
		Sheets Modules { [DispId(582)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000771 RID: 1905
		[DispId(1169)]
		bool MultiUserEditing { [DispId(1169)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000772 RID: 1906
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000773 RID: 1907
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000774 RID: 1908
		[LCIDConversion(0)]
		[DispId(280)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000775 RID: 1909
		// (set) Token: 0x06000776 RID: 1910
		[DispId(1178)]
		string OnSave { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1178)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1178)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000777 RID: 1911
		// (set) Token: 0x06000778 RID: 1912
		[DispId(1031)]
		string OnSheetActivate { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000779 RID: 1913
		// (set) Token: 0x0600077A RID: 1914
		[DispId(1081)]
		string OnSheetDeactivate { [DispId(1081)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600077B RID: 1915
		[LCIDConversion(3)]
		[DispId(803)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenLinks([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600077C RID: 1916
		[DispId(291)]
		string Path { [DispId(291)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600077D RID: 1917
		// (set) Token: 0x0600077E RID: 1918
		[DispId(1447)]
		bool PersonalViewListSettings { [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600077F RID: 1919
		// (set) Token: 0x06000780 RID: 1920
		[DispId(1448)]
		bool PersonalViewPrintSettings { [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000781 RID: 1921
		[DispId(1449)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCaches PivotCaches();

		// Token: 0x06000782 RID: 1922
		[DispId(1166)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Post([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DestName);

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000783 RID: 1923
		// (set) Token: 0x06000784 RID: 1924
		[DispId(405)]
		bool PrecisionAsDisplayed { [LCIDConversion(0)] [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(405)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000785 RID: 1925
		[TypeLibFunc(1088)]
		[DispId(905)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06000786 RID: 1926
		[LCIDConversion(1)]
		[DispId(281)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06000787 RID: 1927
		[TypeLibFunc(1088)]
		[DispId(282)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x06000788 RID: 1928
		[DispId(1450)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000789 RID: 1929
		[DispId(588)]
		bool ProtectStructure { [DispId(588)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600078A RID: 1930
		[DispId(295)]
		bool ProtectWindows { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600078B RID: 1931
		[DispId(296)]
		bool ReadOnly { [DispId(296)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x0600078C RID: 1932
		[DispId(297)]
		bool _ReadOnlyRecommended { [LCIDConversion(0)] [DispId(297)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600078D RID: 1933
		[DispId(1452)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshAll();

		// Token: 0x0600078E RID: 1934
		[DispId(977)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x0600078F RID: 1935
		[LCIDConversion(0)]
		[DispId(978)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x06000790 RID: 1936
		[DispId(1453)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveUser([In] int Index);

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000791 RID: 1937
		[DispId(1172)]
		int RevisionNumber { [DispId(1172)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000792 RID: 1938
		[DispId(946)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Route();

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000793 RID: 1939
		[DispId(951)]
		bool Routed { [LCIDConversion(0)] [DispId(951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000794 RID: 1940
		[DispId(949)]
		RoutingSlip RoutingSlip { [DispId(949)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000795 RID: 1941
		[LCIDConversion(1)]
		[DispId(634)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunAutoMacros([In] XlRunAutoMacro Which);

		// Token: 0x06000796 RID: 1942
		[DispId(283)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x06000797 RID: 1943
		[DispId(284)]
		[TypeLibFunc(1088)]
		[LCIDConversion(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06000798 RID: 1944
		[DispId(175)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveCopyAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000799 RID: 1945
		// (set) Token: 0x0600079A RID: 1946
		[DispId(298)]
		bool Saved { [DispId(298)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600079B RID: 1947
		// (set) Token: 0x0600079C RID: 1948
		[DispId(406)]
		bool SaveLinkValues { [LCIDConversion(0)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600079D RID: 1949
		[DispId(947)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMail([MarshalAs(UnmanagedType.Struct)] [In] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReturnReceipt);

		// Token: 0x0600079E RID: 1950
		[LCIDConversion(2)]
		[DispId(980)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [In] XlPriority Priority = XlPriority.xlPriorityNormal);

		// Token: 0x0600079F RID: 1951
		[LCIDConversion(2)]
		[DispId(809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLinkOnData([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060007A0 RID: 1952
		[DispId(485)]
		Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060007A1 RID: 1953
		// (set) Token: 0x060007A2 RID: 1954
		[DispId(1171)]
		bool ShowConflictHistory { [DispId(1171)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1171)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060007A3 RID: 1955
		[DispId(493)]
		Styles Styles { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060007A4 RID: 1956
		// (set) Token: 0x060007A5 RID: 1957
		[DispId(953)]
		string Subject { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(953)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(953)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060007A6 RID: 1958
		// (set) Token: 0x060007A7 RID: 1959
		[DispId(199)]
		string Title { [TypeLibFunc(64)] [DispId(199)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(199)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060007A8 RID: 1960
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x060007A9 RID: 1961
		[DispId(1455)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnprotectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x060007AA RID: 1962
		[DispId(995)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateFromFile();

		// Token: 0x060007AB RID: 1963
		[LCIDConversion(2)]
		[DispId(804)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateLink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060007AC RID: 1964
		// (set) Token: 0x060007AD RID: 1965
		[DispId(411)]
		bool UpdateRemoteReferences { [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060007AE RID: 1966
		// (set) Token: 0x060007AF RID: 1967
		[DispId(1210)]
		bool UserControl { [TypeLibFunc(64)] [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1210)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060007B0 RID: 1968
		[DispId(1173)]
		object UserStatus { [LCIDConversion(0)] [DispId(1173)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060007B1 RID: 1969
		[DispId(1456)]
		CustomViews CustomViews { [DispId(1456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060007B2 RID: 1970
		[DispId(430)]
		Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060007B3 RID: 1971
		[DispId(494)]
		Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060007B4 RID: 1972
		[DispId(299)]
		bool WriteReserved { [LCIDConversion(0)] [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060007B5 RID: 1973
		[DispId(300)]
		string WriteReservedBy { [LCIDConversion(0)] [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060007B6 RID: 1974
		[DispId(581)]
		Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060007B7 RID: 1975
		[DispId(579)]
		Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060007B8 RID: 1976
		// (set) Token: 0x060007B9 RID: 1977
		[DispId(1457)]
		bool TemplateRemoveExtData { [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007BA RID: 1978
		[DispId(1458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HighlightChangesOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060007BB RID: 1979
		// (set) Token: 0x060007BC RID: 1980
		[DispId(1461)]
		bool HighlightChangesOnScreen { [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060007BD RID: 1981
		// (set) Token: 0x060007BE RID: 1982
		[DispId(1462)]
		bool KeepChangeHistory { [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060007BF RID: 1983
		// (set) Token: 0x060007C0 RID: 1984
		[DispId(1463)]
		bool ListChangesOnNewSheet { [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007C1 RID: 1985
		[DispId(1464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PurgeChangeHistoryNow([In] int Days, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x060007C2 RID: 1986
		[DispId(1466)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x060007C3 RID: 1987
		[DispId(1467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x060007C4 RID: 1988
		[TypeLibFunc(64)]
		[DispId(684)]
		[LCIDConversion(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x060007C5 RID: 1989
		[DispId(1468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetColors();

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060007C6 RID: 1990
		[DispId(1469)]
		VBProject VBProject { [DispId(1469)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007C7 RID: 1991
		[DispId(1470)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x060007C8 RID: 1992
		[DispId(1476)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060007C9 RID: 1993
		[DispId(1769)]
		bool IsInplace { [DispId(1769)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007CA RID: 1994
		[DispId(1772)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060007CB RID: 1995
		[DispId(1818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WebPagePreview();

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060007CC RID: 1996
		[DispId(1819)]
		PublishObjects PublishObjects { [DispId(1819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060007CD RID: 1997
		[DispId(1820)]
		WebOptions WebOptions { [DispId(1820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007CE RID: 1998
		[DispId(1821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060007CF RID: 1999
		[DispId(1823)]
		HTMLProject HTMLProject { [DispId(1823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060007D0 RID: 2000
		// (set) Token: 0x060007D1 RID: 2001
		[DispId(1824)]
		bool EnvelopeVisible { [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060007D2 RID: 2002
		[DispId(1806)]
		int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007D3 RID: 2003
		[TypeLibFunc(64)]
		[DispId(2044)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy17([In] int calcid);

		// Token: 0x060007D4 RID: 2004
		[TypeLibFunc(64)]
		[DispId(1826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060007D5 RID: 2005
		[DispId(1828)]
		bool VBASigned { [DispId(1828)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060007D6 RID: 2006
		// (set) Token: 0x060007D7 RID: 2007
		[DispId(2046)]
		bool ShowPivotTableFieldList { [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060007D8 RID: 2008
		// (set) Token: 0x060007D9 RID: 2009
		[DispId(864)]
		XlUpdateLinks UpdateLinks { [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007DA RID: 2010
		[DispId(2047)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkType Type);

		// Token: 0x060007DB RID: 2011
		[DispId(2048)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy16();

		// Token: 0x060007DC RID: 2012
		[LCIDConversion(12)]
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060007DD RID: 2013
		// (set) Token: 0x060007DE RID: 2014
		[DispId(2049)]
		bool EnableAutoRecover { [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060007DF RID: 2015
		// (set) Token: 0x060007E0 RID: 2016
		[DispId(2050)]
		bool RemovePersonalInformation { [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060007E1 RID: 2017
		[DispId(1927)]
		string FullNameURLEncoded { [DispId(1927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060007E2 RID: 2018
		[DispId(2051)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIn([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MakePublic);

		// Token: 0x060007E3 RID: 2019
		[DispId(2053)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CanCheckIn();

		// Token: 0x060007E4 RID: 2020
		[DispId(2054)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAttachment);

		// Token: 0x060007E5 RID: 2021
		[DispId(2057)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x060007E6 RID: 2022
		[DispId(2058)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndReview();

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060007E7 RID: 2023
		// (set) Token: 0x060007E8 RID: 2024
		[DispId(429)]
		string Password { [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060007E9 RID: 2025
		// (set) Token: 0x060007EA RID: 2026
		[DispId(1128)]
		string WritePassword { [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060007EB RID: 2027
		[DispId(2059)]
		string PasswordEncryptionProvider { [DispId(2059)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060007EC RID: 2028
		[DispId(2060)]
		string PasswordEncryptionAlgorithm { [DispId(2060)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060007ED RID: 2029
		[DispId(2061)]
		int PasswordEncryptionKeyLength { [DispId(2061)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007EE RID: 2030
		[DispId(2062)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionProvider, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionAlgorithm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionFileProperties);

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060007EF RID: 2031
		[DispId(2063)]
		bool PasswordEncryptionFileProperties { [DispId(2063)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060007F0 RID: 2032
		// (set) Token: 0x060007F1 RID: 2033
		[DispId(2005)]
		bool ReadOnlyRecommended { [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007F2 RID: 2034
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060007F3 RID: 2035
		[DispId(2064)]
		SmartTagOptions SmartTagOptions { [DispId(2064)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007F4 RID: 2036
		[DispId(2065)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecheckSmartTags();

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060007F5 RID: 2037
		[DispId(2264)]
		Permission Permission { [DispId(2264)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060007F6 RID: 2038
		[DispId(2265)]
		SharedWorkspace SharedWorkspace { [DispId(2265)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060007F7 RID: 2039
		[DispId(2266)]
		Sync Sync { [DispId(2266)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007F8 RID: 2040
		[DispId(2267)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060007F9 RID: 2041
		[DispId(2268)]
		XmlNamespaces XmlNamespaces { [DispId(2268)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060007FA RID: 2042
		[DispId(2269)]
		XmlMaps XmlMaps { [DispId(2269)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007FB RID: 2043
		[DispId(2270)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult XmlImport([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060007FC RID: 2044
		[DispId(2273)]
		SmartDocument SmartDocument { [DispId(2273)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060007FD RID: 2045
		[DispId(2274)]
		DocumentLibraryVersions DocumentLibraryVersions { [DispId(2274)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060007FE RID: 2046
		// (set) Token: 0x060007FF RID: 2047
		[DispId(2275)]
		bool InactiveListBorderVisible { [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000800 RID: 2048
		// (set) Token: 0x06000801 RID: 2049
		[DispId(2276)]
		bool DisplayInkComments { [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000802 RID: 2050
		[DispId(2277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult XmlImportXml([MarshalAs(UnmanagedType.BStr)] [In] string Data, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x06000803 RID: 2051
		[DispId(2278)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsXMLData([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map);

		// Token: 0x06000804 RID: 2052
		[DispId(2279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleFormsDesign();
	}
}
