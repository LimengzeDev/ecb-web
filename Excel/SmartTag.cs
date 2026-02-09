using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000289 RID: 649
	[Guid("00024460-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface SmartTag
	{
		// Token: 0x17001BA9 RID: 7081
		// (get) Token: 0x06003738 RID: 14136
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BAA RID: 7082
		// (get) Token: 0x06003739 RID: 14137
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BAB RID: 7083
		// (get) Token: 0x0600373A RID: 14138
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BAC RID: 7084
		// (get) Token: 0x0600373B RID: 14139
		[DispId(2212)]
		string DownloadURL { [DispId(2212)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BAD RID: 7085
		// (get) Token: 0x0600373C RID: 14140
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BAE RID: 7086
		// (get) Token: 0x0600373D RID: 14141
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BAF RID: 7087
		// (get) Token: 0x0600373E RID: 14142
		[DispId(2213)]
		string XML { [DispId(2213)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BB0 RID: 7088
		// (get) Token: 0x0600373F RID: 14143
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003740 RID: 14144
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001BB1 RID: 7089
		// (get) Token: 0x06003741 RID: 14145
		[DispId(2214)]
		SmartTagActions SmartTagActions { [DispId(2214)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BB2 RID: 7090
		// (get) Token: 0x06003742 RID: 14146
		[DispId(2135)]
		CustomProperties Properties { [DispId(2135)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
