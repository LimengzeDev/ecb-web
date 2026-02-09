using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F7 RID: 247
	[Guid("00020865-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMenus : IEnumerable
	{
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x0600082B RID: 2091
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x0600082C RID: 2092
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600082D RID: 2093
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600082E RID: 2094
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Menu Add([MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Restore);

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600082F RID: 2095
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003BB RID: 955
		[DispId(0)]
		[IndexerName("_Default")]
		Menu this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000831 RID: 2097
		[DispId(170)]
		Menu Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000832 RID: 2098
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
