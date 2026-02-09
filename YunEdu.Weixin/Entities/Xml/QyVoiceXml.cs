using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities.Xml
{
	// Token: 0x02000020 RID: 32
	public class QyVoiceXml
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000054CD File Offset: 0x000036CD
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000054D5 File Offset: 0x000036D5
		[XmlElement("MediaId", typeof(CData))]
		public CData MediaId { get; set; }
	}
}
