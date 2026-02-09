using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020002E1 RID: 737
	public class PageOrder
	{
		// Token: 0x06001ABB RID: 6843 RVA: 0x0004B469 File Offset: 0x00049669
		private PageOrder(int order)
		{
			this.order = order;
			PageOrder._table[order] = this;
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x0004B480 File Offset: 0x00049680
		public int Value
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x0004B488 File Offset: 0x00049688
		public static PageOrder ValueOf(int value)
		{
			return PageOrder._table[value];
		}

		// Token: 0x04000CDC RID: 3292
		public static PageOrder DOWN_THEN_OVER = new PageOrder(1);

		// Token: 0x04000CDD RID: 3293
		public static PageOrder OVER_THEN_DOWN = new PageOrder(2);

		// Token: 0x04000CDE RID: 3294
		private int order;

		// Token: 0x04000CDF RID: 3295
		private static PageOrder[] _table = new PageOrder[3];
	}
}
