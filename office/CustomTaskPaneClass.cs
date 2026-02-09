using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000165 RID: 357
	[DefaultMember("Title")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core._CustomTaskPaneEvents\0\0")]
	[Guid("C5771BE5-A188-466B-AB31-00A6A32B1B1C")]
	[ComImport]
	public class CustomTaskPaneClass : _CustomTaskPane, CustomTaskPane, _CustomTaskPaneEvents_Event
	{
		// Token: 0x06000BAA RID: 2986
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CustomTaskPaneClass();

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06000BAB RID: 2987
		[DispId(0)]
		[IndexerName("Title")]
		public virtual extern string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06000BAC RID: 2988
		[DispId(1)]
		public virtual extern object Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06000BAD RID: 2989
		[DispId(2)]
		public virtual extern object Window { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06000BAE RID: 2990
		// (set) Token: 0x06000BAF RID: 2991
		[DispId(3)]
		public virtual extern bool Visible { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000BB0 RID: 2992
		[DispId(4)]
		public virtual extern object ContentControl { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000BB1 RID: 2993
		// (set) Token: 0x06000BB2 RID: 2994
		[DispId(5)]
		public virtual extern int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000BB3 RID: 2995
		// (set) Token: 0x06000BB4 RID: 2996
		[DispId(6)]
		public virtual extern int Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000BB5 RID: 2997
		// (set) Token: 0x06000BB6 RID: 2998
		[DispId(7)]
		public virtual extern MsoCTPDockPosition DockPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000BB7 RID: 2999
		// (set) Token: 0x06000BB8 RID: 3000
		[DispId(8)]
		public virtual extern MsoCTPDockPositionRestrict DockPositionRestrict { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BB9 RID: 3001
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000BBA RID: 3002
		// (remove) Token: 0x06000BBB RID: 3003
		public virtual extern event _CustomTaskPaneEvents_VisibleStateChangeEventHandler VisibleStateChange;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000BBC RID: 3004
		// (remove) Token: 0x06000BBD RID: 3005
		public virtual extern event _CustomTaskPaneEvents_DockPositionStateChangeEventHandler DockPositionStateChange;
	}
}
