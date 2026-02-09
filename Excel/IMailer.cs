using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000145 RID: 325
	[Guid("000208D1-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMailer
	{
		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06001648 RID: 5704
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001649 RID: 5705
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x0600164A RID: 5706
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x0600164B RID: 5707
		// (set) Token: 0x0600164C RID: 5708
		[DispId(983)]
		object BCCRecipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x0600164D RID: 5709
		// (set) Token: 0x0600164E RID: 5710
		[DispId(982)]
		object CCRecipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x0600164F RID: 5711
		// (set) Token: 0x06001650 RID: 5712
		[DispId(984)]
		object Enclosures { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06001651 RID: 5713
		[DispId(986)]
		bool Received { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06001652 RID: 5714
		[DispId(987)]
		DateTime SendDateTime { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06001653 RID: 5715
		[DispId(988)]
		string Sender { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06001654 RID: 5716
		// (set) Token: 0x06001655 RID: 5717
		[DispId(953)]
		string Subject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06001656 RID: 5718
		// (set) Token: 0x06001657 RID: 5719
		[DispId(981)]
		object ToRecipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06001658 RID: 5720
		// (set) Token: 0x06001659 RID: 5721
		[DispId(974)]
		object WhichAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
