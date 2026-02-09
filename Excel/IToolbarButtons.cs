using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F0 RID: 240
	[Guid("0002085F-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IToolbarButtons : IEnumerable
	{
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x0600070C RID: 1804
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x0600070D RID: 1805
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600070E RID: 1806
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600070F RID: 1807
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ToolbarButton Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Button, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OnAction, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Pushed, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Enabled, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StatusBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID);

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000710 RID: 1808
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000711 RID: 1809
		[DispId(170)]
		ToolbarButton Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000712 RID: 1810
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000338 RID: 824
		[DispId(0)]
		[IndexerName("_Default")]
		ToolbarButton this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
