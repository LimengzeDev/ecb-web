using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000DC RID: 220
	[TypeLibType(4112)]
	[Guid("0002440F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartEvents
	{
		// Token: 0x060004AE RID: 1198
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060004AF RID: 1199
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x060004B0 RID: 1200
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize();

		// Token: 0x060004B1 RID: 1201
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MouseDown([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x060004B2 RID: 1202
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MouseUp([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x060004B3 RID: 1203
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MouseMove([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x060004B4 RID: 1204
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeRightClick([In] [Out] ref bool Cancel);

		// Token: 0x060004B5 RID: 1205
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragPlot();

		// Token: 0x060004B6 RID: 1206
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragOver();

		// Token: 0x060004B7 RID: 1207
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([In] int ElementID, [In] int Arg1, [In] int Arg2, [In] [Out] ref bool Cancel);

		// Token: 0x060004B8 RID: 1208
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([In] int ElementID, [In] int Arg1, [In] int Arg2);

		// Token: 0x060004B9 RID: 1209
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SeriesChange([In] int SeriesIndex, [In] int PointIndex);

		// Token: 0x060004BA RID: 1210
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();
	}
}
