using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002A1 RID: 673
	[Guid("00024478-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface XmlDataBinding
	{
		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x0600381B RID: 14363
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x0600381C RID: 14364
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x0600381D RID: 14365
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x0600381E RID: 14366
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600381F RID: 14367
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlImportResult Refresh();

		// Token: 0x06003820 RID: 14368
		[DispId(2329)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LoadSettings([MarshalAs(UnmanagedType.BStr)] [In] string Url);

		// Token: 0x06003821 RID: 14369
		[DispId(2330)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearSettings();

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x06003822 RID: 14370
		[DispId(2331)]
		string SourceUrl { [DispId(2331)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
