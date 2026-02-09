using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200062F RID: 1583
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_DocType
	{
		// Token: 0x04002A20 RID: 10784
		notSpecified,
		// Token: 0x04002A21 RID: 10785
		letter,
		// Token: 0x04002A22 RID: 10786
		eMail
	}
}
