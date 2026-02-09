using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000365 RID: 869
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TargetScreenSz
	{
		// Token: 0x04001440 RID: 5184
		[XmlEnum("544x376")]
		Item544x376,
		// Token: 0x04001441 RID: 5185
		[XmlEnum("640x480")]
		Item640x480,
		// Token: 0x04001442 RID: 5186
		[XmlEnum("720x512")]
		Item720x512,
		// Token: 0x04001443 RID: 5187
		[XmlEnum("800x600")]
		Item800x600,
		// Token: 0x04001444 RID: 5188
		[XmlEnum("1024x768")]
		Item1024x768,
		// Token: 0x04001445 RID: 5189
		[XmlEnum("1152x882")]
		Item1152x882,
		// Token: 0x04001446 RID: 5190
		[XmlEnum("1152x900")]
		Item1152x900,
		// Token: 0x04001447 RID: 5191
		[XmlEnum("1280x1024")]
		Item1280x1024,
		// Token: 0x04001448 RID: 5192
		[XmlEnum("1600x1200")]
		Item1600x1200,
		// Token: 0x04001449 RID: 5193
		[XmlEnum("1800x1440")]
		Item1800x1440,
		// Token: 0x0400144A RID: 5194
		[XmlEnum("1920x1200")]
		Item1920x1200
	}
}
