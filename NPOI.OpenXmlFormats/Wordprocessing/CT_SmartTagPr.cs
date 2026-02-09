using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C9 RID: 713
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SmartTagPr
	{
		// Token: 0x06001F6B RID: 8043 RVA: 0x0004E63D File Offset: 0x0004C83D
		public CT_SmartTagPr()
		{
			this.attrField = new List<CT_Attr>();
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x0004E650 File Offset: 0x0004C850
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x0004E658 File Offset: 0x0004C858
		[XmlElement("attr", Order = 0)]
		public List<CT_Attr> attr
		{
			get
			{
				return this.attrField;
			}
			set
			{
				this.attrField = value;
			}
		}

		// Token: 0x040010A4 RID: 4260
		private List<CT_Attr> attrField;
	}
}
