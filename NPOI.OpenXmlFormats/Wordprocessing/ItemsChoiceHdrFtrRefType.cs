using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200035E RID: 862
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceHdrFtrRefType
	{
		// Token: 0x04001426 RID: 5158
		footerReference,
		// Token: 0x04001427 RID: 5159
		headerReference
	}
}
