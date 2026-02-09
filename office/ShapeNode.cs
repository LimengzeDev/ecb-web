using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005E RID: 94
	[TypeLibType(4304)]
	[Guid("000C0318-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNode : _IMsoDispObj
	{
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060002E0 RID: 736
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060002E1 RID: 737
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060002E2 RID: 738
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060002E3 RID: 739
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060002E4 RID: 740
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060002E5 RID: 741
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
