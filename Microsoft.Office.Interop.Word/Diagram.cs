using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000223 RID: 547
	[TypeLibType(4288)]
	[Guid("000209EC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Diagram
	{
		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x060019E9 RID: 6633
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x060019EA RID: 6634
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x060019EB RID: 6635
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x060019EC RID: 6636
		[DispId(101)]
		DiagramNodes Nodes { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x060019ED RID: 6637
		[DispId(102)]
		MsoDiagramType Type { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x060019EE RID: 6638
		// (set) Token: 0x060019EF RID: 6639
		[DispId(103)]
		MsoTriState AutoLayout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x060019F0 RID: 6640
		// (set) Token: 0x060019F1 RID: 6641
		[DispId(104)]
		MsoTriState Reverse { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x060019F2 RID: 6642
		// (set) Token: 0x060019F3 RID: 6643
		[DispId(105)]
		MsoTriState AutoFormat { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060019F4 RID: 6644
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x060019F5 RID: 6645
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitText();
	}
}
