using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000192 RID: 402
	[Guid("0002444B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TreeviewControl
	{
		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06001C93 RID: 7315
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06001C94 RID: 7316
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06001C95 RID: 7317
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06001C96 RID: 7318
		// (set) Token: 0x06001C97 RID: 7319
		[DispId(268)]
		object Hidden { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06001C98 RID: 7320
		// (set) Token: 0x06001C99 RID: 7321
		[DispId(1917)]
		object Drilled { [DispId(1917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
