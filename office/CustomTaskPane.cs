using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000169 RID: 361
	[Guid("000C033B-0000-0000-C000-000000000046")]
	[CoClass(typeof(CustomTaskPaneClass))]
	[ComImport]
	public interface CustomTaskPane : _CustomTaskPane, _CustomTaskPaneEvents_Event
	{
	}
}
