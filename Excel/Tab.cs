using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000292 RID: 658
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024469-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Tab
	{
		// Token: 0x17001BEA RID: 7146
		// (get) Token: 0x06003792 RID: 14226
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BEB RID: 7147
		// (get) Token: 0x06003793 RID: 14227
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BEC RID: 7148
		// (get) Token: 0x06003794 RID: 14228
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BED RID: 7149
		// (get) Token: 0x06003795 RID: 14229
		// (set) Token: 0x06003796 RID: 14230
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001BEE RID: 7150
		// (get) Token: 0x06003797 RID: 14231
		// (set) Token: 0x06003798 RID: 14232
		[DispId(97)]
		XlColorIndex ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
