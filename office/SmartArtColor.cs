using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001E7 RID: 487
	[Guid("000C03CE-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartArtColor : _IMsoDispObj
	{
		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06001120 RID: 4384
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06001121 RID: 4385
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001122 RID: 4386
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001123 RID: 4387
		[DispId(2)]
		string Id { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001124 RID: 4388
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001125 RID: 4389
		[DispId(4)]
		string Description { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001126 RID: 4390
		[DispId(5)]
		string Category { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
