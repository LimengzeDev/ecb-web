using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000139 RID: 313
	[TypeLibType(4112)]
	[Guid("000208AA-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRoutingSlip
	{
		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x0600146A RID: 5226
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x0600146B RID: 5227
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x0600146C RID: 5228
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x0600146D RID: 5229
		// (set) Token: 0x0600146E RID: 5230
		[DispId(955)]
		XlRoutingSlipDelivery Delivery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600146F RID: 5231
		// (set) Token: 0x06001470 RID: 5232
		[DispId(954)]
		object Message { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001471 RID: 5233
		// (set) Token: 0x06001472 RID: 5234
		[DispId(952)]
		object Recipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06001473 RID: 5235
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reset();

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001474 RID: 5236
		// (set) Token: 0x06001475 RID: 5237
		[DispId(956)]
		bool ReturnWhenDone { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001476 RID: 5238
		[DispId(958)]
		XlRoutingSlipStatus Status { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001477 RID: 5239
		// (set) Token: 0x06001478 RID: 5240
		[DispId(953)]
		object Subject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001479 RID: 5241
		// (set) Token: 0x0600147A RID: 5242
		[DispId(957)]
		bool TrackStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
