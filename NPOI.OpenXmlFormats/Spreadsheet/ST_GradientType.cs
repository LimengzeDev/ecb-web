using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A7 RID: 1191
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_GradientType
	{
		// Token: 0x04001E10 RID: 7696
		NONE,
		// Token: 0x04001E11 RID: 7697
		linear,
		// Token: 0x04001E12 RID: 7698
		path
	}
}
