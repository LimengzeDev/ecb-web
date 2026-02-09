using System;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000045 RID: 69
	[Serializable]
	public class QyNewsMessage : QySendMessageBase
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00005FF9 File Offset: 0x000041F9
		public QyNewsMessage()
		{
			base.msgtype = "news";
		}

		// Token: 0x0400019E RID: 414
		public QyNews news = new QyNews();
	}
}
