using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000196 RID: 406
	[Guid("00024450-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ICellFormat
	{
		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06001CE5 RID: 7397
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06001CE6 RID: 7398
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06001CE7 RID: 7399
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06001CE8 RID: 7400
		// (set) Token: 0x06001CE9 RID: 7401
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06001CEA RID: 7402
		// (set) Token: 0x06001CEB RID: 7403
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06001CEC RID: 7404
		// (set) Token: 0x06001CED RID: 7405
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06001CEE RID: 7406
		// (set) Token: 0x06001CEF RID: 7407
		[DispId(193)]
		object NumberFormat { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06001CF0 RID: 7408
		// (set) Token: 0x06001CF1 RID: 7409
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06001CF2 RID: 7410
		// (set) Token: 0x06001CF3 RID: 7411
		[DispId(1063)]
		object AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06001CF4 RID: 7412
		// (set) Token: 0x06001CF5 RID: 7413
		[DispId(201)]
		object IndentLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06001CF6 RID: 7414
		// (set) Token: 0x06001CF7 RID: 7415
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06001CF8 RID: 7416
		// (set) Token: 0x06001CF9 RID: 7417
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06001CFA RID: 7418
		// (set) Token: 0x06001CFB RID: 7419
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06001CFC RID: 7420
		// (set) Token: 0x06001CFD RID: 7421
		[DispId(209)]
		object ShrinkToFit { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06001CFE RID: 7422
		// (set) Token: 0x06001CFF RID: 7423
		[DispId(276)]
		object WrapText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06001D00 RID: 7424
		// (set) Token: 0x06001D01 RID: 7425
		[DispId(269)]
		object Locked { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06001D02 RID: 7426
		// (set) Token: 0x06001D03 RID: 7427
		[DispId(262)]
		object FormulaHidden { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06001D04 RID: 7428
		// (set) Token: 0x06001D05 RID: 7429
		[DispId(208)]
		object MergeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001D06 RID: 7430
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
