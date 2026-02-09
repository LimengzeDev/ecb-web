using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002EA RID: 746
	[CoClass(typeof(WorksheetClass))]
	[Guid("000208D8-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Worksheet : _Worksheet, DocEvents_Event
	{
	}
}
