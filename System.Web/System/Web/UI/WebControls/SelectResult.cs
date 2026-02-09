using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C0 RID: 1216
	public sealed class SelectResult
	{
		// Token: 0x06003CA1 RID: 15521 RVA: 0x000C45D3 File Offset: 0x000C27D3
		public SelectResult(int totalRowCount, IEnumerable results)
		{
			if (totalRowCount < 0)
			{
				throw new ArgumentOutOfRangeException("totalRowCount");
			}
			this.TotalRowCount = totalRowCount;
			this.Results = results;
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x000C45F8 File Offset: 0x000C27F8
		// (set) Token: 0x06003CA3 RID: 15523 RVA: 0x000C4600 File Offset: 0x000C2800
		public int TotalRowCount { get; private set; }

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x000C4609 File Offset: 0x000C2809
		// (set) Token: 0x06003CA5 RID: 15525 RVA: 0x000C4611 File Offset: 0x000C2811
		public IEnumerable Results { get; private set; }
	}
}
