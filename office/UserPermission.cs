using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FC RID: 252
	[TypeLibType(4288)]
	[DefaultMember("UserId")]
	[Guid("000C0375-0000-0000-C000-000000000046")]
	[ComImport]
	public interface UserPermission : _IMsoDispObj
	{
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000907 RID: 2311
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000908 RID: 2312
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000909 RID: 2313
		[DispId(0)]
		[IndexerName("UserId")]
		string UserId { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600090A RID: 2314
		// (set) Token: 0x0600090B RID: 2315
		[DispId(1)]
		int Permission { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600090C RID: 2316
		// (set) Token: 0x0600090D RID: 2317
		[DispId(2)]
		object ExpirationDate { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600090E RID: 2318
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600090F RID: 2319
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();
	}
}
