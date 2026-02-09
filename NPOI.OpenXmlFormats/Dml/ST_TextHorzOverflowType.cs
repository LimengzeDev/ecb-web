using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000430 RID: 1072
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_TextHorzOverflowType
	{
		// Token: 0x04001B2D RID: 6957
		overflow,
		// Token: 0x04001B2E RID: 6958
		clip
	}
}
