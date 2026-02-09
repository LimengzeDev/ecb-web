using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200061E RID: 1566
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_BrType
	{
		// Token: 0x04002969 RID: 10601
		page,
		// Token: 0x0400296A RID: 10602
		column,
		// Token: 0x0400296B RID: 10603
		textWrapping
	}
}
