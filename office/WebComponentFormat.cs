using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DC RID: 220
	[Guid("000CD102-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface WebComponentFormat
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060007C5 RID: 1989
		[DispId(1)]
		object Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060007C6 RID: 1990
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060007C7 RID: 1991
		// (set) Token: 0x060007C8 RID: 1992
		[DispId(3)]
		string URL { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060007C9 RID: 1993
		// (set) Token: 0x060007CA RID: 1994
		[DispId(4)]
		string HTML { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060007CB RID: 1995
		// (set) Token: 0x060007CC RID: 1996
		[DispId(5)]
		string Name { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060007CD RID: 1997
		// (set) Token: 0x060007CE RID: 1998
		[DispId(6)]
		int Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060007CF RID: 1999
		// (set) Token: 0x060007D0 RID: 2000
		[DispId(7)]
		int Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060007D1 RID: 2001
		// (set) Token: 0x060007D2 RID: 2002
		[DispId(8)]
		string PreviewGraphic { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060007D3 RID: 2003
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LaunchPropertiesWindow();
	}
}
