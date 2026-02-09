using System;
using System.Collections.Generic;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class QyVideoMessage : QySendMessageBase
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x00006035 File Offset: 0x00004235
		public QyVideoMessage()
		{
			base.msgtype = "video";
		}

		// Token: 0x040001A0 RID: 416
		public List<QyVideo> video = new List<QyVideo>();
	}
}
