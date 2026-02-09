using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000624 RID: 1572
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_CryptProv
	{
		// Token: 0x040029FA RID: 10746
		rsaAES,
		// Token: 0x040029FB RID: 10747
		rsaFull
	}
}
