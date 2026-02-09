using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012F RID: 303
	[TypeLibType(4288)]
	[Guid("00020979-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface CaptionLabel
	{
		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06000CC3 RID: 3267
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06000CC4 RID: 3268
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06000CC5 RID: 3269
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06000CC6 RID: 3270
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06000CC7 RID: 3271
		[DispId(1)]
		bool BuiltIn { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06000CC8 RID: 3272
		[DispId(2)]
		WdCaptionLabelID ID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06000CC9 RID: 3273
		// (set) Token: 0x06000CCA RID: 3274
		[DispId(3)]
		bool IncludeChapterNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06000CCB RID: 3275
		// (set) Token: 0x06000CCC RID: 3276
		[DispId(4)]
		WdCaptionNumberStyle NumberStyle { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06000CCD RID: 3277
		// (set) Token: 0x06000CCE RID: 3278
		[DispId(5)]
		int ChapterStyleLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06000CCF RID: 3279
		// (set) Token: 0x06000CD0 RID: 3280
		[DispId(6)]
		WdSeparatorType Separator { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06000CD1 RID: 3281
		// (set) Token: 0x06000CD2 RID: 3282
		[DispId(7)]
		WdCaptionPosition Position { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000CD3 RID: 3283
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
