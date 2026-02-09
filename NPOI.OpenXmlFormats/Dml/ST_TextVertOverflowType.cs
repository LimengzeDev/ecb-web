using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200042F RID: 1071
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_TextVertOverflowType
	{
		// Token: 0x04001B29 RID: 6953
		overflow,
		// Token: 0x04001B2A RID: 6954
		ellipsis,
		// Token: 0x04001B2B RID: 6955
		clip
	}
}
