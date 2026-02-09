using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200017A RID: 378
	[TypeLibType(4112)]
	[Guid("000208CB-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPlotArea
	{
		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06001A6C RID: 6764
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06001A6D RID: 6765
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06001A6E RID: 6766
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06001A6F RID: 6767
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A70 RID: 6768
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06001A71 RID: 6769
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A72 RID: 6770
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06001A73 RID: 6771
		// (set) Token: 0x06001A74 RID: 6772
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06001A75 RID: 6773
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06001A76 RID: 6774
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06001A77 RID: 6775
		// (set) Token: 0x06001A78 RID: 6776
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06001A79 RID: 6777
		// (set) Token: 0x06001A7A RID: 6778
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06001A7B RID: 6779
		// (set) Token: 0x06001A7C RID: 6780
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06001A7D RID: 6781
		[DispId(1667)]
		double InsideLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06001A7E RID: 6782
		[DispId(1668)]
		double InsideTop { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06001A7F RID: 6783
		[DispId(1669)]
		double InsideWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06001A80 RID: 6784
		[DispId(1670)]
		double InsideHeight { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
