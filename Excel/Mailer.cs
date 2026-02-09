using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200022E RID: 558
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("000208D1-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Mailer
	{
		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x0600305B RID: 12379
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x0600305C RID: 12380
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x0600305D RID: 12381
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x0600305E RID: 12382
		// (set) Token: 0x0600305F RID: 12383
		[DispId(983)]
		object BCCRecipients { [DispId(983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x06003060 RID: 12384
		// (set) Token: 0x06003061 RID: 12385
		[DispId(982)]
		object CCRecipients { [DispId(982)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(982)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x06003062 RID: 12386
		// (set) Token: 0x06003063 RID: 12387
		[DispId(984)]
		object Enclosures { [DispId(984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x06003064 RID: 12388
		[DispId(986)]
		bool Received { [DispId(986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x06003065 RID: 12389
		[DispId(987)]
		DateTime SendDateTime { [DispId(987)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x06003066 RID: 12390
		[DispId(988)]
		string Sender { [DispId(988)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x06003067 RID: 12391
		// (set) Token: 0x06003068 RID: 12392
		[DispId(953)]
		string Subject { [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x06003069 RID: 12393
		// (set) Token: 0x0600306A RID: 12394
		[DispId(981)]
		object ToRecipients { [DispId(981)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(981)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x0600306B RID: 12395
		// (set) Token: 0x0600306C RID: 12396
		[DispId(974)]
		object WhichAddress { [DispId(974)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(974)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
