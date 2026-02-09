using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x0200000C RID: 12
	[DefaultMember("Name")]
	[ClassInterface(0)]
	[ComSourceInterfaces("stdole.FontEvents\0\0")]
	[Guid("0BE35203-8F91-11CE-9DE3-00AA004BB851")]
	[TypeLibType(2)]
	[ComImport]
	public class StdFontClass : Font, StdFont, FontEvents_Event, IFont
	{
		// Token: 0x0600003B RID: 59
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern StdFontClass();

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003C RID: 60
		// (set) Token: 0x0600003D RID: 61
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003E RID: 62
		// (set) Token: 0x0600003F RID: 63
		[DispId(2)]
		public virtual extern decimal Size { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000040 RID: 64
		// (set) Token: 0x06000041 RID: 65
		[DispId(3)]
		public virtual extern bool Bold { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000042 RID: 66
		// (set) Token: 0x06000043 RID: 67
		[DispId(4)]
		public virtual extern bool Italic { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000044 RID: 68
		// (set) Token: 0x06000045 RID: 69
		[DispId(5)]
		public virtual extern bool Underline { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000046 RID: 70
		// (set) Token: 0x06000047 RID: 71
		[DispId(6)]
		public virtual extern bool Strikethrough { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000048 RID: 72
		// (set) Token: 0x06000049 RID: 73
		[DispId(7)]
		public virtual extern short Weight { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004A RID: 74
		// (set) Token: 0x0600004B RID: 75
		[DispId(8)]
		public virtual extern short Charset { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004C RID: 76
		// (set) Token: 0x0600004D RID: 77
		public virtual extern string IFont_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004E RID: 78
		// (set) Token: 0x0600004F RID: 79
		public virtual extern decimal IFont_Size { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Currency)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Currency)] [param: In] set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000050 RID: 80
		// (set) Token: 0x06000051 RID: 81
		public virtual extern bool IFont_Bold { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000052 RID: 82
		// (set) Token: 0x06000053 RID: 83
		public virtual extern bool IFont_Italic { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000054 RID: 84
		// (set) Token: 0x06000055 RID: 85
		public virtual extern bool IFont_Underline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000056 RID: 86
		// (set) Token: 0x06000057 RID: 87
		public virtual extern bool IFont_Strikethrough { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000058 RID: 88
		// (set) Token: 0x06000059 RID: 89
		public virtual extern short IFont_Weight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005A RID: 90
		// (set) Token: 0x0600005B RID: 91
		public virtual extern short IFont_Charset { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005C RID: 92
		[ComAliasName("stdole.OLE_HANDLE")]
		public virtual extern int hFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_HANDLE")] get; }

		// Token: 0x0600005D RID: 93
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Clone([MarshalAs(UnmanagedType.Interface)] out IFont ppfont);

		// Token: 0x0600005E RID: 94
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IsEqual([MarshalAs(UnmanagedType.Interface)] [In] IFont pfontOther);

		// Token: 0x0600005F RID: 95
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetRatio([In] int cyLogical, [In] int cyHimetric);

		// Token: 0x06000060 RID: 96
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddRefHfont([ComAliasName("stdole.OLE_HANDLE")] [In] int hFont);

		// Token: 0x06000061 RID: 97
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReleaseHfont([ComAliasName("stdole.OLE_HANDLE")] [In] int hFont);

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000062 RID: 98
		// (remove) Token: 0x06000063 RID: 99
		public virtual extern event FontEvents_FontChangedEventHandler FontChanged;
	}
}
