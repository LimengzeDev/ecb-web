using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000179 RID: 377
	[TypeLibType(4112)]
	[Guid("000208C9-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ITickLabels
	{
		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06001A54 RID: 6740
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06001A55 RID: 6741
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06001A56 RID: 6742
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001A57 RID: 6743
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06001A58 RID: 6744
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06001A59 RID: 6745
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06001A5A RID: 6746
		// (set) Token: 0x06001A5B RID: 6747
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06001A5C RID: 6748
		// (set) Token: 0x06001A5D RID: 6749
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06001A5E RID: 6750
		// (set) Token: 0x06001A5F RID: 6751
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06001A60 RID: 6752
		// (set) Token: 0x06001A61 RID: 6753
		[DispId(134)]
		XlTickLabelOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001A62 RID: 6754
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06001A63 RID: 6755
		// (set) Token: 0x06001A64 RID: 6756
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06001A65 RID: 6757
		// (set) Token: 0x06001A66 RID: 6758
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06001A67 RID: 6759
		[DispId(1890)]
		int Depth { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06001A68 RID: 6760
		// (set) Token: 0x06001A69 RID: 6761
		[DispId(254)]
		int Offset { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06001A6A RID: 6762
		// (set) Token: 0x06001A6B RID: 6763
		[DispId(453)]
		int Alignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
