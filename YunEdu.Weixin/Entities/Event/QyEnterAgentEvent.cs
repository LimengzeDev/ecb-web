using System;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities.Event
{
	// Token: 0x0200001D RID: 29
	[XmlRoot(ElementName = "xml")]
	public class QyEnterAgentEvent : QyEventBase
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000542D File Offset: 0x0000362D
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00005435 File Offset: 0x00003635
		[XmlElement("EventKey", typeof(CData))]
		public CData EventKey { get; set; }
	}
}
