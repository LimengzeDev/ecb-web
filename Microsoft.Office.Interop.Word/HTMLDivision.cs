using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200021E RID: 542
	[Guid("000209E7-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HTMLDivision
	{
		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x060019AD RID: 6573
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x060019AE RID: 6574
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x060019AF RID: 6575
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x060019B0 RID: 6576
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x060019B1 RID: 6577
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x060019B2 RID: 6578
		// (set) Token: 0x060019B3 RID: 6579
		[DispId(3)]
		float LeftIndent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x060019B4 RID: 6580
		// (set) Token: 0x060019B5 RID: 6581
		[DispId(4)]
		float RightIndent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x060019B6 RID: 6582
		// (set) Token: 0x060019B7 RID: 6583
		[DispId(5)]
		float SpaceBefore { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x060019B8 RID: 6584
		// (set) Token: 0x060019B9 RID: 6585
		[DispId(6)]
		float SpaceAfter { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x060019BA RID: 6586
		[DispId(7)]
		HTMLDivisions HTMLDivisions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019BB RID: 6587
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLDivision HTMLDivisionParent([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LevelsUp);

		// Token: 0x060019BC RID: 6588
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
