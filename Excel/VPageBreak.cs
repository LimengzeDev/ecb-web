using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001CC RID: 460
	[Guid("00024402-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface VPageBreak
	{
		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06002121 RID: 8481
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06002122 RID: 8482
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06002123 RID: 8483
		[DispId(150)]
		Worksheet Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002124 RID: 8484
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002125 RID: 8485
		[DispId(1420)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06002126 RID: 8486
		// (set) Token: 0x06002127 RID: 8487
		[DispId(108)]
		XlPageBreak Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06002128 RID: 8488
		[DispId(1422)]
		XlPageBreakExtent Extent { [DispId(1422)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06002129 RID: 8489
		// (set) Token: 0x0600212A RID: 8490
		[DispId(1397)]
		Range Location { [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
