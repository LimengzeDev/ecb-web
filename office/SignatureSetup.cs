using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000117 RID: 279
	[Guid("000CD6A1-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SignatureSetup : _IMsoDispObj
	{
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000993 RID: 2451
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000994 RID: 2452
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000995 RID: 2453
		[DispId(1)]
		bool ReadOnly { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000996 RID: 2454
		[DispId(2)]
		string Id { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000997 RID: 2455
		[DispId(3)]
		string SignatureProvider { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000998 RID: 2456
		// (set) Token: 0x06000999 RID: 2457
		[DispId(4)]
		string SuggestedSigner { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600099A RID: 2458
		// (set) Token: 0x0600099B RID: 2459
		[DispId(5)]
		string SuggestedSignerLine2 { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600099C RID: 2460
		// (set) Token: 0x0600099D RID: 2461
		[DispId(6)]
		string SuggestedSignerEmail { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600099E RID: 2462
		// (set) Token: 0x0600099F RID: 2463
		[DispId(7)]
		string SigningInstructions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060009A0 RID: 2464
		// (set) Token: 0x060009A1 RID: 2465
		[DispId(8)]
		bool AllowComments { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060009A2 RID: 2466
		// (set) Token: 0x060009A3 RID: 2467
		[DispId(9)]
		bool ShowSignDate { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060009A4 RID: 2468
		// (set) Token: 0x060009A5 RID: 2469
		[DispId(10)]
		string AdditionalXml { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
