using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000011 RID: 17
	[DefaultMember("Handle")]
	[TypeLibType(4096)]
	[Guid("7BF80981-BF32-101A-8BBB-00AA00300CAB")]
	[InterfaceType(2)]
	[ComConversionLoss]
	[ComImport]
	public interface Picture
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000077 RID: 119
		[DispId(0)]
		[ComAliasName("stdole.OLE_HANDLE")]
		[IndexerName("Handle")]
		int Handle { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000078 RID: 120
		// (set) Token: 0x06000079 RID: 121
		[ComAliasName("stdole.OLE_HANDLE")]
		[DispId(2)]
		int hPal { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007A RID: 122
		[DispId(3)]
		short Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007B RID: 123
		[ComAliasName("stdole.OLE_XSIZE_HIMETRIC")]
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600007C RID: 124
		[DispId(5)]
		[ComAliasName("stdole.OLE_YSIZE_HIMETRIC")]
		int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600007D RID: 125
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Render(int hdc, int x, int y, int cx, int cy, [ComAliasName("stdole.OLE_XPOS_HIMETRIC")] int xSrc, [ComAliasName("stdole.OLE_YPOS_HIMETRIC")] int ySrc, [ComAliasName("stdole.OLE_XSIZE_HIMETRIC")] int cxSrc, [ComAliasName("stdole.OLE_YSIZE_HIMETRIC")] int cySrc, IntPtr prcWBounds);
	}
}
