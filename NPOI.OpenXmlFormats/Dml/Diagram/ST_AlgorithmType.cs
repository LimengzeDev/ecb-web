using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000055 RID: 85
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_AlgorithmType
	{
		// Token: 0x040001C5 RID: 453
		composite,
		// Token: 0x040001C6 RID: 454
		conn,
		// Token: 0x040001C7 RID: 455
		cycle,
		// Token: 0x040001C8 RID: 456
		hierChild,
		// Token: 0x040001C9 RID: 457
		hierRoot,
		// Token: 0x040001CA RID: 458
		pyra,
		// Token: 0x040001CB RID: 459
		lin,
		// Token: 0x040001CC RID: 460
		sp,
		// Token: 0x040001CD RID: 461
		tx,
		// Token: 0x040001CE RID: 462
		snake
	}
}
