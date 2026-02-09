using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000146 RID: 326
	[TypeLibType(4112)]
	[Guid("00024422-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICustomViews : IEnumerable
	{
		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x0600165A RID: 5722
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x0600165B RID: 5723
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x0600165C RID: 5724
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x0600165D RID: 5725
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600165E RID: 5726
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Item([MarshalAs(UnmanagedType.Struct)] [In] object ViewName);

		// Token: 0x0600165F RID: 5727
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Add([MarshalAs(UnmanagedType.BStr)] [In] string ViewName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintSettings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowColSettings);

		// Token: 0x17000A61 RID: 2657
		[DispId(0)]
		[IndexerName("_Default")]
		CustomView this[[MarshalAs(UnmanagedType.Struct)] [In] object ViewName]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001661 RID: 5729
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
