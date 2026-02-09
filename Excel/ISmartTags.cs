using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A7 RID: 423
	[TypeLibType(4112)]
	[Guid("00024461-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISmartTags : IEnumerable
	{
		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06001DB6 RID: 7606
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06001DB7 RID: 7607
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06001DB8 RID: 7608
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001DB9 RID: 7609
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SmartTag Add([MarshalAs(UnmanagedType.BStr)] [In] string SmartTagType);

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06001DBA RID: 7610
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ED2 RID: 3794
		[DispId(0)]
		[IndexerName("_Default")]
		SmartTag this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001DBC RID: 7612
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
