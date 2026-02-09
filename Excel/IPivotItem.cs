using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000106 RID: 262
	[Guid("00020876-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotItem
	{
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000A40 RID: 2624
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000A41 RID: 2625
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000A42 RID: 2626
		[DispId(150)]
		PivotField Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000A43 RID: 2627
		[DispId(730)]
		object ChildItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000A44 RID: 2628
		[DispId(720)]
		Range DataRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000A45 RID: 2629
		// (set) Token: 0x06000A46 RID: 2630
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000A47 RID: 2631
		[DispId(719)]
		Range LabelRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000A48 RID: 2632
		// (set) Token: 0x06000A49 RID: 2633
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000A4A RID: 2634
		[DispId(741)]
		PivotItem ParentItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000A4B RID: 2635
		[DispId(739)]
		bool ParentShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000A4C RID: 2636
		// (set) Token: 0x06000A4D RID: 2637
		[DispId(133)]
		int Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000A4E RID: 2638
		// (set) Token: 0x06000A4F RID: 2639
		[DispId(585)]
		bool ShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000A50 RID: 2640
		[DispId(721)]
		object SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000A51 RID: 2641
		// (set) Token: 0x06000A52 RID: 2642
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000A53 RID: 2643
		// (set) Token: 0x06000A54 RID: 2644
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A55 RID: 2645
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000A56 RID: 2646
		[DispId(1512)]
		bool IsCalculated { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000A57 RID: 2647
		[DispId(1478)]
		int RecordCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000A58 RID: 2648
		// (set) Token: 0x06000A59 RID: 2649
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000A5A RID: 2650
		// (set) Token: 0x06000A5B RID: 2651
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000A5C RID: 2652
		// (set) Token: 0x06000A5D RID: 2653
		[DispId(1850)]
		bool DrilledDown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000A5E RID: 2654
		// (set) Token: 0x06000A5F RID: 2655
		[DispId(2084)]
		string StandardFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000A60 RID: 2656
		[DispId(2148)]
		string SourceNameStandard { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
