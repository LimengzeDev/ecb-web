using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B7 RID: 439
	[DefaultMember("_Default")]
	[Guid("00024471-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListObject
	{
		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06001E3C RID: 7740
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06001E3D RID: 7741
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06001E3E RID: 7742
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E3F RID: 7743
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E40 RID: 7744
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Publish([MarshalAs(UnmanagedType.Struct)] [In] object Target, [In] bool LinkSource);

		// Token: 0x06001E41 RID: 7745
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06001E42 RID: 7746
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x06001E43 RID: 7747
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlist();

		// Token: 0x06001E44 RID: 7748
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateChanges([In] XlListConflict iConflictType = XlListConflict.xlListConflictDialog);

		// Token: 0x06001E45 RID: 7749
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06001E46 RID: 7750
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06001E47 RID: 7751
		[DispId(2312)]
		bool Active { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06001E48 RID: 7752
		[DispId(705)]
		Range DataBodyRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06001E49 RID: 7753
		[DispId(1774)]
		bool DisplayRightToLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06001E4A RID: 7754
		[DispId(2313)]
		Range HeaderRowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06001E4B RID: 7755
		[DispId(2314)]
		Range InsertRowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06001E4C RID: 7756
		[DispId(2315)]
		ListColumns ListColumns { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06001E4D RID: 7757
		[DispId(2316)]
		ListRows ListRows { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06001E4E RID: 7758
		// (set) Token: 0x06001E4F RID: 7759
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06001E50 RID: 7760
		[DispId(1386)]
		QueryTable QueryTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06001E51 RID: 7761
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06001E52 RID: 7762
		// (set) Token: 0x06001E53 RID: 7763
		[DispId(2317)]
		bool ShowAutoFilter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06001E54 RID: 7764
		// (set) Token: 0x06001E55 RID: 7765
		[DispId(2318)]
		bool ShowTotals { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06001E56 RID: 7766
		[DispId(685)]
		XlListObjectSourceType SourceType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06001E57 RID: 7767
		[DispId(2319)]
		Range TotalsRowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06001E58 RID: 7768
		[DispId(2320)]
		string SharePointURL { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06001E59 RID: 7769
		[DispId(2253)]
		XmlMap XmlMap { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
