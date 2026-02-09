using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200026D RID: 621
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002443D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextFrame
	{
		// Token: 0x17001AA8 RID: 6824
		// (get) Token: 0x060035B6 RID: 13750
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AA9 RID: 6825
		// (get) Token: 0x060035B7 RID: 13751
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AAA RID: 6826
		// (get) Token: 0x060035B8 RID: 13752
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001AAB RID: 6827
		// (get) Token: 0x060035B9 RID: 13753
		// (set) Token: 0x060035BA RID: 13754
		[DispId(1745)]
		float MarginBottom { [DispId(1745)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1745)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AAC RID: 6828
		// (get) Token: 0x060035BB RID: 13755
		// (set) Token: 0x060035BC RID: 13756
		[DispId(1746)]
		float MarginLeft { [DispId(1746)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1746)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AAD RID: 6829
		// (get) Token: 0x060035BD RID: 13757
		// (set) Token: 0x060035BE RID: 13758
		[DispId(1747)]
		float MarginRight { [DispId(1747)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1747)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AAE RID: 6830
		// (get) Token: 0x060035BF RID: 13759
		// (set) Token: 0x060035C0 RID: 13760
		[DispId(1748)]
		float MarginTop { [DispId(1748)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1748)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AAF RID: 6831
		// (get) Token: 0x060035C1 RID: 13761
		// (set) Token: 0x060035C2 RID: 13762
		[DispId(134)]
		MsoTextOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060035C3 RID: 13763
		[DispId(603)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Characters Characters([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x17001AB0 RID: 6832
		// (get) Token: 0x060035C4 RID: 13764
		// (set) Token: 0x060035C5 RID: 13765
		[DispId(136)]
		XlHAlign HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB1 RID: 6833
		// (get) Token: 0x060035C6 RID: 13766
		// (set) Token: 0x060035C7 RID: 13767
		[DispId(137)]
		XlVAlign VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB2 RID: 6834
		// (get) Token: 0x060035C8 RID: 13768
		// (set) Token: 0x060035C9 RID: 13769
		[DispId(614)]
		bool AutoSize { [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB3 RID: 6835
		// (get) Token: 0x060035CA RID: 13770
		// (set) Token: 0x060035CB RID: 13771
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB4 RID: 6836
		// (get) Token: 0x060035CC RID: 13772
		// (set) Token: 0x060035CD RID: 13773
		[DispId(1749)]
		bool AutoMargins { [DispId(1749)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1749)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
