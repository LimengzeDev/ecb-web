using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C7 RID: 455
	[InterfaceType(2)]
	[Guid("00020892-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Windows
	{
		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06001F5E RID: 8030
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06001F5F RID: 8031
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06001F60 RID: 8032
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001F61 RID: 8033
		[DispId(638)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Arrange([In] XlArrangeStyle ArrangeStyle = XlArrangeStyle.xlArrangeStyleTiled, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActiveWorkbook, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncHorizontal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncVertical);

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06001F62 RID: 8034
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06001F63 RID: 8035
		[DispId(170)]
		Window Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001F64 RID: 8036
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000FE7 RID: 4071
		[DispId(0)]
		[IndexerName("_Default")]
		Window this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001F66 RID: 8038
		[DispId(2246)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool CompareSideBySideWith([MarshalAs(UnmanagedType.Struct)] [In] object WindowName);

		// Token: 0x06001F67 RID: 8039
		[DispId(2248)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool BreakSideBySide();

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06001F68 RID: 8040
		// (set) Token: 0x06001F69 RID: 8041
		[DispId(2249)]
		bool SyncScrollingSideBySide { [DispId(2249)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2249)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F6A RID: 8042
		[DispId(2250)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetPositionsSideBySide();
	}
}
