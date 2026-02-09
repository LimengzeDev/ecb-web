using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005A6 RID: 1446
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_TrueFalse
	{
		// Token: 0x04002403 RID: 9219
		f,
		// Token: 0x04002404 RID: 9220
		t,
		// Token: 0x04002405 RID: 9221
		@true,
		// Token: 0x04002406 RID: 9222
		@false
	}
}
