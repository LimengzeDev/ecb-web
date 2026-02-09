using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000298 RID: 664
	[Guid("0002446F-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Diagram
	{
		// Token: 0x17001BFB RID: 7163
		// (get) Token: 0x060037B4 RID: 14260
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BFC RID: 7164
		// (get) Token: 0x060037B5 RID: 14261
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BFD RID: 7165
		// (get) Token: 0x060037B6 RID: 14262
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BFE RID: 7166
		// (get) Token: 0x060037B7 RID: 14263
		[DispId(1701)]
		DiagramNodes Nodes { [DispId(1701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BFF RID: 7167
		// (get) Token: 0x060037B8 RID: 14264
		[DispId(108)]
		MsoDiagramType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C00 RID: 7168
		// (get) Token: 0x060037B9 RID: 14265
		// (set) Token: 0x060037BA RID: 14266
		[DispId(2243)]
		MsoTriState AutoLayout { [DispId(2243)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2243)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C01 RID: 7169
		// (get) Token: 0x060037BB RID: 14267
		// (set) Token: 0x060037BC RID: 14268
		[DispId(2244)]
		MsoTriState Reverse { [DispId(2244)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2244)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C02 RID: 7170
		// (get) Token: 0x060037BD RID: 14269
		// (set) Token: 0x060037BE RID: 14270
		[DispId(114)]
		MsoTriState AutoFormat { [DispId(114)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060037BF RID: 14271
		[DispId(1046)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x060037C0 RID: 14272
		[DispId(2304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void FitText();
	}
}
