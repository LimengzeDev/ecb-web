using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000540 RID: 1344
	public class PageOrder
	{
		// Token: 0x06002D5D RID: 11613 RVA: 0x00090C59 File Offset: 0x0008EE59
		static PageOrder()
		{
			PageOrder.DOWN_THEN_OVER = new PageOrder(1);
			PageOrder.OVER_THEN_DOWN = new PageOrder(2);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x00090C7C File Offset: 0x0008EE7C
		private PageOrder(int order)
		{
			this.order = order;
			PageOrder._table[order] = this;
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x00090C93 File Offset: 0x0008EE93
		public int Value
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x00090C9B File Offset: 0x0008EE9B
		public static PageOrder ValueOf(int value)
		{
			return PageOrder._table[value];
		}

		// Token: 0x040015C5 RID: 5573
		public static PageOrder DOWN_THEN_OVER;

		// Token: 0x040015C6 RID: 5574
		public static PageOrder OVER_THEN_DOWN;

		// Token: 0x040015C7 RID: 5575
		private int order;

		// Token: 0x040015C8 RID: 5576
		private static PageOrder[] _table = new PageOrder[3];
	}
}
