using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000010 RID: 16
	[ComConversionLoss]
	[TypeLibType(16)]
	[Guid("7BF80980-BF32-101A-8BBB-00AA00300CAB")]
	[InterfaceType(1)]
	[ComImport]
	public interface IPicture
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000068 RID: 104
		[DispId(1610678272)]
		[ComAliasName("stdole.OLE_HANDLE")]
		int Handle { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_HANDLE")] get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000069 RID: 105
		// (set) Token: 0x0600006E RID: 110
		[DispId(1610678273)]
		[ComAliasName("stdole.OLE_HANDLE")]
		int hPal { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_HANDLE")] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.OLE_HANDLE")] [param: In] set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600006A RID: 106
		[DispId(1610678274)]
		short Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006B RID: 107
		[DispId(1610678275)]
		[ComAliasName("stdole.OLE_XSIZE_HIMETRIC")]
		int Width { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600006C RID: 108
		[DispId(1610678276)]
		[ComAliasName("stdole.OLE_YSIZE_HIMETRIC")]
		int Height { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] get; }

		// Token: 0x0600006D RID: 109
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Render([In] int hdc, [In] int x, [In] int y, [In] int cx, [In] int cy, [ComAliasName("stdole.OLE_XPOS_HIMETRIC")] [In] int xSrc, [ComAliasName("stdole.OLE_YPOS_HIMETRIC")] [In] int ySrc, [ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] [In] int cxSrc, [ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] [In] int cySrc, [In] IntPtr prcWBounds);

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600006F RID: 111
		[DispId(1610678279)]
		int CurDC { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000070 RID: 112
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectPicture([In] int hdcIn, out int phdcOut, [ComAliasName("stdole.OLE_HANDLE")] out int phbmpOut);

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000071 RID: 113
		// (set) Token: 0x06000072 RID: 114
		[DispId(1610678281)]
		bool KeepOriginalFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000073 RID: 115
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PictureChanged();

		// Token: 0x06000074 RID: 116
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsFile([In] IntPtr pstm, [In] bool fSaveMemCopy, out int pcbSize);

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000075 RID: 117
		[DispId(1610678285)]
		int Attributes { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000076 RID: 118
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHdc([ComAliasName("stdole.OLE_HANDLE")] [In] int hdc);
	}
}
