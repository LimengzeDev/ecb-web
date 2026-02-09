using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000128 RID: 296
	[Guid("00020972-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface LineNumbering
	{
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06000BC6 RID: 3014
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06000BC7 RID: 3015
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06000BC8 RID: 3016
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000BC9 RID: 3017
		// (set) Token: 0x06000BCA RID: 3018
		[DispId(100)]
		WdNumberingRule RestartMode { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000BCB RID: 3019
		// (set) Token: 0x06000BCC RID: 3020
		[DispId(101)]
		int StartingNumber { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000BCD RID: 3021
		// (set) Token: 0x06000BCE RID: 3022
		[DispId(102)]
		float DistanceFromText { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000BCF RID: 3023
		// (set) Token: 0x06000BD0 RID: 3024
		[DispId(103)]
		int CountBy { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000BD1 RID: 3025
		// (set) Token: 0x06000BD2 RID: 3026
		[DispId(104)]
		int Active { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
