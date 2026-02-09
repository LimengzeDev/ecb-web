using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000013 RID: 19
	[TypeLibType(2)]
	[ComConversionLoss]
	[Guid("0BE35204-8F91-11CE-9DE3-00AA004BB851")]
	[DefaultMember("Handle")]
	[ClassInterface(0)]
	[ComImport]
	public class StdPictureClass : Picture, StdPicture, IPicture
	{
		// Token: 0x06000085 RID: 133
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern StdPictureClass();

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000086 RID: 134
		[ComAliasName("stdole.OLE_HANDLE")]
		[DispId(0)]
		[IndexerName("Handle")]
		public virtual extern int Handle { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000087 RID: 135
		// (set) Token: 0x06000088 RID: 136
		[DispId(2)]
		[ComAliasName("stdole.OLE_HANDLE")]
		public virtual extern int hPal { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000089 RID: 137
		[DispId(3)]
		public virtual extern short Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600008A RID: 138
		[DispId(4)]
		[ComAliasName("stdole.OLE_XSIZE_HIMETRIC")]
		public virtual extern int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008B RID: 139
		[DispId(5)]
		[ComAliasName("stdole.OLE_YSIZE_HIMETRIC")]
		public virtual extern int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600008C RID: 140
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void Render(int hdc, int x, int y, int cx, int cy, [ComAliasName("stdole.OLE_XPOS_HIMETRIC")] int xSrc, [ComAliasName("stdole.OLE_YPOS_HIMETRIC")] int ySrc, [ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] int cxSrc, [ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] int cySrc, IntPtr prcWBounds);

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008D RID: 141
		[ComAliasName("stdole.OLE_HANDLE")]
		public virtual extern int IPicture_Handle { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_HANDLE")] get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008E RID: 142
		// (set) Token: 0x06000093 RID: 147
		[ComAliasName("stdole.OLE_HANDLE")]
		public virtual extern int IPicture_hPal { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_HANDLE")] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.OLE_HANDLE")] [param: In] set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008F RID: 143
		public virtual extern short IPicture_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144
		[ComAliasName("stdole.OLE_XSIZE_HIMETRIC")]
		public virtual extern int IPicture_Width { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000091 RID: 145
		[ComAliasName("stdole.OLE_YSIZE_HIMETRIC")]
		public virtual extern int IPicture_Height { [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] get; }

		// Token: 0x06000092 RID: 146
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IPicture_Render([In] int hdc, [In] int x, [In] int y, [In] int cx, [In] int cy, [ComAliasName("stdole.OLE_XPOS_HIMETRIC")] [In] int xSrc, [ComAliasName("stdole.OLE_YPOS_HIMETRIC")] [In] int ySrc, [ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] [In] int cxSrc, [ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] [In] int cySrc, [In] IntPtr prcWBounds);

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148
		public virtual extern int CurDC { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000095 RID: 149
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SelectPicture([In] int hdcIn, out int phdcOut, [ComAliasName("stdole.OLE_HANDLE")] out int phbmpOut);

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000096 RID: 150
		// (set) Token: 0x06000097 RID: 151
		public virtual extern bool KeepOriginalFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000098 RID: 152
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PictureChanged();

		// Token: 0x06000099 RID: 153
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAsFile([In] IntPtr pstm, [In] bool fSaveMemCopy, out int pcbSize);

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009A RID: 154
		public virtual extern int Attributes { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600009B RID: 155
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetHdc([ComAliasName("stdole.OLE_HANDLE")] [In] int hdc);
	}
}
