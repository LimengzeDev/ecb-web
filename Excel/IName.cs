using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000142 RID: 322
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("000208B9-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IName
	{
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x060015C6 RID: 5574
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x060015C7 RID: 5575
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x060015C8 RID: 5576
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x060015C9 RID: 5577
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x060015CA RID: 5578
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x060015CB RID: 5579
		// (set) Token: 0x060015CC RID: 5580
		[DispId(934)]
		string Category { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x060015CD RID: 5581
		// (set) Token: 0x060015CE RID: 5582
		[DispId(935)]
		string CategoryLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060015CF RID: 5583
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x060015D0 RID: 5584
		// (set) Token: 0x060015D1 RID: 5585
		[DispId(936)]
		XlXLMMacroType MacroType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060015D2 RID: 5586
		// (set) Token: 0x060015D3 RID: 5587
		[DispId(110)]
		string Name { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x060015D4 RID: 5588
		// (set) Token: 0x060015D5 RID: 5589
		[DispId(938)]
		object RefersTo { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x060015D6 RID: 5590
		// (set) Token: 0x060015D7 RID: 5591
		[DispId(597)]
		string ShortcutKey { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x060015D8 RID: 5592
		// (set) Token: 0x060015D9 RID: 5593
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x060015DA RID: 5594
		// (set) Token: 0x060015DB RID: 5595
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060015DC RID: 5596
		// (set) Token: 0x060015DD RID: 5597
		[DispId(937)]
		string NameLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x060015DE RID: 5598
		// (set) Token: 0x060015DF RID: 5599
		[DispId(939)]
		object RefersToLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x060015E0 RID: 5600
		// (set) Token: 0x060015E1 RID: 5601
		[DispId(940)]
		object RefersToR1C1 { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x060015E2 RID: 5602
		// (set) Token: 0x060015E3 RID: 5603
		[DispId(941)]
		object RefersToR1C1Local { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x060015E4 RID: 5604
		[DispId(1160)]
		Range RefersToRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
