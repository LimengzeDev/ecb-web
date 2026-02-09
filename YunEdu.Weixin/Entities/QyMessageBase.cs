using System;
using System.Xml.Serialization;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Entities
{
	// Token: 0x0200001A RID: 26
	[XmlRoot(ElementName = "xml")]
	public class QyMessageBase
	{
		// Token: 0x0600008F RID: 143 RVA: 0x0000539F File Offset: 0x0000359F
		public QyMessageBase()
		{
			this.CreateTime = DateTime.Now.DateTimeToInt();
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000053B7 File Offset: 0x000035B7
		// (set) Token: 0x06000091 RID: 145 RVA: 0x000053BF File Offset: 0x000035BF
		[XmlElement("ToUserName", typeof(CData))]
		public CData ToUserName { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000053C8 File Offset: 0x000035C8
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000053D0 File Offset: 0x000035D0
		[XmlElement("FromUserName", typeof(CData))]
		public CData FromUserName { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000053D9 File Offset: 0x000035D9
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000053E1 File Offset: 0x000035E1
		[XmlElement("CreateTime")]
		public int CreateTime { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000053EA File Offset: 0x000035EA
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000053F2 File Offset: 0x000035F2
		[XmlElement("MsgType", typeof(CData))]
		public CData MsgType { get; set; }
	}
}
