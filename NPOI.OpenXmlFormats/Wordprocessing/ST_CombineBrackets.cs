using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000357 RID: 855
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_CombineBrackets
	{
		// Token: 0x04001404 RID: 5124
		none,
		// Token: 0x04001405 RID: 5125
		round,
		// Token: 0x04001406 RID: 5126
		square,
		// Token: 0x04001407 RID: 5127
		angle,
		// Token: 0x04001408 RID: 5128
		curly
	}
}
