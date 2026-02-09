using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002A4 RID: 676
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("0002447B-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface XmlMap
	{
		// Token: 0x17001C58 RID: 7256
		// (get) Token: 0x06003830 RID: 14384
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C59 RID: 7257
		// (get) Token: 0x06003831 RID: 14385
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C5A RID: 7258
		// (get) Token: 0x06003832 RID: 14386
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C5B RID: 7259
		// (get) Token: 0x06003833 RID: 14387
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C5C RID: 7260
		// (get) Token: 0x06003834 RID: 14388
		// (set) Token: 0x06003835 RID: 14389
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C5D RID: 7261
		// (get) Token: 0x06003836 RID: 14390
		[DispId(2334)]
		bool IsExportable { [DispId(2334)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C5E RID: 7262
		// (get) Token: 0x06003837 RID: 14391
		// (set) Token: 0x06003838 RID: 14392
		[DispId(2335)]
		bool ShowImportExportValidationErrors { [DispId(2335)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2335)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C5F RID: 7263
		// (get) Token: 0x06003839 RID: 14393
		// (set) Token: 0x0600383A RID: 14394
		[DispId(2336)]
		bool SaveDataSourceDefinition { [DispId(2336)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2336)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C60 RID: 7264
		// (get) Token: 0x0600383B RID: 14395
		// (set) Token: 0x0600383C RID: 14396
		[DispId(1868)]
		bool AdjustColumnWidth { [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C61 RID: 7265
		// (get) Token: 0x0600383D RID: 14397
		// (set) Token: 0x0600383E RID: 14398
		[DispId(2337)]
		bool PreserveColumnFilter { [DispId(2337)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2337)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C62 RID: 7266
		// (get) Token: 0x0600383F RID: 14399
		// (set) Token: 0x06003840 RID: 14400
		[DispId(2338)]
		bool PreserveNumberFormatting { [DispId(2338)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2338)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C63 RID: 7267
		// (get) Token: 0x06003841 RID: 14401
		// (set) Token: 0x06003842 RID: 14402
		[DispId(2339)]
		bool AppendOnImport { [DispId(2339)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2339)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C64 RID: 7268
		// (get) Token: 0x06003843 RID: 14403
		[DispId(2340)]
		string RootElementName { [DispId(2340)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C65 RID: 7269
		// (get) Token: 0x06003844 RID: 14404
		[DispId(2341)]
		XmlNamespace RootElementNamespace { [DispId(2341)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C66 RID: 7270
		// (get) Token: 0x06003845 RID: 14405
		[DispId(2342)]
		XmlSchemas Schemas { [DispId(2342)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C67 RID: 7271
		// (get) Token: 0x06003846 RID: 14406
		[DispId(2343)]
		XmlDataBinding DataBinding { [DispId(2343)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003847 RID: 14407
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003848 RID: 14408
		[DispId(917)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlImportResult Import([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06003849 RID: 14409
		[DispId(2344)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlImportResult ImportXml([MarshalAs(UnmanagedType.BStr)] [In] string XmlData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600384A RID: 14410
		[DispId(1414)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlExportResult Export([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600384B RID: 14411
		[DispId(2346)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlExportResult ExportXml([MarshalAs(UnmanagedType.BStr)] out string Data);
	}
}
