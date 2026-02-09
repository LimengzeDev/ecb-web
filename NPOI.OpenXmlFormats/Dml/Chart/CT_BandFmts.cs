using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000102 RID: 258
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_BandFmts
	{
		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0001797F File Offset: 0x00015B7F
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x00017987 File Offset: 0x00015B87
		[XmlElement("bandFmt", Order = 0)]
		public List<CT_BandFmt> bandFmt
		{
			get
			{
				return this.bandFmtField;
			}
			set
			{
				this.bandFmtField = value;
			}
		}

		// Token: 0x0400052B RID: 1323
		private List<CT_BandFmt> bandFmtField;
	}
}
