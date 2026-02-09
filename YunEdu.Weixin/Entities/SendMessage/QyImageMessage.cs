using System;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.SendMessage
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class QyImageMessage : QySendMessageBase
	{
		// Token: 0x060001AF RID: 431 RVA: 0x00005FBD File Offset: 0x000041BD
		public QyImageMessage()
		{
			base.msgtype = "image";
		}

		// Token: 0x0400019C RID: 412
		private QyImage image = new QyImage();
	}
}
