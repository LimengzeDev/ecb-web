using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities.Response
{
	// Token: 0x0200003F RID: 63
	[XmlRoot(ElementName = "xml")]
	public class ReplyTextMessage : QyResponseMessageBase
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00005EFC File Offset: 0x000040FC
		public ReplyTextMessage()
		{
			base.MsgType = ResponseMsgType.text.ToString();
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00005F1A File Offset: 0x0000411A
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00005F22 File Offset: 0x00004122
		[XmlElement("Content", typeof(CData))]
		public CData Content { get; set; }
	}
}
