using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000051 RID: 81
	[Guid("0002E176-0000-0000-C000-000000000046")]
	[CoClass(typeof(CodePaneClass))]
	[ComImport]
	public interface CodePane : _CodePane
	{
	}
}
