using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002A0 RID: 672
	[TypeLibType(4096)]
	[Guid("00024477-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface XmlNamespaces
	{
		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x06003812 RID: 14354
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x06003813 RID: 14355
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x06003814 RID: 14356
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C43 RID: 7235
		[DispId(0)]
		[IndexerName("_Default")]
		XmlNamespace this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x06003816 RID: 14358
		[DispId(170)]
		XmlNamespace Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x06003817 RID: 14359
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x06003818 RID: 14360
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003819 RID: 14361
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600381A RID: 14362
		[DispId(2327)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void InstallManifest([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InstallForAllUsers);
	}
}
