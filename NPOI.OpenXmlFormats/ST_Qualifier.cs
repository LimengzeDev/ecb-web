using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000563 RID: 1379
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_Qualifier
	{
		// Token: 0x040022C5 RID: 8901
		doubleQuote,
		// Token: 0x040022C6 RID: 8902
		singleQuote,
		// Token: 0x040022C7 RID: 8903
		none
	}
}
