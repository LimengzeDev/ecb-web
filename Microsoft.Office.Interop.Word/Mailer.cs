using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016B RID: 363
	[TypeLibType(4288)]
	[Guid("000209BD-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Mailer
	{
		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06001240 RID: 4672
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06001241 RID: 4673
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06001242 RID: 4674
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06001243 RID: 4675
		// (set) Token: 0x06001244 RID: 4676
		[DispId(100)]
		object BCCRecipients { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001245 RID: 4677
		// (set) Token: 0x06001246 RID: 4678
		[DispId(101)]
		object CCRecipients { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06001247 RID: 4679
		// (set) Token: 0x06001248 RID: 4680
		[DispId(102)]
		object Recipients { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06001249 RID: 4681
		// (set) Token: 0x0600124A RID: 4682
		[DispId(103)]
		object Enclosures { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600124B RID: 4683
		[DispId(104)]
		string Sender { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600124C RID: 4684
		[DispId(105)]
		DateTime SendDateTime { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x0600124D RID: 4685
		[DispId(106)]
		bool Received { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x0600124E RID: 4686
		// (set) Token: 0x0600124F RID: 4687
		[DispId(107)]
		string Subject { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
