using System;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class QyFileMessage : QySendMessageBase
	{
		// Token: 0x060001AE RID: 430 RVA: 0x00005F9F File Offset: 0x0000419F
		public QyFileMessage()
		{
			base.msgtype = "file";
		}

		// Token: 0x0400019B RID: 411
		public QyFile file = new QyFile();
	}
}
