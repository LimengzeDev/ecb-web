using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities
{
	// Token: 0x0200001B RID: 27
	[XmlRoot(ElementName = "xml")]
	public class QyEventBase : QyMessageBase
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000053FB File Offset: 0x000035FB
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00005403 File Offset: 0x00003603
		[XmlElement("Event", typeof(CData))]
		public CData Event { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000540C File Offset: 0x0000360C
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00005414 File Offset: 0x00003614
		[XmlElement("AgentID")]
		public string AgentID { get; set; }
	}
}
