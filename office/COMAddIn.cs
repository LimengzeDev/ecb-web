using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000087 RID: 135
	[TypeLibType(4288)]
	[DefaultMember("Description")]
	[Guid("000C033A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface COMAddIn : _IMsoDispObj
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000568 RID: 1384
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000569 RID: 1385
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600056A RID: 1386
		// (set) Token: 0x0600056B RID: 1387
		[DispId(0)]
		[IndexerName("Description")]
		string Description { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600056C RID: 1388
		[DispId(3)]
		string ProgId { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600056D RID: 1389
		[DispId(4)]
		string Guid { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600056E RID: 1390
		// (set) Token: 0x0600056F RID: 1391
		[DispId(6)]
		bool Connect { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000570 RID: 1392
		// (set) Token: 0x06000571 RID: 1393
		[DispId(7)]
		object Object { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000572 RID: 1394
		[DispId(8)]
		object Parent { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
