using System;
using System.Xml.Serialization;
using YunEdu.Weixin.Entities.Xml;

namespace YunEdu.Weixin.Entities.Response
{
	// Token: 0x02000041 RID: 65
	[XmlRoot(ElementName = "xml")]
	public class ReplyVoiceMessage : QyResponseMessageBase
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00005F65 File Offset: 0x00004165
		public ReplyVoiceMessage()
		{
			base.MsgType = ResponseMsgType.voice.ToString();
			this.Voice = new QyVoiceXml();
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00005F8E File Offset: 0x0000418E
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00005F96 File Offset: 0x00004196
		[XmlElement("Voice")]
		public QyVoiceXml Voice { get; set; }
	}
}
