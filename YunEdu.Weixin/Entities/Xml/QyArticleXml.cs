using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities.Xml
{
	// Token: 0x0200001E RID: 30
	public class QyArticleXml
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00005446 File Offset: 0x00003646
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000544E File Offset: 0x0000364E
		[XmlElement("Title", typeof(CData))]
		public CData Title { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005457 File Offset: 0x00003657
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x0000545F File Offset: 0x0000365F
		[XmlElement("Description", typeof(CData))]
		public CData Description { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00005468 File Offset: 0x00003668
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00005470 File Offset: 0x00003670
		[XmlElement("PicUrl", typeof(CData))]
		public CData PicUrl { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005479 File Offset: 0x00003679
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005481 File Offset: 0x00003681
		[XmlElement("Url", typeof(CData))]
		public CData Url { get; set; }
	}
}
