using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020001B5 RID: 437
	[Guid("0002446F-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDiagram
	{
		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06001E27 RID: 7719
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06001E28 RID: 7720
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06001E29 RID: 7721
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06001E2A RID: 7722
		[DispId(1701)]
		DiagramNodes Nodes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06001E2B RID: 7723
		[DispId(108)]
		MsoDiagramType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06001E2C RID: 7724
		// (set) Token: 0x06001E2D RID: 7725
		[DispId(2243)]
		MsoTriState AutoLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06001E2E RID: 7726
		// (set) Token: 0x06001E2F RID: 7727
		[DispId(2244)]
		MsoTriState Reverse { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06001E30 RID: 7728
		// (set) Token: 0x06001E31 RID: 7729
		[DispId(114)]
		MsoTriState AutoFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E32 RID: 7730
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x06001E33 RID: 7731
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitText();
	}
}
