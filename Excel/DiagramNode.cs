using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200000F RID: 15
	[TypeLibType(4288)]
	[Guid("000C0370-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DiagramNode : _IMsoDispObj
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060000EA RID: 234
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000EB RID: 235
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000EC RID: 236
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([In] MsoRelativeNodePosition pos = MsoRelativeNodePosition.msoAfterNode, [In] MsoDiagramNodeType nodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x060000ED RID: 237
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060000EE RID: 238
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode, [In] MsoRelativeNodePosition pos);

		// Token: 0x060000EF RID: 239
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode);

		// Token: 0x060000F0 RID: 240
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode, [In] bool swapChildren = true);

		// Token: 0x060000F1 RID: 241
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode CloneNode([In] bool copyChildren, [MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode, [In] MsoRelativeNodePosition pos = MsoRelativeNodePosition.msoAfterNode);

		// Token: 0x060000F2 RID: 242
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransferChildren([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pReceivingNode);

		// Token: 0x060000F3 RID: 243
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode NextNode();

		// Token: 0x060000F4 RID: 244
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode PrevNode();

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000F5 RID: 245
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060000F6 RID: 246
		[DispId(101)]
		DiagramNodeChildren Children { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060000F7 RID: 247
		[DispId(102)]
		Shape Shape { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060000F8 RID: 248
		[DispId(103)]
		DiagramNode Root { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060000F9 RID: 249
		[DispId(104)]
		IMsoDiagram Diagram { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060000FA RID: 250
		// (set) Token: 0x060000FB RID: 251
		[DispId(105)]
		MsoOrgChartLayoutType Layout { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060000FC RID: 252
		[DispId(106)]
		Shape TextShape { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
