using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000346 RID: 838
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Tabs
	{
		// Token: 0x060022D7 RID: 8919 RVA: 0x00059EF7 File Offset: 0x000580F7
		public CT_Tabs()
		{
			this.tabField = new List<CT_TabStop>();
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060022D8 RID: 8920 RVA: 0x00059F0A File Offset: 0x0005810A
		// (set) Token: 0x060022D9 RID: 8921 RVA: 0x00059F12 File Offset: 0x00058112
		[XmlElement("tab", Order = 0)]
		public List<CT_TabStop> tab
		{
			get
			{
				return this.tabField;
			}
			set
			{
				this.tabField = value;
			}
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x00059F1C File Offset: 0x0005811C
		public CT_TabStop AddNewTab()
		{
			CT_TabStop ct_TabStop = new CT_TabStop();
			this.tabField.Add(ct_TabStop);
			return ct_TabStop;
		}

		// Token: 0x04001399 RID: 5017
		private List<CT_TabStop> tabField;
	}
}
