using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200019D RID: 413
	[Guid("000C1717-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoBorder
	{
		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06000C86 RID: 3206
		// (set) Token: 0x06000C85 RID: 3205
		[DispId(1610743808)]
		object Color { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06000C88 RID: 3208
		// (set) Token: 0x06000C87 RID: 3207
		[DispId(1610743810)]
		object ColorIndex { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06000C8A RID: 3210
		// (set) Token: 0x06000C89 RID: 3209
		[DispId(1610743812)]
		object LineStyle { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06000C8C RID: 3212
		// (set) Token: 0x06000C8B RID: 3211
		[DispId(1610743814)]
		object Weight { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06000C8D RID: 3213
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06000C8E RID: 3214
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06000C8F RID: 3215
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
