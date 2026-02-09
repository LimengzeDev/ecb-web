using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200001A RID: 26
	[Guid("0002E11A-0000-0000-C000-000000000046")]
	[CoClass(typeof(ReferencesEventsClass))]
	[ComImport]
	public interface ReferencesEvents : _ReferencesEvents, _dispReferencesEvents_Event
	{
	}
}
