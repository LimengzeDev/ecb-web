using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Spreadsheet
{
	// Token: 0x02000600 RID: 1536
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:excel")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:excel", IsNullable = false)]
	[Serializable]
	public enum ST_ObjectType
	{
		// Token: 0x0400279C RID: 10140
		Button,
		// Token: 0x0400279D RID: 10141
		Checkbox,
		// Token: 0x0400279E RID: 10142
		Dialog,
		// Token: 0x0400279F RID: 10143
		Drop,
		// Token: 0x040027A0 RID: 10144
		Edit,
		// Token: 0x040027A1 RID: 10145
		GBox,
		// Token: 0x040027A2 RID: 10146
		Label,
		// Token: 0x040027A3 RID: 10147
		LineA,
		// Token: 0x040027A4 RID: 10148
		List,
		// Token: 0x040027A5 RID: 10149
		Movie,
		// Token: 0x040027A6 RID: 10150
		Note,
		// Token: 0x040027A7 RID: 10151
		Pict,
		// Token: 0x040027A8 RID: 10152
		Radio,
		// Token: 0x040027A9 RID: 10153
		RectA,
		// Token: 0x040027AA RID: 10154
		Scroll,
		// Token: 0x040027AB RID: 10155
		Spin,
		// Token: 0x040027AC RID: 10156
		Shape,
		// Token: 0x040027AD RID: 10157
		Group,
		// Token: 0x040027AE RID: 10158
		Rect
	}
}
