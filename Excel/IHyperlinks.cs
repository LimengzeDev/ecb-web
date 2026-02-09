using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000154 RID: 340
	[Guid("00024430-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IHyperlinks : IEnumerable
	{
		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06001755 RID: 5973
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06001756 RID: 5974
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06001757 RID: 5975
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001758 RID: 5976
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Anchor, [MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScreenTip, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextToDisplay);

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06001759 RID: 5977
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x0600175A RID: 5978
		[DispId(170)]
		Hyperlink Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF6 RID: 2806
		[DispId(0)]
		[IndexerName("_Default")]
		Hyperlink this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600175C RID: 5980
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600175D RID: 5981
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
