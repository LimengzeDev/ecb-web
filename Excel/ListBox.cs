using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000200 RID: 512
	[InterfaceType(2)]
	[Guid("00020887-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ListBox
	{
		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06002719 RID: 10009
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600271A RID: 10010
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x0600271B RID: 10011
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x0600271C RID: 10012
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600271D RID: 10013
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x0600271E RID: 10014
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x0600271F RID: 10015
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06002720 RID: 10016
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06002721 RID: 10017
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002722 RID: 10018
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06002723 RID: 10019
		// (set) Token: 0x06002724 RID: 10020
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06002725 RID: 10021
		// (set) Token: 0x06002726 RID: 10022
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06002727 RID: 10023
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06002728 RID: 10024
		// (set) Token: 0x06002729 RID: 10025
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600272A RID: 10026
		// (set) Token: 0x0600272B RID: 10027
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600272C RID: 10028
		// (set) Token: 0x0600272D RID: 10029
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x0600272E RID: 10030
		// (set) Token: 0x0600272F RID: 10031
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06002730 RID: 10032
		// (set) Token: 0x06002731 RID: 10033
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06002732 RID: 10034
		// (set) Token: 0x06002733 RID: 10035
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002734 RID: 10036
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06002735 RID: 10037
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06002736 RID: 10038
		// (set) Token: 0x06002737 RID: 10039
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06002738 RID: 10040
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06002739 RID: 10041
		// (set) Token: 0x0600273A RID: 10042
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x0600273B RID: 10043
		// (set) Token: 0x0600273C RID: 10044
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x0600273D RID: 10045
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600273E RID: 10046
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600273F RID: 10047
		[DispId(851)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddItem([MarshalAs(UnmanagedType.Struct)] [In] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x06002740 RID: 10048
		// (set) Token: 0x06002741 RID: 10049
		[DispId(1122)]
		bool Display3DShading { [DispId(1122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x06002742 RID: 10050
		// (set) Token: 0x06002743 RID: 10051
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06002744 RID: 10052
		// (set) Token: 0x06002745 RID: 10053
		[DispId(1058)]
		string LinkedCell { [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06002746 RID: 10054
		[DispId(862)]
		object LinkedObject { [DispId(862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06002747 RID: 10055
		// (set) Token: 0x06002748 RID: 10056
		[DispId(861)]
		object List { [DispId(861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x06002749 RID: 10057
		[DispId(849)]
		int ListCount { [DispId(849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x0600274A RID: 10058
		// (set) Token: 0x0600274B RID: 10059
		[DispId(847)]
		string ListFillRange { [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x0600274C RID: 10060
		// (set) Token: 0x0600274D RID: 10061
		[DispId(850)]
		int ListIndex { [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x0600274E RID: 10062
		// (set) Token: 0x0600274F RID: 10063
		[DispId(32)]
		int MultiSelect { [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002750 RID: 10064
		[DispId(853)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveAllItems();

		// Token: 0x06002751 RID: 10065
		[DispId(852)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06002752 RID: 10066
		// (set) Token: 0x06002753 RID: 10067
		[DispId(1123)]
		object Selected { [DispId(1123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06002754 RID: 10068
		// (set) Token: 0x06002755 RID: 10069
		[DispId(6)]
		int Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
