using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200017E RID: 382
	[Guid("00020843-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDataTable
	{
		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06001ABE RID: 6846
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06001ABF RID: 6847
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06001AC0 RID: 6848
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06001AC1 RID: 6849
		// (set) Token: 0x06001AC2 RID: 6850
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06001AC3 RID: 6851
		// (set) Token: 0x06001AC4 RID: 6852
		[DispId(1671)]
		bool HasBorderHorizontal { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06001AC5 RID: 6853
		// (set) Token: 0x06001AC6 RID: 6854
		[DispId(1672)]
		bool HasBorderVertical { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06001AC7 RID: 6855
		// (set) Token: 0x06001AC8 RID: 6856
		[DispId(1673)]
		bool HasBorderOutline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06001AC9 RID: 6857
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06001ACA RID: 6858
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001ACB RID: 6859
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06001ACC RID: 6860
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06001ACD RID: 6861
		// (set) Token: 0x06001ACE RID: 6862
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
