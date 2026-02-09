using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000310 RID: 784
	[Guid("000208A2-0000-0000-C000-000000000046")]
	[CoClass(typeof(OLEObjectClass))]
	[ComImport]
	public interface OLEObject : _OLEObject, OLEObjectEvents_Event
	{
	}
}
