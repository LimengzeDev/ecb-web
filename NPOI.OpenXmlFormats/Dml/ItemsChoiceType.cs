using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000407 RID: 1031
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType
	{
		// Token: 0x04001A42 RID: 6722
		arcTo,
		// Token: 0x04001A43 RID: 6723
		close,
		// Token: 0x04001A44 RID: 6724
		cubicBezTo,
		// Token: 0x04001A45 RID: 6725
		lnTo,
		// Token: 0x04001A46 RID: 6726
		moveTo,
		// Token: 0x04001A47 RID: 6727
		quadBezTo
	}
}
