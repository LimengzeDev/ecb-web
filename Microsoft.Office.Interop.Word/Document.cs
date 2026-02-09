using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D3 RID: 467
	[Guid("0002096B-0000-0000-C000-000000000046")]
	[CoClass(typeof(DocumentClass))]
	[ComImport]
	public interface Document : _Document, DocumentEvents2_Event
	{
	}
}
