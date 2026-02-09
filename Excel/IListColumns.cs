using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B8 RID: 440
	[Guid("00024472-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListColumns : IEnumerable
	{
		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06001E5A RID: 7770
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06001E5B RID: 7771
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06001E5C RID: 7772
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E5D RID: 7773
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListColumn Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x17000F3B RID: 3899
		[DispId(0)]
		[IndexerName("_Default")]
		ListColumn this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E5F RID: 7775
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06001E60 RID: 7776
		[DispId(170)]
		ListColumn Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06001E61 RID: 7777
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
