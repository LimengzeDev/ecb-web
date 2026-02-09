using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities.Response
{
	// Token: 0x0200003D RID: 61
	[XmlRoot(ElementName = "xml")]
	public class ReplyImageMessage : QyResponseMessageBase
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00005E7C File Offset: 0x0000407C
		public ReplyImageMessage()
		{
			base.MsgType = ResponseMsgType.image.ToString();
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00005E9A File Offset: 0x0000409A
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00005EA2 File Offset: 0x000040A2
		[XmlElement("Content", typeof(CData))]
		public CData MediaId { get; set; }
	}
}
