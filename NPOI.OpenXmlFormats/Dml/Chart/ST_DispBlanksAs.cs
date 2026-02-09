using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000092 RID: 146
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_DispBlanksAs
	{
		// Token: 0x0400034A RID: 842
		span,
		// Token: 0x0400034B RID: 843
		gap,
		// Token: 0x0400034C RID: 844
		zero
	}
}
