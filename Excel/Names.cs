using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200022A RID: 554
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("000208B8-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Names
	{
		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x06002FD1 RID: 12241
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06002FD2 RID: 12242
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06002FD3 RID: 12243
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002FD4 RID: 12244
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MacroType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NameLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1Local);

		// Token: 0x06002FD5 RID: 12245
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x06002FD6 RID: 12246
		[DispId(0)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06002FD7 RID: 12247
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002FD8 RID: 12248
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
