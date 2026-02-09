using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002EA RID: 746
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Theme
	{
		// Token: 0x04001170 RID: 4464
		majorEastAsia,
		// Token: 0x04001171 RID: 4465
		majorBidi,
		// Token: 0x04001172 RID: 4466
		majorAscii,
		// Token: 0x04001173 RID: 4467
		majorHAnsi,
		// Token: 0x04001174 RID: 4468
		minorEastAsia,
		// Token: 0x04001175 RID: 4469
		minorBidi,
		// Token: 0x04001176 RID: 4470
		minorAscii,
		// Token: 0x04001177 RID: 4471
		minorHAnsi
	}
}
