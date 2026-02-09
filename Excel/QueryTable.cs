using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002AE RID: 686
	[Guid("00024428-0000-0000-C000-000000000046")]
	[CoClass(typeof(QueryTableClass))]
	[ComImport]
	public interface QueryTable : _QueryTable, RefreshEvents_Event
	{
	}
}
