using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001CA RID: 458
	[TypeLibType(4288)]
	[Guid("000C03BB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TabStop2 : _IMsoDispObj
	{
		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001099 RID: 4249
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x0600109A RID: 4250
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x0600109B RID: 4251
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600109C RID: 4252
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x0600109D RID: 4253
		// (set) Token: 0x0600109E RID: 4254
		[DispId(3)]
		float Position { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x0600109F RID: 4255
		// (set) Token: 0x060010A0 RID: 4256
		[DispId(4)]
		MsoTabStopType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
