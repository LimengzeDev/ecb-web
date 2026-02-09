using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000100 RID: 256
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Lvl
	{
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0001794D File Offset: 0x00015B4D
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x00017955 File Offset: 0x00015B55
		[XmlElement("pt", Order = 0)]
		public List<CT_StrVal> pt
		{
			get
			{
				return this.ptField;
			}
			set
			{
				this.ptField = value;
			}
		}

		// Token: 0x04000529 RID: 1321
		private List<CT_StrVal> ptField;
	}
}
