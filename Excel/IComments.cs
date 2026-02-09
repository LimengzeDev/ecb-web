using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200014A RID: 330
	[TypeLibType(4112)]
	[Guid("00024426-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IComments : IEnumerable
	{
		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x0600167F RID: 5759
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001680 RID: 5760
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06001681 RID: 5761
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06001682 RID: 5762
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001683 RID: 5763
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Item([In] int Index);

		// Token: 0x17000A7B RID: 2683
		[DispId(0)]
		[IndexerName("_Default")]
		Comment this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001685 RID: 5765
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
