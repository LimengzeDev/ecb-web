using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002DE RID: 734
	[CoClass(typeof(ChartClass))]
	[Guid("000208D6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Chart : _Chart, ChartEvents_Event
	{
	}
}
