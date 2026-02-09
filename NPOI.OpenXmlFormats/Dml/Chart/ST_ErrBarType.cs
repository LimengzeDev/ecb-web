using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000DD RID: 221
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_ErrBarType
	{
		// Token: 0x040004A8 RID: 1192
		both,
		// Token: 0x040004A9 RID: 1193
		minus,
		// Token: 0x040004AA RID: 1194
		plus
	}
}
