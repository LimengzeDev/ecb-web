using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000286 RID: 646
	[InterfaceType(2)]
	[Guid("0002445D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Error
	{
		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x06003718 RID: 14104
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x06003719 RID: 14105
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B93 RID: 7059
		// (get) Token: 0x0600371A RID: 14106
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B94 RID: 7060
		// (get) Token: 0x0600371B RID: 14107
		[DispId(6)]
		bool Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B95 RID: 7061
		// (get) Token: 0x0600371C RID: 14108
		// (set) Token: 0x0600371D RID: 14109
		[DispId(2210)]
		bool Ignore { [DispId(2210)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2210)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
