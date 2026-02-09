using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000009 RID: 9
	[Guid("BEF6E002-A874-101A-8BBA-00AA00300CAB")]
	[InterfaceType(1)]
	[TypeLibType(16)]
	[ComImport]
	public interface IFont
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5
		// (set) Token: 0x06000006 RID: 6
		[DispId(1610678272)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7
		// (set) Token: 0x06000008 RID: 8
		[DispId(1610678274)]
		decimal Size { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Currency)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Currency)] [param: In] set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9
		// (set) Token: 0x0600000A RID: 10
		[DispId(1610678276)]
		bool Bold { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11
		// (set) Token: 0x0600000C RID: 12
		[DispId(1610678278)]
		bool Italic { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000D RID: 13
		// (set) Token: 0x0600000E RID: 14
		[DispId(1610678280)]
		bool Underline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000F RID: 15
		// (set) Token: 0x06000010 RID: 16
		[DispId(1610678282)]
		bool Strikethrough { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000011 RID: 17
		// (set) Token: 0x06000012 RID: 18
		[DispId(1610678284)]
		short Weight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000013 RID: 19
		// (set) Token: 0x06000014 RID: 20
		[DispId(1610678286)]
		short Charset { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21
		[DispId(1610678288)]
		[ComAliasName("stdole.OLE_HANDLE")]
		int hFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_HANDLE")] get; }

		// Token: 0x06000016 RID: 22
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clone([MarshalAs(UnmanagedType.Interface)] out IFont ppfont);

		// Token: 0x06000017 RID: 23
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IsEqual([MarshalAs(UnmanagedType.Interface)] [In] IFont pfontOther);

		// Token: 0x06000018 RID: 24
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRatio([In] int cyLogical, [In] int cyHimetric);

		// Token: 0x06000019 RID: 25
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddRefHfont([ComAliasName("stdole.OLE_HANDLE")] [In] int hFont);

		// Token: 0x0600001A RID: 26
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReleaseHfont([ComAliasName("stdole.OLE_HANDLE")] [In] int hFont);
	}
}
