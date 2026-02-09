using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200009C RID: 156
	[Guid("000C030E-0000-0000-C000-000000000046")]
	[CoClass(typeof(CommandBarButtonClass))]
	[ComImport]
	public interface CommandBarButton : _CommandBarButton, _CommandBarButtonEvents_Event
	{
	}
}
