using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000006 RID: 6
	[TypeLibType(4288)]
	[Guid("000C0318-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNode : _IMsoDispObj
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000047 RID: 71
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000048 RID: 72
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000049 RID: 73
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600004A RID: 74
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600004B RID: 75
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600004C RID: 76
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
