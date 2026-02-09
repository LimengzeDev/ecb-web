using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000012 RID: 18
	[DefaultMember("Handle")]
	[InterfaceType(2)]
	[Guid("7BF80981-BF32-101A-8BBB-00AA00300CAB")]
	[ComConversionLoss]
	[ComImport]
	public interface IPictureDisp
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600007E RID: 126
		[DispId(0)]
		[ComAliasName("stdole.OLE_HANDLE")]
		[IndexerName("Handle")]
		int Handle { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600007F RID: 127
		// (set) Token: 0x06000080 RID: 128
		[DispId(2)]
		[ComAliasName("stdole.OLE_HANDLE")]
		int hPal { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000081 RID: 129
		[DispId(3)]
		short Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000082 RID: 130
		[DispId(4)]
		[ComAliasName("stdole.OLE_XSIZE_HIMETRIC")]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000083 RID: 131
		[DispId(5)]
		[ComAliasName("stdole.OLE_YSIZE_HIMETRIC")]
		int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000084 RID: 132
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Render(int hdc, int x, int y, int cx, int cy, [ComAliasName("stdole.OLE_XPOS_HIMETRIC")] int xSrc, [ComAliasName("stdole.OLE_YPOS_HIMETRIC")] int ySrc, [ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] int cxSrc, [ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] int cySrc, IntPtr prcWBounds);
	}
}
