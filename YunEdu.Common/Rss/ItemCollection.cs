using System;
using System.Collections;

namespace YunEdu.Common.Rss
{
	// Token: 0x0200004B RID: 75
	public class ItemCollection : CollectionBase
	{
		// Token: 0x1700003E RID: 62
		public Item this[int index]
		{
			get
			{
				return (Item)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0001AA04 File Offset: 0x00019A04
		public int Add(Item item)
		{
			return base.List.Add(item);
		}
	}
}
