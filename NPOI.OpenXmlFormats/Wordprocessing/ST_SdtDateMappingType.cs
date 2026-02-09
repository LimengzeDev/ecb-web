using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200033E RID: 830
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_SdtDateMappingType
	{
		// Token: 0x04001377 RID: 4983
		text,
		// Token: 0x04001378 RID: 4984
		date,
		// Token: 0x04001379 RID: 4985
		dateTime
	}
}
