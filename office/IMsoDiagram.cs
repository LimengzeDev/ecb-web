using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CA RID: 202
	[TypeLibType(4304)]
	[Guid("000C036D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoDiagram : _IMsoDispObj
	{
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600073D RID: 1853
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600073E RID: 1854
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600073F RID: 1855
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000740 RID: 1856
		[DispId(101)]
		DiagramNodes Nodes { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000741 RID: 1857
		[DispId(102)]
		MsoDiagramType Type { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000742 RID: 1858
		// (set) Token: 0x06000743 RID: 1859
		[DispId(103)]
		MsoTriState AutoLayout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000744 RID: 1860
		// (set) Token: 0x06000745 RID: 1861
		[DispId(104)]
		MsoTriState Reverse { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000746 RID: 1862
		// (set) Token: 0x06000747 RID: 1863
		[DispId(105)]
		MsoTriState AutoFormat { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000748 RID: 1864
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x06000749 RID: 1865
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitText();
	}
}
