using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F9 RID: 249
	[TypeLibType(4112)]
	[Guid("00020867-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IMenuItems : IEnumerable
	{
		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600083D RID: 2109
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x0600083E RID: 2110
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600083F RID: 2111
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000840 RID: 2112
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MenuItem Add([MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OnAction, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Restore, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StatusBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID);

		// Token: 0x06000841 RID: 2113
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Menu AddMenu([MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Restore);

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000842 RID: 2114
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C8 RID: 968
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000844 RID: 2116
		[DispId(170)]
		object Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000845 RID: 2117
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
