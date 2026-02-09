using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000060 RID: 96
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_AxisType
	{
		// Token: 0x04000251 RID: 593
		self,
		// Token: 0x04000252 RID: 594
		ch,
		// Token: 0x04000253 RID: 595
		des,
		// Token: 0x04000254 RID: 596
		desOrSelf,
		// Token: 0x04000255 RID: 597
		par,
		// Token: 0x04000256 RID: 598
		ancst,
		// Token: 0x04000257 RID: 599
		ancstOrSelf,
		// Token: 0x04000258 RID: 600
		followSib,
		// Token: 0x04000259 RID: 601
		precedSib,
		// Token: 0x0400025A RID: 602
		follow,
		// Token: 0x0400025B RID: 603
		preced,
		// Token: 0x0400025C RID: 604
		root,
		// Token: 0x0400025D RID: 605
		none
	}
}
