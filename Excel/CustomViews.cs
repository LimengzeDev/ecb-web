using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200022F RID: 559
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024422-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CustomViews
	{
		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x0600306D RID: 12397
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x0600306E RID: 12398
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x0600306F RID: 12399
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x06003070 RID: 12400
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003071 RID: 12401
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Item([MarshalAs(UnmanagedType.Struct)] [In] object ViewName);

		// Token: 0x06003072 RID: 12402
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Add([MarshalAs(UnmanagedType.BStr)] [In] string ViewName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintSettings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowColSettings);

		// Token: 0x17001797 RID: 6039
		[DispId(0)]
		[IndexerName("_Default")]
		CustomView this[[MarshalAs(UnmanagedType.Struct)] [In] object ViewName]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003074 RID: 12404
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
