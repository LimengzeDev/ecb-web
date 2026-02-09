using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FC RID: 252
	[DefaultMember("Visible")]
	[Guid("0002093B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Border
	{
		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000890 RID: 2192
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000891 RID: 2193
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000892 RID: 2194
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000893 RID: 2195
		// (set) Token: 0x06000894 RID: 2196
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000895 RID: 2197
		// (set) Token: 0x06000896 RID: 2198
		[DispId(1)]
		WdColorIndex ColorIndex { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000897 RID: 2199
		[DispId(2)]
		bool Inside { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000898 RID: 2200
		// (set) Token: 0x06000899 RID: 2201
		[DispId(3)]
		WdLineStyle LineStyle { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600089A RID: 2202
		// (set) Token: 0x0600089B RID: 2203
		[DispId(4)]
		WdLineWidth LineWidth { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x0600089C RID: 2204
		// (set) Token: 0x0600089D RID: 2205
		[DispId(5)]
		WdPageBorderArt ArtStyle { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600089E RID: 2206
		// (set) Token: 0x0600089F RID: 2207
		[DispId(6)]
		int ArtWidth { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060008A0 RID: 2208
		// (set) Token: 0x060008A1 RID: 2209
		[DispId(7)]
		WdColor Color { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
