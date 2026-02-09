using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001E6 RID: 486
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002441C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotCache
	{
		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06002301 RID: 8961
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06002302 RID: 8962
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06002303 RID: 8963
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06002304 RID: 8964
		// (set) Token: 0x06002305 RID: 8965
		[DispId(1427)]
		bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06002306 RID: 8966
		// (set) Token: 0x06002307 RID: 8967
		[DispId(1432)]
		object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06002308 RID: 8968
		// (set) Token: 0x06002309 RID: 8969
		[DispId(1477)]
		bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x0600230A RID: 8970
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x0600230B RID: 8971
		[DispId(372)]
		int MemoryUsed { [DispId(372)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x0600230C RID: 8972
		// (set) Token: 0x0600230D RID: 8973
		[DispId(1428)]
		bool OptimizeCache { [DispId(1428)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1428)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x0600230E RID: 8974
		[DispId(1478)]
		int RecordCount { [DispId(1478)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600230F RID: 8975
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06002310 RID: 8976
		[DispId(696)]
		DateTime RefreshDate { [DispId(696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06002311 RID: 8977
		[DispId(697)]
		string RefreshName { [DispId(697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06002312 RID: 8978
		// (set) Token: 0x06002313 RID: 8979
		[DispId(1479)]
		bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06002314 RID: 8980
		// (set) Token: 0x06002315 RID: 8981
		[DispId(1480)]
		object Sql { [DispId(1480)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1480)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06002316 RID: 8982
		// (set) Token: 0x06002317 RID: 8983
		[DispId(1481)]
		bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06002318 RID: 8984
		// (set) Token: 0x06002319 RID: 8985
		[DispId(686)]
		object SourceData { [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x0600231A RID: 8986
		// (set) Token: 0x0600231B RID: 8987
		[DispId(1829)]
		object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x0600231C RID: 8988
		// (set) Token: 0x0600231D RID: 8989
		[DispId(1830)]
		XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x0600231E RID: 8990
		[DispId(1831)]
		XlQueryType QueryType { [DispId(1831)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x0600231F RID: 8991
		// (set) Token: 0x06002320 RID: 8992
		[DispId(1832)]
		bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06002321 RID: 8993
		// (set) Token: 0x06002322 RID: 8994
		[DispId(1833)]
		int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06002323 RID: 8995
		// (set) Token: 0x06002324 RID: 8996
		[DispId(1165)]
		object Recordset { [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x06002325 RID: 8997
		[DispId(1834)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06002326 RID: 8998
		// (set) Token: 0x06002327 RID: 8999
		[DispId(1835)]
		object LocalConnection { [DispId(1835)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1835)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002328 RID: 9000
		[DispId(1836)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable CreatePivotTable([MarshalAs(UnmanagedType.Struct)] [In] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DefaultVersion);

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06002329 RID: 9001
		// (set) Token: 0x0600232A RID: 9002
		[DispId(1837)]
		bool UseLocalConnection { [DispId(1837)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1837)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x0600232B RID: 9003
		[DispId(2074)]
		object ADOConnection { [DispId(2074)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x0600232C RID: 9004
		[DispId(2075)]
		bool IsConnected { [DispId(2075)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600232D RID: 9005
		[DispId(2076)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MakeConnection();

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x0600232E RID: 9006
		[DispId(2077)]
		bool OLAP { [DispId(2077)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x0600232F RID: 9007
		[DispId(685)]
		XlPivotTableSourceType SourceType { [DispId(685)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06002330 RID: 9008
		// (set) Token: 0x06002331 RID: 9009
		[DispId(2078)]
		XlPivotTableMissingItems MissingItemsLimit { [DispId(2078)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2078)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06002332 RID: 9010
		// (set) Token: 0x06002333 RID: 9011
		[DispId(2079)]
		string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06002334 RID: 9012
		[DispId(2080)]
		string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06002335 RID: 9013
		// (set) Token: 0x06002336 RID: 9014
		[DispId(2081)]
		XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002337 RID: 9015
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);
	}
}
