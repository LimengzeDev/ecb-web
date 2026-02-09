using System;
using System.Collections.Generic;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000319 RID: 793
	public interface Parent : Child
	{
		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001E29 RID: 7721
		IEnumerator<Property> Children { get; }

		// Token: 0x06001E2A RID: 7722
		void AddChild(Property property);

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001E2B RID: 7723
		// (set) Token: 0x06001E2C RID: 7724
		Child PreviousChild { get; set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001E2D RID: 7725
		// (set) Token: 0x06001E2E RID: 7726
		Child NextChild { get; set; }
	}
}
