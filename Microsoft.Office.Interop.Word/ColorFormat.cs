using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000171 RID: 369
	[TypeLibType(4288)]
	[Guid("000209C6-0000-0000-C000-000000000046")]
	[DefaultMember("RGB")]
	[ComImport]
	public interface ColorFormat
	{
		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600128B RID: 4747
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600128C RID: 4748
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x0600128D RID: 4749
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x0600128E RID: 4750
		// (set) Token: 0x0600128F RID: 4751
		[DispId(0)]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001290 RID: 4752
		// (set) Token: 0x06001291 RID: 4753
		[DispId(100)]
		int SchemeColor { [TypeLibFunc(64)] [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001292 RID: 4754
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001293 RID: 4755
		// (set) Token: 0x06001294 RID: 4756
		[DispId(102)]
		string Name { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001295 RID: 4757
		// (set) Token: 0x06001296 RID: 4758
		[DispId(103)]
		float TintAndShade { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06001297 RID: 4759
		// (set) Token: 0x06001298 RID: 4760
		[DispId(104)]
		MsoTriState OverPrint { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06001299 RID: 4761
		// (set) Token: 0x0600129A RID: 4762
		[DispId(105)]
		float Ink { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600129B RID: 4763
		// (set) Token: 0x0600129C RID: 4764
		[DispId(106)]
		int Cyan { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600129D RID: 4765
		// (set) Token: 0x0600129E RID: 4766
		[DispId(107)]
		int Magenta { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x0600129F RID: 4767
		// (set) Token: 0x060012A0 RID: 4768
		[DispId(108)]
		int Yellow { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060012A1 RID: 4769
		// (set) Token: 0x060012A2 RID: 4770
		[DispId(109)]
		int Black { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012A3 RID: 4771
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCMYK([In] int Cyan, [In] int Magenta, [In] int Yellow, [In] int Black);
	}
}
