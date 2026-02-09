using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C5 RID: 453
	[Guid("00020970-0000-0000-C000-000000000046")]
	[CoClass(typeof(ApplicationClass))]
	[ComImport]
	public interface Application : _Application, ApplicationEvents4_Event
	{
	}
}
