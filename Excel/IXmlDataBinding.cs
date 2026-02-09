using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001BE RID: 446
	[DefaultMember("_Default")]
	[Guid("00024478-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IXmlDataBinding
	{
		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06001E8E RID: 7822
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06001E8F RID: 7823
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06001E90 RID: 7824
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06001E91 RID: 7825
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001E92 RID: 7826
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult Refresh();

		// Token: 0x06001E93 RID: 7827
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LoadSettings([MarshalAs(UnmanagedType.BStr)] [In] string Url);

		// Token: 0x06001E94 RID: 7828
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearSettings();

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06001E95 RID: 7829
		[DispId(2331)]
		string SourceUrl { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
