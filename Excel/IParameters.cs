using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000150 RID: 336
	[TypeLibType(4112)]
	[Guid("0002442B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IParameters : IEnumerable
	{
		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06001722 RID: 5922
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001723 RID: 5923
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001724 RID: 5924
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001725 RID: 5925
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Parameter Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object iDataType);

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06001726 RID: 5926
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001727 RID: 5927
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Parameter Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000AD4 RID: 2772
		[DispId(0)]
		[IndexerName("_Default")]
		Parameter this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001729 RID: 5929
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600172A RID: 5930
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
