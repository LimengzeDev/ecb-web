using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000143 RID: 323
	[TypeLibType(4288)]
	[Guid("0002098D-0000-0000-C000-000000000046")]
	[DefaultMember("ApplyPictureBullet")]
	[ComImport]
	public interface ListLevel
	{
		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000DAF RID: 3503
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000DB0 RID: 3504
		// (set) Token: 0x06000DB1 RID: 3505
		[DispId(2)]
		string NumberFormat { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000DB2 RID: 3506
		// (set) Token: 0x06000DB3 RID: 3507
		[DispId(3)]
		WdTrailingCharacter TrailingCharacter { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000DB4 RID: 3508
		// (set) Token: 0x06000DB5 RID: 3509
		[DispId(4)]
		WdListNumberStyle NumberStyle { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000DB6 RID: 3510
		// (set) Token: 0x06000DB7 RID: 3511
		[DispId(5)]
		float NumberPosition { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000DB8 RID: 3512
		// (set) Token: 0x06000DB9 RID: 3513
		[DispId(6)]
		WdListLevelAlignment Alignment { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000DBA RID: 3514
		// (set) Token: 0x06000DBB RID: 3515
		[DispId(7)]
		float TextPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000DBC RID: 3516
		// (set) Token: 0x06000DBD RID: 3517
		[DispId(8)]
		float TabPosition { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000DBE RID: 3518
		// (set) Token: 0x06000DBF RID: 3519
		[DispId(9)]
		bool ResetOnHigherOld { [TypeLibFunc(64)] [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000DC0 RID: 3520
		// (set) Token: 0x06000DC1 RID: 3521
		[DispId(10)]
		int StartAt { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000DC2 RID: 3522
		// (set) Token: 0x06000DC3 RID: 3523
		[DispId(11)]
		string LinkedStyle { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000DC4 RID: 3524
		// (set) Token: 0x06000DC5 RID: 3525
		[DispId(12)]
		Font Font { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000DC6 RID: 3526
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000DC7 RID: 3527
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000DC8 RID: 3528
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000DC9 RID: 3529
		// (set) Token: 0x06000DCA RID: 3530
		[DispId(13)]
		int ResetOnHigher { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000DCB RID: 3531
		[DispId(14)]
		InlineShape PictureBullet { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000DCC RID: 3532
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ApplyPictureBullet([MarshalAs(UnmanagedType.BStr)] [In] string FileName);
	}
}
