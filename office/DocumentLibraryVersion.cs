using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F9 RID: 249
	[DefaultMember("Modified")]
	[Guid("000C0387-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DocumentLibraryVersion : _IMsoDispObj
	{
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060008F6 RID: 2294
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060008F7 RID: 2295
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060008F8 RID: 2296
		[DispId(0)]
		[IndexerName("Modified")]
		object Modified { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060008F9 RID: 2297
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060008FA RID: 2298
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060008FB RID: 2299
		[DispId(3)]
		string ModifiedBy { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060008FC RID: 2300
		[DispId(4)]
		string Comments { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060008FD RID: 2301
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060008FE RID: 2302
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Open();

		// Token: 0x060008FF RID: 2303
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Restore();
	}
}
