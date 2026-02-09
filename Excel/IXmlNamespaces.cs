using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001BD RID: 445
	[TypeLibType(4112)]
	[Guid("00024477-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IXmlNamespaces : IEnumerable
	{
		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06001E85 RID: 7813
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06001E86 RID: 7814
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06001E87 RID: 7815
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F5E RID: 3934
		[DispId(0)]
		[IndexerName("_Default")]
		XmlNamespace this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06001E89 RID: 7817
		[DispId(170)]
		XmlNamespace Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06001E8A RID: 7818
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06001E8B RID: 7819
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001E8C RID: 7820
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001E8D RID: 7821
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InstallManifest([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InstallForAllUsers);
	}
}
