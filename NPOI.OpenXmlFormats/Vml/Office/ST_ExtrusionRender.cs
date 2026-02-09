using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D3 RID: 1491
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_ExtrusionRender
	{
		// Token: 0x0400262F RID: 9775
		solid,
		// Token: 0x04002630 RID: 9776
		wireFrame,
		// Token: 0x04002631 RID: 9777
		boundingCube
	}
}
