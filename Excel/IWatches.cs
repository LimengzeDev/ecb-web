using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200019C RID: 412
	[Guid("00024456-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWatches : IEnumerable
	{
		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06001D32 RID: 7474
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06001D33 RID: 7475
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06001D34 RID: 7476
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001D35 RID: 7477
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Watch Add([MarshalAs(UnmanagedType.Struct)] [In] object Source);

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06001D36 RID: 7478
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E73 RID: 3699
		[DispId(0)]
		[IndexerName("_Default")]
		Watch this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06001D38 RID: 7480
		[DispId(170)]
		Watch Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001D39 RID: 7481
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001D3A RID: 7482
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
