using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001ED RID: 493
	[Guid("000C03E4-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PickerResult : _IMsoDispObj
	{
		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x0600113D RID: 4413
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x0600113E RID: 4414
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x0600113F RID: 4415
		[DispId(1)]
		string Id { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001140 RID: 4416
		// (set) Token: 0x06001141 RID: 4417
		[DispId(2)]
		string DisplayName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001142 RID: 4418
		// (set) Token: 0x06001143 RID: 4419
		[DispId(3)]
		string Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001144 RID: 4420
		// (set) Token: 0x06001145 RID: 4421
		[DispId(4)]
		string SIPId { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06001146 RID: 4422
		// (set) Token: 0x06001147 RID: 4423
		[DispId(5)]
		object ItemData { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06001148 RID: 4424
		// (set) Token: 0x06001149 RID: 4425
		[DispId(6)]
		object SubItems { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600114A RID: 4426
		[DispId(7)]
		object DuplicateResults { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600114B RID: 4427
		// (set) Token: 0x0600114C RID: 4428
		[DispId(8)]
		PickerFields Fields { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
