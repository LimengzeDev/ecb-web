using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200019E RID: 414
	[TypeLibType(4304)]
	[Guid("000C1715-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoWalls
	{
		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06000C90 RID: 3216
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000C91 RID: 3217
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06000C92 RID: 3218
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06000C93 RID: 3219
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000C94 RID: 3220
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06000C95 RID: 3221
		[DispId(129)]
		IMsoInterior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06000C96 RID: 3222
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06000C97 RID: 3223
		// (set) Token: 0x06000C98 RID: 3224
		[DispId(161)]
		object PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000C99 RID: 3225
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06000C9A RID: 3226
		// (set) Token: 0x06000C9B RID: 3227
		[DispId(162)]
		object PictureUnit { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06000C9C RID: 3228
		// (set) Token: 0x06000C9D RID: 3229
		[DispId(2419)]
		int Thickness { [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06000C9E RID: 3230
		[DispId(1610743822)]
		IMsoChartFormat Format { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06000C9F RID: 3231
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06000CA0 RID: 3232
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
