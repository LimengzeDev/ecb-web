using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using YunEdu.Weixin.Entities.Xml;

namespace YunEdu.Weixin.Entities.Response
{
	// Token: 0x0200003E RID: 62
	[XmlRoot(ElementName = "xml")]
	public class ReplyNewsMessage : QyResponseMessageBase
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x00005EAB File Offset: 0x000040AB
		public ReplyNewsMessage()
		{
			base.MsgType = ResponseMsgType.news.ToString();
			this.Articles = new List<QyArticleXml>();
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00005ED4 File Offset: 0x000040D4
		[XmlElement("ArticleCount")]
		public int ArticleCount
		{
			get
			{
				if (this.Articles != null)
				{
					return this.Articles.Count;
				}
				return 0;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00005EEB File Offset: 0x000040EB
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00005EF3 File Offset: 0x000040F3
		[XmlArray("Articles")]
		[XmlArrayItem("item")]
		public List<QyArticleXml> Articles { get; set; }
	}
}
