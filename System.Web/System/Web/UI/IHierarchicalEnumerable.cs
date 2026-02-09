using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x020002A6 RID: 678
	public interface IHierarchicalEnumerable : IEnumerable
	{
		// Token: 0x06001F96 RID: 8086
		IHierarchyData GetHierarchyData(object enumeratedItem);
	}
}
