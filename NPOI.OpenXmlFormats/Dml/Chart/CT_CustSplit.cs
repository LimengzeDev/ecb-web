using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000101 RID: 257
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_CustSplit
	{
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00017966 File Offset: 0x00015B66
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0001796E File Offset: 0x00015B6E
		[XmlElement("secondPiePt", Order = 0)]
		public List<CT_UnsignedInt> secondPiePt
		{
			get
			{
				return this.secondPiePtField;
			}
			set
			{
				this.secondPiePtField = value;
			}
		}

		// Token: 0x0400052A RID: 1322
		private List<CT_UnsignedInt> secondPiePtField;
	}
}
