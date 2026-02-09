using System;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class QyVoiceMessage : QySendMessageBase
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x00006053 File Offset: 0x00004253
		public QyVoiceMessage()
		{
			base.msgtype = "voice";
		}

		// Token: 0x040001A1 RID: 417
		public QyVoice voice = new QyVoice();
	}
}
