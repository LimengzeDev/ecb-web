using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CD RID: 205
	[Guid("000C0370-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface DiagramNode : _IMsoDispObj
	{
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600075B RID: 1883
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600075C RID: 1884
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600075D RID: 1885
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([In] MsoRelativeNodePosition Pos = MsoRelativeNodePosition.msoAfterNode, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x0600075E RID: 1886
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600075F RID: 1887
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode TargetNode, [In] MsoRelativeNodePosition Pos);

		// Token: 0x06000760 RID: 1888
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode TargetNode);

		// Token: 0x06000761 RID: 1889
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode TargetNode, [In] bool SwapChildren = true);

		// Token: 0x06000762 RID: 1890
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode CloneNode([In] bool CopyChildren, [MarshalAs(UnmanagedType.Interface)] [In] DiagramNode TargetNode, [In] MsoRelativeNodePosition Pos = MsoRelativeNodePosition.msoAfterNode);

		// Token: 0x06000763 RID: 1891
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransferChildren([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode ReceivingNode);

		// Token: 0x06000764 RID: 1892
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode NextNode();

		// Token: 0x06000765 RID: 1893
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode PrevNode();

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000766 RID: 1894
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000767 RID: 1895
		[DispId(101)]
		DiagramNodeChildren Children { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000768 RID: 1896
		[DispId(102)]
		Shape Shape { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000769 RID: 1897
		[DispId(103)]
		DiagramNode Root { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x0600076A RID: 1898
		[DispId(104)]
		IMsoDiagram Diagram { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x0600076B RID: 1899
		// (set) Token: 0x0600076C RID: 1900
		[DispId(105)]
		MsoOrgChartLayoutType Layout { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x0600076D RID: 1901
		[DispId(106)]
		Shape TextShape { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
