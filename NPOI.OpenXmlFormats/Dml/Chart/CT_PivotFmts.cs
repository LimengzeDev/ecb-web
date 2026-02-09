using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000103 RID: 259
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_PivotFmts
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00017998 File Offset: 0x00015B98
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x000179A0 File Offset: 0x00015BA0
		[XmlElement("pivotFmt", Order = 0)]
		public List<CT_PivotFmt> pivotFmt
		{
			get
			{
				return this.pivotFmtField;
			}
			set
			{
				this.pivotFmtField = value;
			}
		}

		// Token: 0x0400052C RID: 1324
		private List<CT_PivotFmt> pivotFmtField;
	}
}
