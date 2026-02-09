using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000016 RID: 22
	[Guid("0002E119-0000-0000-C000-000000000046")]
	[ComSourceInterfaces("Microsoft.Vbe.Interop._dispReferencesEvents\0\0")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class ReferencesEventsClass : _ReferencesEvents, ReferencesEvents, _dispReferencesEvents_Event
	{
		// Token: 0x06000057 RID: 87
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ReferencesEventsClass();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000058 RID: 88
		// (remove) Token: 0x06000059 RID: 89
		public virtual extern event _dispReferencesEvents_ItemAddedEventHandler ItemAdded;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600005A RID: 90
		// (remove) Token: 0x0600005B RID: 91
		public virtual extern event _dispReferencesEvents_ItemRemovedEventHandler ItemRemoved;
	}
}
