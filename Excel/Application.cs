using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002CE RID: 718
	[CoClass(typeof(ApplicationClass))]
	[Guid("000208D5-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Application : _Application, AppEvents_Event
	{
	}
}
