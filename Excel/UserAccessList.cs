using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000295 RID: 661
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002446C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface UserAccessList
	{
		// Token: 0x17001BF5 RID: 7157
		// (get) Token: 0x060037A6 RID: 14246
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BF6 RID: 7158
		// (get) Token: 0x060037A7 RID: 14247
		[DispId(170)]
		UserAccess Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060037A8 RID: 14248
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		UserAccess Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool AllowEdit);

		// Token: 0x060037A9 RID: 14249
		[DispId(2239)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DeleteAll();

		// Token: 0x17001BF7 RID: 7159
		[DispId(0)]
		[IndexerName("_Default")]
		UserAccess this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060037AB RID: 14251
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
