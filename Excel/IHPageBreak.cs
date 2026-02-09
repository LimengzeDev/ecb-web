using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E0 RID: 224
	[TypeLibType(4112)]
	[Guid("00024401-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHPageBreak
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600057A RID: 1402
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600057B RID: 1403
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600057C RID: 1404
		[DispId(150)]
		Worksheet Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600057D RID: 1405
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600057E RID: 1406
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600057F RID: 1407
		// (set) Token: 0x06000580 RID: 1408
		[DispId(108)]
		XlPageBreak Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000581 RID: 1409
		[DispId(1422)]
		XlPageBreakExtent Extent { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000582 RID: 1410
		// (set) Token: 0x06000583 RID: 1411
		[DispId(1397)]
		Range Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
