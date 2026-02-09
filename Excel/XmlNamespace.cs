using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200029F RID: 671
	[InterfaceType(2)]
	[Guid("00024476-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface XmlNamespace
	{
		// Token: 0x17001C3A RID: 7226
		// (get) Token: 0x0600380C RID: 14348
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x0600380D RID: 14349
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x0600380E RID: 14350
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x0600380F RID: 14351
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C3E RID: 7230
		// (get) Token: 0x06003810 RID: 14352
		[DispId(2325)]
		string Uri { [DispId(2325)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x06003811 RID: 14353
		[DispId(2326)]
		string Prefix { [DispId(2326)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
