using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000DF RID: 223
	[TypeLibType(4112)]
	[Guid("00024402-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IVPageBreak
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000570 RID: 1392
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000571 RID: 1393
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000572 RID: 1394
		[DispId(150)]
		Worksheet Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000573 RID: 1395
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000574 RID: 1396
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000575 RID: 1397
		// (set) Token: 0x06000576 RID: 1398
		[DispId(108)]
		XlPageBreak Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000577 RID: 1399
		[DispId(1422)]
		XlPageBreakExtent Extent { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000578 RID: 1400
		// (set) Token: 0x06000579 RID: 1401
		[DispId(1397)]
		Range Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
