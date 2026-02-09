using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities.Xml
{
	// Token: 0x0200001F RID: 31
	public class QyVideoXml
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00005492 File Offset: 0x00003692
		// (set) Token: 0x060000AB RID: 171 RVA: 0x0000549A File Offset: 0x0000369A
		[XmlElement("MediaId", typeof(CData))]
		public CData MediaId { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000054A3 File Offset: 0x000036A3
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000054AB File Offset: 0x000036AB
		[XmlElement("Title", typeof(CData))]
		public CData Title { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000054B4 File Offset: 0x000036B4
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000054BC File Offset: 0x000036BC
		[XmlElement("Description", typeof(CData))]
		public CData Description { get; set; }
	}
}
