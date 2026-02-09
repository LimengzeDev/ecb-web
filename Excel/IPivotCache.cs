using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000FD RID: 253
	[TypeLibType(4112)]
	[Guid("0002441C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotCache
	{
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060008EE RID: 2286
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060008EF RID: 2287
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060008F0 RID: 2288
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060008F1 RID: 2289
		// (set) Token: 0x060008F2 RID: 2290
		[DispId(1427)]
		bool BackgroundQuery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060008F3 RID: 2291
		// (set) Token: 0x060008F4 RID: 2292
		[DispId(1432)]
		object Connection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060008F5 RID: 2293
		// (set) Token: 0x060008F6 RID: 2294
		[DispId(1477)]
		bool EnableRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060008F7 RID: 2295
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060008F8 RID: 2296
		[DispId(372)]
		int MemoryUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060008F9 RID: 2297
		// (set) Token: 0x060008FA RID: 2298
		[DispId(1428)]
		bool OptimizeCache { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060008FB RID: 2299
		[DispId(1478)]
		int RecordCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008FC RID: 2300
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060008FD RID: 2301
		[DispId(696)]
		DateTime RefreshDate { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060008FE RID: 2302
		[DispId(697)]
		string RefreshName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060008FF RID: 2303
		// (set) Token: 0x06000900 RID: 2304
		[DispId(1479)]
		bool RefreshOnFileOpen { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000901 RID: 2305
		// (set) Token: 0x06000902 RID: 2306
		[DispId(1480)]
		object Sql { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000903 RID: 2307
		// (set) Token: 0x06000904 RID: 2308
		[DispId(1481)]
		bool SavePassword { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000905 RID: 2309
		// (set) Token: 0x06000906 RID: 2310
		[DispId(686)]
		object SourceData { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000907 RID: 2311
		// (set) Token: 0x06000908 RID: 2312
		[DispId(1829)]
		object CommandText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000909 RID: 2313
		// (set) Token: 0x0600090A RID: 2314
		[DispId(1830)]
		XlCmdType CommandType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x0600090B RID: 2315
		[DispId(1831)]
		XlQueryType QueryType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x0600090C RID: 2316
		// (set) Token: 0x0600090D RID: 2317
		[DispId(1832)]
		bool MaintainConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600090E RID: 2318
		// (set) Token: 0x0600090F RID: 2319
		[DispId(1833)]
		int RefreshPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000910 RID: 2320
		// (set) Token: 0x06000911 RID: 2321
		[DispId(1165)]
		object Recordset { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x06000912 RID: 2322
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000913 RID: 2323
		// (set) Token: 0x06000914 RID: 2324
		[DispId(1835)]
		object LocalConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000915 RID: 2325
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable CreatePivotTable([MarshalAs(UnmanagedType.Struct)] [In] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DefaultVersion);

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000916 RID: 2326
		// (set) Token: 0x06000917 RID: 2327
		[DispId(1837)]
		bool UseLocalConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000918 RID: 2328
		[DispId(2074)]
		object ADOConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000919 RID: 2329
		[DispId(2075)]
		bool IsConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600091A RID: 2330
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MakeConnection();

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600091B RID: 2331
		[DispId(2077)]
		bool OLAP { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600091C RID: 2332
		[DispId(685)]
		XlPivotTableSourceType SourceType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600091D RID: 2333
		// (set) Token: 0x0600091E RID: 2334
		[DispId(2078)]
		XlPivotTableMissingItems MissingItemsLimit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600091F RID: 2335
		// (set) Token: 0x06000920 RID: 2336
		[DispId(2079)]
		string SourceConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000921 RID: 2337
		[DispId(2080)]
		string SourceDataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000922 RID: 2338
		// (set) Token: 0x06000923 RID: 2339
		[DispId(2081)]
		XlRobustConnect RobustConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000924 RID: 2340
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);
	}
}
