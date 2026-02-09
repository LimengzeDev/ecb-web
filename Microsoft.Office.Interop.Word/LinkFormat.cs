using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000103 RID: 259
	[TypeLibType(4288)]
	[Guid("00020931-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LinkFormat
	{
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060008FD RID: 2301
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060008FE RID: 2302
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060008FF RID: 2303
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000900 RID: 2304
		// (set) Token: 0x06000901 RID: 2305
		[DispId(1)]
		bool AutoUpdate { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000902 RID: 2306
		[DispId(4)]
		string SourceName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000903 RID: 2307
		[DispId(5)]
		string SourcePath { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000904 RID: 2308
		// (set) Token: 0x06000905 RID: 2309
		[DispId(13)]
		bool Locked { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000906 RID: 2310
		[DispId(16)]
		WdLinkType Type { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000907 RID: 2311
		// (set) Token: 0x06000908 RID: 2312
		[DispId(21)]
		string SourceFullName { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000909 RID: 2313
		// (set) Token: 0x0600090A RID: 2314
		[DispId(22)]
		bool SavePictureWithDocument { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600090B RID: 2315
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink();

		// Token: 0x0600090C RID: 2316
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}
