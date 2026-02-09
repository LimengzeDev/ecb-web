using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001CD RID: 461
	[Guid("00024401-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface HPageBreak
	{
		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x0600212B RID: 8491
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x0600212C RID: 8492
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x0600212D RID: 8493
		[DispId(150)]
		Worksheet Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600212E RID: 8494
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600212F RID: 8495
		[DispId(1420)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06002130 RID: 8496
		// (set) Token: 0x06002131 RID: 8497
		[DispId(108)]
		XlPageBreak Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06002132 RID: 8498
		[DispId(1422)]
		XlPageBreakExtent Extent { [DispId(1422)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06002133 RID: 8499
		// (set) Token: 0x06002134 RID: 8500
		[DispId(1397)]
		Range Location { [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
