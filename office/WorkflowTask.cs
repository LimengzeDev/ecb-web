using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200010B RID: 267
	[TypeLibType(4288)]
	[Guid("000CD900-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WorkflowTask : _IMsoDispObj
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000972 RID: 2418
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000973 RID: 2419
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000974 RID: 2420
		[DispId(1)]
		string Id { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000975 RID: 2421
		[DispId(2)]
		string ListID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000976 RID: 2422
		[DispId(3)]
		string WorkflowID { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000977 RID: 2423
		[DispId(4)]
		string Name { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000978 RID: 2424
		[DispId(5)]
		string Description { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000979 RID: 2425
		[DispId(6)]
		string AssignedTo { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600097A RID: 2426
		[DispId(7)]
		string CreatedBy { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x0600097B RID: 2427
		[DispId(8)]
		DateTime DueDate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600097C RID: 2428
		[DispId(9)]
		DateTime CreatedDate { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600097D RID: 2429
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();
	}
}
