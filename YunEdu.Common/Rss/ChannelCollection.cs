using System;
using System.Collections;

namespace YunEdu.Common.Rss
{
	// Token: 0x02000047 RID: 71
	public class ChannelCollection : CollectionBase
	{
		// Token: 0x1700002F RID: 47
		public Channel this[int index]
		{
			get
			{
				return (Channel)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0001A478 File Offset: 0x00019478
		public int Add(Channel item)
		{
			return base.List.Add(item);
		}
	}
}
