using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000153 RID: 339
	[TypeLibType(4112)]
	[Guid("0002442F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IValidation
	{
		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06001737 RID: 5943
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06001738 RID: 5944
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06001739 RID: 5945
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600173A RID: 5946
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([In] XlDVType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x0600173B RID: 5947
		[DispId(1605)]
		int AlertStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x0600173C RID: 5948
		// (set) Token: 0x0600173D RID: 5949
		[DispId(1606)]
		bool IgnoreBlank { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x0600173E RID: 5950
		// (set) Token: 0x0600173F RID: 5951
		[DispId(1607)]
		int IMEMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06001740 RID: 5952
		// (set) Token: 0x06001741 RID: 5953
		[DispId(1608)]
		bool InCellDropdown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001742 RID: 5954
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001743 RID: 5955
		// (set) Token: 0x06001744 RID: 5956
		[DispId(1609)]
		string ErrorMessage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06001745 RID: 5957
		// (set) Token: 0x06001746 RID: 5958
		[DispId(1610)]
		string ErrorTitle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06001747 RID: 5959
		// (set) Token: 0x06001748 RID: 5960
		[DispId(1611)]
		string InputMessage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001749 RID: 5961
		// (set) Token: 0x0600174A RID: 5962
		[DispId(1612)]
		string InputTitle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x0600174B RID: 5963
		[DispId(1579)]
		string Formula1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600174C RID: 5964
		[DispId(1580)]
		string Formula2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600174D RID: 5965
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Modify([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600174E RID: 5966
		[DispId(797)]
		int Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x0600174F RID: 5967
		// (set) Token: 0x06001750 RID: 5968
		[DispId(1613)]
		bool ShowError { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06001751 RID: 5969
		// (set) Token: 0x06001752 RID: 5970
		[DispId(1614)]
		bool ShowInput { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06001753 RID: 5971
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06001754 RID: 5972
		[DispId(6)]
		bool Value { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
