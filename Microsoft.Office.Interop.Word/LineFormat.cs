using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000175 RID: 373
	[TypeLibType(4288)]
	[Guid("000209CA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LineFormat
	{
		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x060012D4 RID: 4820
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x060012D5 RID: 4821
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x060012D6 RID: 4822
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x060012D7 RID: 4823
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060012D8 RID: 4824
		// (set) Token: 0x060012D9 RID: 4825
		[DispId(101)]
		MsoArrowheadLength BeginArrowheadLength { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060012DA RID: 4826
		// (set) Token: 0x060012DB RID: 4827
		[DispId(102)]
		MsoArrowheadStyle BeginArrowheadStyle { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060012DC RID: 4828
		// (set) Token: 0x060012DD RID: 4829
		[DispId(103)]
		MsoArrowheadWidth BeginArrowheadWidth { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060012DE RID: 4830
		// (set) Token: 0x060012DF RID: 4831
		[DispId(104)]
		MsoLineDashStyle DashStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060012E0 RID: 4832
		// (set) Token: 0x060012E1 RID: 4833
		[DispId(105)]
		MsoArrowheadLength EndArrowheadLength { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060012E2 RID: 4834
		// (set) Token: 0x060012E3 RID: 4835
		[DispId(106)]
		MsoArrowheadStyle EndArrowheadStyle { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060012E4 RID: 4836
		// (set) Token: 0x060012E5 RID: 4837
		[DispId(107)]
		MsoArrowheadWidth EndArrowheadWidth { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060012E6 RID: 4838
		[DispId(108)]
		ColorFormat ForeColor { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060012E7 RID: 4839
		// (set) Token: 0x060012E8 RID: 4840
		[DispId(109)]
		MsoPatternType Pattern { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060012E9 RID: 4841
		// (set) Token: 0x060012EA RID: 4842
		[DispId(110)]
		MsoLineStyle Style { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x060012EB RID: 4843
		// (set) Token: 0x060012EC RID: 4844
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x060012ED RID: 4845
		// (set) Token: 0x060012EE RID: 4846
		[DispId(112)]
		MsoTriState Visible { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x060012EF RID: 4847
		// (set) Token: 0x060012F0 RID: 4848
		[DispId(113)]
		float Weight { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060012F1 RID: 4849
		// (set) Token: 0x060012F2 RID: 4850
		[DispId(114)]
		MsoTriState InsetPen { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
