using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005D RID: 93
	[Guid("000C0317-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface LineFormat : _IMsoDispObj
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060002BF RID: 703
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060002C0 RID: 704
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060002C1 RID: 705
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060002C2 RID: 706
		// (set) Token: 0x060002C3 RID: 707
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060002C4 RID: 708
		// (set) Token: 0x060002C5 RID: 709
		[DispId(101)]
		MsoArrowheadLength BeginArrowheadLength { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060002C6 RID: 710
		// (set) Token: 0x060002C7 RID: 711
		[DispId(102)]
		MsoArrowheadStyle BeginArrowheadStyle { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060002C8 RID: 712
		// (set) Token: 0x060002C9 RID: 713
		[DispId(103)]
		MsoArrowheadWidth BeginArrowheadWidth { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060002CA RID: 714
		// (set) Token: 0x060002CB RID: 715
		[DispId(104)]
		MsoLineDashStyle DashStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060002CC RID: 716
		// (set) Token: 0x060002CD RID: 717
		[DispId(105)]
		MsoArrowheadLength EndArrowheadLength { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060002CE RID: 718
		// (set) Token: 0x060002CF RID: 719
		[DispId(106)]
		MsoArrowheadStyle EndArrowheadStyle { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060002D0 RID: 720
		// (set) Token: 0x060002D1 RID: 721
		[DispId(107)]
		MsoArrowheadWidth EndArrowheadWidth { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060002D2 RID: 722
		// (set) Token: 0x060002D3 RID: 723
		[DispId(108)]
		ColorFormat ForeColor { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060002D4 RID: 724
		// (set) Token: 0x060002D5 RID: 725
		[DispId(109)]
		MsoPatternType Pattern { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060002D6 RID: 726
		// (set) Token: 0x060002D7 RID: 727
		[DispId(110)]
		MsoLineStyle Style { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060002D8 RID: 728
		// (set) Token: 0x060002D9 RID: 729
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060002DA RID: 730
		// (set) Token: 0x060002DB RID: 731
		[DispId(112)]
		MsoTriState Visible { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060002DC RID: 732
		// (set) Token: 0x060002DD RID: 733
		[DispId(113)]
		float Weight { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060002DE RID: 734
		// (set) Token: 0x060002DF RID: 735
		[DispId(114)]
		MsoTriState InsetPen { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
