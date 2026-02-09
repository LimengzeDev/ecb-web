using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FD RID: 253
	[Guid("0002093A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Shading
	{
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060008A2 RID: 2210
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060008A3 RID: 2211
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060008A4 RID: 2212
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060008A5 RID: 2213
		// (set) Token: 0x060008A6 RID: 2214
		[DispId(1)]
		WdColorIndex ForegroundPatternColorIndex { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060008A7 RID: 2215
		// (set) Token: 0x060008A8 RID: 2216
		[DispId(2)]
		WdColorIndex BackgroundPatternColorIndex { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060008A9 RID: 2217
		// (set) Token: 0x060008AA RID: 2218
		[DispId(3)]
		WdTextureIndex Texture { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060008AB RID: 2219
		// (set) Token: 0x060008AC RID: 2220
		[DispId(4)]
		WdColor ForegroundPatternColor { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060008AD RID: 2221
		// (set) Token: 0x060008AE RID: 2222
		[DispId(5)]
		WdColor BackgroundPatternColor { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
