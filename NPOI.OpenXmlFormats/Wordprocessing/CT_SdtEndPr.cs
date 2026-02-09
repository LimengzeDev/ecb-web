using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000339 RID: 825
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtEndPr
	{
		// Token: 0x06002288 RID: 8840 RVA: 0x00058730 File Offset: 0x00056930
		public CT_SdtEndPr()
		{
			this.itemsField = new List<CT_RPr>();
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06002289 RID: 8841 RVA: 0x00058743 File Offset: 0x00056943
		// (set) Token: 0x0600228A RID: 8842 RVA: 0x0005874B File Offset: 0x0005694B
		[XmlElement("rPr", Order = 0)]
		public List<CT_RPr> Items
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

		// Token: 0x0600228B RID: 8843 RVA: 0x00058754 File Offset: 0x00056954
		public CT_RPr AddNewRPr()
		{
			CT_RPr ct_RPr = new CT_RPr();
			this.itemsField.Add(ct_RPr);
			return ct_RPr;
		}

		// Token: 0x0400134E RID: 4942
		private List<CT_RPr> itemsField;
	}
}
