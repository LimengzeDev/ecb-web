using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000634 RID: 1588
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_MailMergeDataType
	{
		// Token: 0x04002A3D RID: 10813
		textFile,
		// Token: 0x04002A3E RID: 10814
		database,
		// Token: 0x04002A3F RID: 10815
		spreadsheet,
		// Token: 0x04002A40 RID: 10816
		query,
		// Token: 0x04002A41 RID: 10817
		odbc,
		// Token: 0x04002A42 RID: 10818
		native
	}
}
