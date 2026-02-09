using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000602 RID: 1538
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = false)]
	[Serializable]
	public enum ST_BorderType
	{
		// Token: 0x040027B5 RID: 10165
		none,
		// Token: 0x040027B6 RID: 10166
		single,
		// Token: 0x040027B7 RID: 10167
		thick,
		// Token: 0x040027B8 RID: 10168
		@double,
		// Token: 0x040027B9 RID: 10169
		hairline,
		// Token: 0x040027BA RID: 10170
		dot,
		// Token: 0x040027BB RID: 10171
		dash,
		// Token: 0x040027BC RID: 10172
		dotDash,
		// Token: 0x040027BD RID: 10173
		dashDotDot,
		// Token: 0x040027BE RID: 10174
		triple,
		// Token: 0x040027BF RID: 10175
		thinThickSmall,
		// Token: 0x040027C0 RID: 10176
		thickThinSmall,
		// Token: 0x040027C1 RID: 10177
		thickBetweenThinSmall,
		// Token: 0x040027C2 RID: 10178
		thinThick,
		// Token: 0x040027C3 RID: 10179
		thickThin,
		// Token: 0x040027C4 RID: 10180
		thickBetweenThin,
		// Token: 0x040027C5 RID: 10181
		thinThickLarge,
		// Token: 0x040027C6 RID: 10182
		thickThinLarge,
		// Token: 0x040027C7 RID: 10183
		thickBetweenThinLarge,
		// Token: 0x040027C8 RID: 10184
		wave,
		// Token: 0x040027C9 RID: 10185
		doubleWave,
		// Token: 0x040027CA RID: 10186
		dashedSmall,
		// Token: 0x040027CB RID: 10187
		dashDotStroked,
		// Token: 0x040027CC RID: 10188
		threeDEmboss,
		// Token: 0x040027CD RID: 10189
		threeDEngrave,
		// Token: 0x040027CE RID: 10190
		HTMLOutset,
		// Token: 0x040027CF RID: 10191
		HTMLInset
	}
}
