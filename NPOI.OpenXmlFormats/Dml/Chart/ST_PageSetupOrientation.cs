using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200008C RID: 140
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_PageSetupOrientation
	{
		// Token: 0x04000330 RID: 816
		@default,
		// Token: 0x04000331 RID: 817
		portrait,
		// Token: 0x04000332 RID: 818
		landscape
	}
}
