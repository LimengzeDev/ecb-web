using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002EC RID: 748
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_FFTextType
	{
		// Token: 0x0400117A RID: 4474
		regular,
		// Token: 0x0400117B RID: 4475
		number,
		// Token: 0x0400117C RID: 4476
		date,
		// Token: 0x0400117D RID: 4477
		currentTime,
		// Token: 0x0400117E RID: 4478
		currentDate,
		// Token: 0x0400117F RID: 4479
		calculated
	}
}
