using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A5 RID: 421
	[TypeLibType(4112)]
	[Guid("0002445F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISmartTagActions : IEnumerable
	{
		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06001DA4 RID: 7588
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06001DA5 RID: 7589
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06001DA6 RID: 7590
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06001DA7 RID: 7591
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC2 RID: 3778
		[DispId(0)]
		[IndexerName("_Default")]
		SmartTagAction this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06001DA9 RID: 7593
		[DispId(170)]
		SmartTagAction Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001DAA RID: 7594
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
