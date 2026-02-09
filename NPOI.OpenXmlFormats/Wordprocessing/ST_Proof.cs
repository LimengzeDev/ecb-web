using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200062D RID: 1581
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Proof
	{
		// Token: 0x04002A1C RID: 10780
		clean,
		// Token: 0x04002A1D RID: 10781
		dirty
	}
}
