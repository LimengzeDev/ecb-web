using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200034E RID: 846
	[XmlRoot("recipients", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Recipients
	{
		// Token: 0x060022EF RID: 8943 RVA: 0x0005A25E File Offset: 0x0005845E
		public CT_Recipients()
		{
			this.recipientDataField = new List<CT_RecipientData>();
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x0005A271 File Offset: 0x00058471
		// (set) Token: 0x060022F1 RID: 8945 RVA: 0x0005A279 File Offset: 0x00058479
		[XmlElement("recipientData", Order = 0)]
		public List<CT_RecipientData> recipientData
		{
			get
			{
				return this.recipientDataField;
			}
			set
			{
				this.recipientDataField = value;
			}
		}

		// Token: 0x040013BD RID: 5053
		private List<CT_RecipientData> recipientDataField;
	}
}
