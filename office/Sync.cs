using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F8 RID: 248
	[DefaultMember("Status")]
	[Guid("000C0386-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Sync : _IMsoDispObj
	{
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060008EA RID: 2282
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060008EB RID: 2283
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060008EC RID: 2284
		[DispId(0)]
		[IndexerName("Status")]
		MsoSyncStatusType Status { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060008ED RID: 2285
		[DispId(1)]
		string WorkspaceLastChangedBy { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060008EE RID: 2286
		[DispId(2)]
		object LastSyncTime { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060008EF RID: 2287
		[DispId(4)]
		MsoSyncErrorType ErrorType { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008F0 RID: 2288
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetUpdate();

		// Token: 0x060008F1 RID: 2289
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PutUpdate();

		// Token: 0x060008F2 RID: 2290
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenVersion([In] MsoSyncVersionType SyncVersionType);

		// Token: 0x060008F3 RID: 2291
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResolveConflict([In] MsoSyncConflictResolutionType SyncConflictResolution);

		// Token: 0x060008F4 RID: 2292
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unsuspend();

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060008F5 RID: 2293
		[DispId(14)]
		object Parent { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
