using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002DC RID: 732
	// (Invoke) Token: 0x06003C08 RID: 15368
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ChartEvents_SeriesChangeEventHandler([In] int SeriesIndex, [In] int PointIndex);
}
