using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F7 RID: 1527
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_ConnectorType
	{
		// Token: 0x04002731 RID: 10033
		none,
		// Token: 0x04002732 RID: 10034
		straight,
		// Token: 0x04002733 RID: 10035
		elbow,
		// Token: 0x04002734 RID: 10036
		curved
	}
}
