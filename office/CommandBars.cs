using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000090 RID: 144
	[CoClass(typeof(CommandBarsClass))]
	[Guid("000C0302-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CommandBars : _CommandBars, _CommandBarsEvents_Event
	{
	}
}
