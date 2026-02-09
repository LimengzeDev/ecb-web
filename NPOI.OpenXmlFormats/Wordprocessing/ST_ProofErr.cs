using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200031B RID: 795
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_ProofErr
	{
		// Token: 0x04001292 RID: 4754
		spellStart,
		// Token: 0x04001293 RID: 4755
		spellEnd,
		// Token: 0x04001294 RID: 4756
		gramStart,
		// Token: 0x04001295 RID: 4757
		gramEnd
	}
}
