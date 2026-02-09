using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000020 RID: 32
	[Guid("0002E130-0000-0000-C000-000000000046")]
	[CoClass(typeof(CommandBarEventsClass))]
	[ComImport]
	public interface CommandBarEvents : _CommandBarControlEvents, _dispCommandBarControlEvents_Event
	{
	}
}
