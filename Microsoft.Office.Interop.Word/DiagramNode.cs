using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000220 RID: 544
	[Guid("000209E9-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DiagramNode
	{
		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060019C5 RID: 6597
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060019C6 RID: 6598
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060019C7 RID: 6599
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060019C8 RID: 6600
		[DispId(101)]
		DiagramNodeChildren Children { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060019C9 RID: 6601
		[DispId(102)]
		Shape Shape { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060019CA RID: 6602
		[DispId(103)]
		DiagramNode Root { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060019CB RID: 6603
		[DispId(104)]
		Diagram Diagram { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060019CC RID: 6604
		// (set) Token: 0x060019CD RID: 6605
		[DispId(105)]
		MsoOrgChartLayoutType Layout { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060019CE RID: 6606
		[DispId(106)]
		Shape TextShape { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019CF RID: 6607
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([In] MsoRelativeNodePosition Pos = MsoRelativeNodePosition.msoAfterNode, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x060019D0 RID: 6608
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060019D1 RID: 6609
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveNode([MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode, [In] MsoRelativeNodePosition Pos);

		// Token: 0x060019D2 RID: 6610
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceNode([MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode);

		// Token: 0x060019D3 RID: 6611
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapNode([MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode, [In] MsoRelativeNodePosition Pos = (MsoRelativeNodePosition)(-1));

		// Token: 0x060019D4 RID: 6612
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode CloneNode([In] bool copyChildren, [MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode = null, [In] MsoRelativeNodePosition Pos = MsoRelativeNodePosition.msoAfterNode);

		// Token: 0x060019D5 RID: 6613
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransferChildren([MarshalAs(UnmanagedType.Interface)] out DiagramNode ReceivingNode);

		// Token: 0x060019D6 RID: 6614
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode NextNode();

		// Token: 0x060019D7 RID: 6615
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode PrevNode();
	}
}
