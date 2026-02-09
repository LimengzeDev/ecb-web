using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200004A RID: 74
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_PtType
	{
		// Token: 0x04000171 RID: 369
		node,
		// Token: 0x04000172 RID: 370
		asst,
		// Token: 0x04000173 RID: 371
		doc,
		// Token: 0x04000174 RID: 372
		pres,
		// Token: 0x04000175 RID: 373
		parTrans,
		// Token: 0x04000176 RID: 374
		sibTrans
	}
}
