using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200023A RID: 570
	[Guid("0002442C-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface ODBCError
	{
		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x0600313E RID: 12606
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x0600313F RID: 12607
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06003140 RID: 12608
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06003141 RID: 12609
		[DispId(1603)]
		string SqlState { [DispId(1603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06003142 RID: 12610
		[DispId(1490)]
		string ErrorString { [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
