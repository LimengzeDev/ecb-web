using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000DF RID: 223
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_ErrValType
	{
		// Token: 0x040004AD RID: 1197
		cust,
		// Token: 0x040004AE RID: 1198
		fixedVal,
		// Token: 0x040004AF RID: 1199
		percentage,
		// Token: 0x040004B0 RID: 1200
		stdDev,
		// Token: 0x040004B1 RID: 1201
		stdErr
	}
}
