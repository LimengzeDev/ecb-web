using System;
using System.Xml.Serialization;
using YunEdu.Weixin.Entities.Xml;

namespace YunEdu.Weixin.Entities.Response
{
	// Token: 0x02000040 RID: 64
	[XmlRoot(ElementName = "xml")]
	public class ReplyVideoMessage : QyResponseMessageBase
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00005F2B File Offset: 0x0000412B
		public ReplyVideoMessage()
		{
			base.MsgType = ResponseMsgType.video.ToString();
			this.Video = new QyVideoXml();
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00005F54 File Offset: 0x00004154
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00005F5C File Offset: 0x0000415C
		[XmlElement("Video")]
		public QyVideoXml Video { get; set; }
	}
}
