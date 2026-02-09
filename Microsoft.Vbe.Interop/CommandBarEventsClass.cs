using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200001D RID: 29
	[Guid("0002E132-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComSourceInterfaces("Microsoft.Vbe.Interop._dispCommandBarControlEvents\0\0")]
	[ClassInterface(0)]
	[ComImport]
	public class CommandBarEventsClass : _CommandBarControlEvents, CommandBarEvents, _dispCommandBarControlEvents_Event
	{
		// Token: 0x06000065 RID: 101
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CommandBarEventsClass();

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000066 RID: 102
		// (remove) Token: 0x06000067 RID: 103
		public virtual extern event _dispCommandBarControlEvents_ClickEventHandler Click;
	}
}
