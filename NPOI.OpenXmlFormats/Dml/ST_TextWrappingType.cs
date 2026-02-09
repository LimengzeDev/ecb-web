using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000432 RID: 1074
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TextWrappingType
	{
		// Token: 0x04001B38 RID: 6968
		none,
		// Token: 0x04001B39 RID: 6969
		square
	}
}
