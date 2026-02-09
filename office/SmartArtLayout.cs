using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001E3 RID: 483
	[Guid("000C03CA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartArtLayout : _IMsoDispObj
	{
		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001106 RID: 4358
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001107 RID: 4359
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001108 RID: 4360
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001109 RID: 4361
		[DispId(2)]
		string Id { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600110A RID: 4362
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600110B RID: 4363
		[DispId(4)]
		string Description { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600110C RID: 4364
		[DispId(5)]
		string Category { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
