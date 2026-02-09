using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200005B RID: 91
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_ConstraintRelationship
	{
		// Token: 0x0400022D RID: 557
		self,
		// Token: 0x0400022E RID: 558
		ch,
		// Token: 0x0400022F RID: 559
		des
	}
}
