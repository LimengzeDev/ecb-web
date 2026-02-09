using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200018D RID: 397
	[Guid("00024446-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IOLEDBErrors : IEnumerable
	{
		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06001C26 RID: 7206
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06001C27 RID: 7207
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06001C28 RID: 7208
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06001C29 RID: 7209
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001C2A RID: 7210
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OLEDBError Item([In] int Index);

		// Token: 0x17000DC6 RID: 3526
		[DispId(0)]
		[IndexerName("_Default")]
		OLEDBError this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001C2C RID: 7212
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
