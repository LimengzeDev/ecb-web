using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000049 RID: 73
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_CxnType
	{
		// Token: 0x0400016C RID: 364
		parOf,
		// Token: 0x0400016D RID: 365
		presOf,
		// Token: 0x0400016E RID: 366
		presParOf,
		// Token: 0x0400016F RID: 367
		unknownRelationship
	}
}
