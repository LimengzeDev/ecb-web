using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001CB RID: 459
	[Guid("0002440F-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface ChartEvents
	{
		// Token: 0x06002114 RID: 8468
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06002115 RID: 8469
		[DispId(1530)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x06002116 RID: 8470
		[DispId(256)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Resize();

		// Token: 0x06002117 RID: 8471
		[DispId(1531)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MouseDown([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x06002118 RID: 8472
		[DispId(1532)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MouseUp([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x06002119 RID: 8473
		[DispId(1533)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MouseMove([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x0600211A RID: 8474
		[DispId(1534)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeRightClick([In] [Out] ref bool Cancel);

		// Token: 0x0600211B RID: 8475
		[DispId(1535)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragPlot();

		// Token: 0x0600211C RID: 8476
		[DispId(1536)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragOver();

		// Token: 0x0600211D RID: 8477
		[DispId(1537)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([In] int ElementID, [In] int Arg1, [In] int Arg2, [In] [Out] ref bool Cancel);

		// Token: 0x0600211E RID: 8478
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([In] int ElementID, [In] int Arg1, [In] int Arg2);

		// Token: 0x0600211F RID: 8479
		[DispId(1538)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SeriesChange([In] int SeriesIndex, [In] int PointIndex);

		// Token: 0x06002120 RID: 8480
		[DispId(279)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Calculate();
	}
}
