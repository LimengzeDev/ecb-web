using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200012E RID: 302
	[Guid("000CDB05-0000-0000-C000-000000000046")]
	[CoClass(typeof(CustomXMLPartClass))]
	[ComImport]
	public interface CustomXMLPart : _CustomXMLPart, _CustomXMLPartEvents_Event
	{
	}
}
