using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D0 RID: 720
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocParts
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x0004F8EC File Offset: 0x0004DAEC
		public CT_DocParts()
		{
			this.itemsField = new List<CT_DocPart>();
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x0004F8FF File Offset: 0x0004DAFF
		// (set) Token: 0x06001F9A RID: 8090 RVA: 0x0004F907 File Offset: 0x0004DB07
		[XmlElement("docPart", Order = 0)]
		public List<CT_DocPart> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x040010E7 RID: 4327
		private List<CT_DocPart> itemsField;
	}
}
