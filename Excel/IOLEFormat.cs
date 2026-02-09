using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000188 RID: 392
	[TypeLibType(4112)]
	[Guid("00024441-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IOLEFormat
	{
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06001BF4 RID: 7156
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06001BF5 RID: 7157
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06001BF6 RID: 7158
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BF7 RID: 7159
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06001BF8 RID: 7160
		[DispId(1049)]
		object Object { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06001BF9 RID: 7161
		[DispId(1523)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001BFA RID: 7162
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Verb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Verb);
	}
}
