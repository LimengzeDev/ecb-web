using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A0 RID: 160
	[TypeLibType(4288)]
	[Guid("000C0913-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebPageFont : _IMsoDispObj
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000681 RID: 1665
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000682 RID: 1666
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000683 RID: 1667
		// (set) Token: 0x06000684 RID: 1668
		[DispId(10)]
		string ProportionalFont { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000685 RID: 1669
		// (set) Token: 0x06000686 RID: 1670
		[DispId(11)]
		float ProportionalFontSize { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000687 RID: 1671
		// (set) Token: 0x06000688 RID: 1672
		[DispId(12)]
		string FixedWidthFont { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000689 RID: 1673
		// (set) Token: 0x0600068A RID: 1674
		[DispId(13)]
		float FixedWidthFontSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
