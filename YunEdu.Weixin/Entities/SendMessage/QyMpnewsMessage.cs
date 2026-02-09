using System;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class QyMpnewsMessage : QySendMessageBase
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x00005FDB File Offset: 0x000041DB
		public QyMpnewsMessage()
		{
			base.msgtype = "mpnews";
		}

		// Token: 0x0400019D RID: 413
		public QyMpnews mpnews = new QyMpnews();
	}
}
