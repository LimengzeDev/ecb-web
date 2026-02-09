using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000636 RID: 1590
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_MailMergeDest
	{
		// Token: 0x04002A45 RID: 10821
		newDocument,
		// Token: 0x04002A46 RID: 10822
		printer,
		// Token: 0x04002A47 RID: 10823
		email,
		// Token: 0x04002A48 RID: 10824
		fax
	}
}
