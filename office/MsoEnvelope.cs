using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B8 RID: 184
	[CoClass(typeof(MsoEnvelopeClass))]
	[Guid("000672AC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MsoEnvelope : IMsoEnvelopeVB, IMsoEnvelopeVBEvents_Event
	{
	}
}
