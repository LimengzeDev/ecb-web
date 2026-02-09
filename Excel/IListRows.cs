using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001BA RID: 442
	[TypeLibType(4112)]
	[Guid("00024474-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IListRows : IEnumerable
	{
		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06001E70 RID: 7792
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06001E71 RID: 7793
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06001E72 RID: 7794
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E73 RID: 7795
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListRow Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x17000F4C RID: 3916
		[DispId(0)]
		[IndexerName("_Default")]
		ListRow this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E75 RID: 7797
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06001E76 RID: 7798
		[DispId(170)]
		ListRow Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06001E77 RID: 7799
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
