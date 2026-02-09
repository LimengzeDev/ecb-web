using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001E5 RID: 485
	[TypeLibType(4288)]
	[Guid("000C03CC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SmartArtQuickStyle : _IMsoDispObj
	{
		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001113 RID: 4371
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001114 RID: 4372
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001115 RID: 4373
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001116 RID: 4374
		[DispId(2)]
		string Id { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001117 RID: 4375
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001118 RID: 4376
		[DispId(4)]
		string Description { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001119 RID: 4377
		[DispId(5)]
		string Category { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
