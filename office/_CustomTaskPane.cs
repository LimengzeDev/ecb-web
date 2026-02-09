using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000162 RID: 354
	[DefaultMember("Title")]
	[Guid("000C033B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _CustomTaskPane
	{
		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000B97 RID: 2967
		[DispId(0)]
		[IndexerName("Title")]
		string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000B98 RID: 2968
		[DispId(1)]
		object Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000B99 RID: 2969
		[DispId(2)]
		object Window { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000B9A RID: 2970
		// (set) Token: 0x06000B9B RID: 2971
		[DispId(3)]
		bool Visible { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000B9C RID: 2972
		[DispId(4)]
		object ContentControl { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000B9D RID: 2973
		// (set) Token: 0x06000B9E RID: 2974
		[DispId(5)]
		int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000B9F RID: 2975
		// (set) Token: 0x06000BA0 RID: 2976
		[DispId(6)]
		int Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06000BA1 RID: 2977
		// (set) Token: 0x06000BA2 RID: 2978
		[DispId(7)]
		MsoCTPDockPosition DockPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06000BA3 RID: 2979
		// (set) Token: 0x06000BA4 RID: 2980
		[DispId(8)]
		MsoCTPDockPositionRestrict DockPositionRestrict { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BA5 RID: 2981
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
