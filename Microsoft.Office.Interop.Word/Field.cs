using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000106 RID: 262
	[Guid("0002092F-0000-0000-C000-000000000046")]
	[DefaultMember("Code")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Field
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600092C RID: 2348
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600092D RID: 2349
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600092E RID: 2350
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600092F RID: 2351
		// (set) Token: 0x06000930 RID: 2352
		[DispId(0)]
		[IndexerName("Code")]
		Range Code { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000931 RID: 2353
		[DispId(1)]
		WdFieldType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000932 RID: 2354
		// (set) Token: 0x06000933 RID: 2355
		[DispId(2)]
		bool Locked { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000934 RID: 2356
		[DispId(3)]
		WdFieldKind Kind { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000935 RID: 2357
		// (set) Token: 0x06000936 RID: 2358
		[DispId(4)]
		Range Result { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000937 RID: 2359
		// (set) Token: 0x06000938 RID: 2360
		[DispId(5)]
		string Data { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000939 RID: 2361
		[DispId(6)]
		Field Next { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600093A RID: 2362
		[DispId(7)]
		Field Previous { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600093B RID: 2363
		[DispId(8)]
		int Index { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600093C RID: 2364
		// (set) Token: 0x0600093D RID: 2365
		[DispId(9)]
		bool ShowCodes { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600093E RID: 2366
		[DispId(10)]
		LinkFormat LinkFormat { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600093F RID: 2367
		[DispId(11)]
		OLEFormat OLEFormat { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000940 RID: 2368
		[DispId(12)]
		InlineShape InlineShape { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000941 RID: 2369
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000942 RID: 2370
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Update();

		// Token: 0x06000943 RID: 2371
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x06000944 RID: 2372
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSource();

		// Token: 0x06000945 RID: 2373
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoClick();

		// Token: 0x06000946 RID: 2374
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000947 RID: 2375
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000948 RID: 2376
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
