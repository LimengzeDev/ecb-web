using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x0200000F RID: 15
	[Guid("BEF6E003-A874-101A-8BBA-00AA00300CAB")]
	[CoClass(typeof(StdFontClass))]
	[ComImport]
	public interface StdFont : Font, FontEvents_Event
	{
	}
}
