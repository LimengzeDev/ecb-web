using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CB RID: 203
	[Guid("00020969-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface RoutingSlip
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060002CD RID: 717
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060002CE RID: 718
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060002CF RID: 719
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060002D0 RID: 720
		// (set) Token: 0x060002D1 RID: 721
		[DispId(1)]
		string Subject { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060002D2 RID: 722
		// (set) Token: 0x060002D3 RID: 723
		[DispId(2)]
		string Message { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060002D4 RID: 724
		// (set) Token: 0x060002D5 RID: 725
		[DispId(3)]
		WdRoutingSlipDelivery Delivery { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060002D6 RID: 726
		// (set) Token: 0x060002D7 RID: 727
		[DispId(4)]
		bool TrackStatus { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060002D8 RID: 728
		// (set) Token: 0x060002D9 RID: 729
		[DispId(5)]
		WdProtectionType Protect { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060002DA RID: 730
		// (set) Token: 0x060002DB RID: 731
		[DispId(6)]
		bool ReturnWhenDone { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060002DC RID: 732
		[DispId(7)]
		WdRoutingSlipStatus Status { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060002DD RID: 733
		[DispId(9)]
		object Recipients { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060002DE RID: 734
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x060002DF RID: 735
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddRecipient([MarshalAs(UnmanagedType.BStr)] [In] string Recipient);
	}
}
