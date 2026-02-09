using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200030B RID: 779
	[CoClass(typeof(WorkbookClass))]
	[Guid("000208DA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Workbook : _Workbook, WorkbookEvents_Event
	{
	}
}
