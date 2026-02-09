using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010D RID: 269
	[Guid("00020928-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[ComImport]
	public interface FormField
	{
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060009B7 RID: 2487
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060009B8 RID: 2488
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060009B9 RID: 2489
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060009BA RID: 2490
		[DispId(0)]
		[IndexerName("Type")]
		WdFieldType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060009BB RID: 2491
		// (set) Token: 0x060009BC RID: 2492
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060009BD RID: 2493
		// (set) Token: 0x060009BE RID: 2494
		[DispId(3)]
		string EntryMacro { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060009BF RID: 2495
		// (set) Token: 0x060009C0 RID: 2496
		[DispId(4)]
		string ExitMacro { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060009C1 RID: 2497
		// (set) Token: 0x060009C2 RID: 2498
		[DispId(5)]
		bool OwnHelp { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060009C3 RID: 2499
		// (set) Token: 0x060009C4 RID: 2500
		[DispId(6)]
		bool OwnStatus { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060009C5 RID: 2501
		// (set) Token: 0x060009C6 RID: 2502
		[DispId(7)]
		string HelpText { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060009C7 RID: 2503
		// (set) Token: 0x060009C8 RID: 2504
		[DispId(8)]
		string StatusText { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060009C9 RID: 2505
		// (set) Token: 0x060009CA RID: 2506
		[DispId(9)]
		bool Enabled { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060009CB RID: 2507
		// (set) Token: 0x060009CC RID: 2508
		[DispId(10)]
		string Result { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060009CD RID: 2509
		[DispId(11)]
		TextInput TextInput { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060009CE RID: 2510
		[DispId(12)]
		CheckBox CheckBox { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060009CF RID: 2511
		[DispId(13)]
		DropDown DropDown { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060009D0 RID: 2512
		[DispId(14)]
		FormField Next { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060009D1 RID: 2513
		[DispId(15)]
		FormField Previous { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060009D2 RID: 2514
		// (set) Token: 0x060009D3 RID: 2515
		[DispId(16)]
		bool CalculateOnExit { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060009D4 RID: 2516
		[DispId(17)]
		Range Range { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060009D5 RID: 2517
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060009D6 RID: 2518
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x060009D7 RID: 2519
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x060009D8 RID: 2520
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
