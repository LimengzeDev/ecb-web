using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000137 RID: 311
	[Guid("000CDB09-0000-0000-C000-000000000046")]
	[CoClass(typeof(CustomXMLPartsClass))]
	[ComImport]
	public interface CustomXMLParts : _CustomXMLParts, _CustomXMLPartsEvents_Event
	{
	}
}
