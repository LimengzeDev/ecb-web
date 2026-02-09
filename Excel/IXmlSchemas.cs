using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C0 RID: 448
	[TypeLibType(4112)]
	[Guid("0002447A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IXmlSchemas : IEnumerable
	{
		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06001E9C RID: 7836
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06001E9D RID: 7837
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06001E9E RID: 7838
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F70 RID: 3952
		[DispId(0)]
		[IndexerName("_Default")]
		XmlSchema this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06001EA0 RID: 7840
		[DispId(170)]
		XmlSchema Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06001EA1 RID: 7841
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001EA2 RID: 7842
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
