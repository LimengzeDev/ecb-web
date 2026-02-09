using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C1 RID: 449
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("0002447B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IXmlMap
	{
		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06001EA3 RID: 7843
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06001EA4 RID: 7844
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06001EA5 RID: 7845
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06001EA6 RID: 7846
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06001EA7 RID: 7847
		// (set) Token: 0x06001EA8 RID: 7848
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06001EA9 RID: 7849
		[DispId(2334)]
		bool IsExportable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06001EAA RID: 7850
		// (set) Token: 0x06001EAB RID: 7851
		[DispId(2335)]
		bool ShowImportExportValidationErrors { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06001EAC RID: 7852
		// (set) Token: 0x06001EAD RID: 7853
		[DispId(2336)]
		bool SaveDataSourceDefinition { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06001EAE RID: 7854
		// (set) Token: 0x06001EAF RID: 7855
		[DispId(1868)]
		bool AdjustColumnWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06001EB0 RID: 7856
		// (set) Token: 0x06001EB1 RID: 7857
		[DispId(2337)]
		bool PreserveColumnFilter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06001EB2 RID: 7858
		// (set) Token: 0x06001EB3 RID: 7859
		[DispId(2338)]
		bool PreserveNumberFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06001EB4 RID: 7860
		// (set) Token: 0x06001EB5 RID: 7861
		[DispId(2339)]
		bool AppendOnImport { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06001EB6 RID: 7862
		[DispId(2340)]
		string RootElementName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06001EB7 RID: 7863
		[DispId(2341)]
		XmlNamespace RootElementNamespace { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06001EB8 RID: 7864
		[DispId(2342)]
		XmlSchemas Schemas { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06001EB9 RID: 7865
		[DispId(2343)]
		XmlDataBinding DataBinding { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001EBA RID: 7866
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001EBB RID: 7867
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult Import([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06001EBC RID: 7868
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult ImportXml([MarshalAs(UnmanagedType.BStr)] [In] string XmlData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06001EBD RID: 7869
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlExportResult Export([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06001EBE RID: 7870
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlExportResult ExportXml([MarshalAs(UnmanagedType.BStr)] out string Data);
	}
}
