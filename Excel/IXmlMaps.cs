using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C2 RID: 450
	[TypeLibType(4112)]
	[Guid("0002447C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IXmlMaps : IEnumerable
	{
		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06001EBF RID: 7871
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06001EC0 RID: 7872
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06001EC1 RID: 7873
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001EC2 RID: 7874
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XmlMap Add([MarshalAs(UnmanagedType.BStr)] [In] string Schema, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootElementName);

		// Token: 0x17000F86 RID: 3974
		[DispId(0)]
		[IndexerName("_Default")]
		XmlMap this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06001EC4 RID: 7876
		[DispId(170)]
		XmlMap Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06001EC5 RID: 7877
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001EC6 RID: 7878
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
