using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010B RID: 267
	[TypeLibType(4288)]
	[Guid("0002092A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Frame
	{
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600098B RID: 2443
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600098C RID: 2444
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600098D RID: 2445
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600098E RID: 2446
		// (set) Token: 0x0600098F RID: 2447
		[DispId(1)]
		WdFrameSizeRule HeightRule { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000990 RID: 2448
		// (set) Token: 0x06000991 RID: 2449
		[DispId(2)]
		WdFrameSizeRule WidthRule { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000992 RID: 2450
		// (set) Token: 0x06000993 RID: 2451
		[DispId(3)]
		float HorizontalDistanceFromText { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000994 RID: 2452
		// (set) Token: 0x06000995 RID: 2453
		[DispId(4)]
		float Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000996 RID: 2454
		// (set) Token: 0x06000997 RID: 2455
		[DispId(5)]
		float HorizontalPosition { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000998 RID: 2456
		// (set) Token: 0x06000999 RID: 2457
		[DispId(6)]
		bool LockAnchor { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600099A RID: 2458
		// (set) Token: 0x0600099B RID: 2459
		[DispId(7)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x0600099C RID: 2460
		// (set) Token: 0x0600099D RID: 2461
		[DispId(8)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600099E RID: 2462
		// (set) Token: 0x0600099F RID: 2463
		[DispId(9)]
		float VerticalDistanceFromText { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060009A0 RID: 2464
		// (set) Token: 0x060009A1 RID: 2465
		[DispId(10)]
		float VerticalPosition { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060009A2 RID: 2466
		// (set) Token: 0x060009A3 RID: 2467
		[DispId(11)]
		float Width { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060009A4 RID: 2468
		// (set) Token: 0x060009A5 RID: 2469
		[DispId(12)]
		bool TextWrap { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060009A6 RID: 2470
		[DispId(13)]
		Shading Shading { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060009A7 RID: 2471
		// (set) Token: 0x060009A8 RID: 2472
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060009A9 RID: 2473
		[DispId(15)]
		Range Range { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060009AA RID: 2474
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060009AB RID: 2475
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060009AC RID: 2476
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x060009AD RID: 2477
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();
	}
}
