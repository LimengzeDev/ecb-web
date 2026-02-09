using System;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class QyTextMessage : QySendMessageBase
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x00006017 File Offset: 0x00004217
		public QyTextMessage()
		{
			base.msgtype = "text";
		}

		// Token: 0x0400019F RID: 415
		public QyText text = new QyText();
	}
}
