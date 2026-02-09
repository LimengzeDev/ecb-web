using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000077 RID: 119
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_HierBranchStyle
	{
		// Token: 0x040002DB RID: 731
		l,
		// Token: 0x040002DC RID: 732
		r,
		// Token: 0x040002DD RID: 733
		hang,
		// Token: 0x040002DE RID: 734
		std,
		// Token: 0x040002DF RID: 735
		init
	}
}
