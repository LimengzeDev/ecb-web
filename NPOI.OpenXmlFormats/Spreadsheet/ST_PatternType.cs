using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000285 RID: 645
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_PatternType
	{
		// Token: 0x04000EDB RID: 3803
		none,
		// Token: 0x04000EDC RID: 3804
		solid,
		// Token: 0x04000EDD RID: 3805
		mediumGray,
		// Token: 0x04000EDE RID: 3806
		darkGray,
		// Token: 0x04000EDF RID: 3807
		lightGray,
		// Token: 0x04000EE0 RID: 3808
		darkHorizontal,
		// Token: 0x04000EE1 RID: 3809
		darkVertical,
		// Token: 0x04000EE2 RID: 3810
		darkDown,
		// Token: 0x04000EE3 RID: 3811
		darkUp,
		// Token: 0x04000EE4 RID: 3812
		darkGrid,
		// Token: 0x04000EE5 RID: 3813
		darkTrellis,
		// Token: 0x04000EE6 RID: 3814
		lightHorizontal,
		// Token: 0x04000EE7 RID: 3815
		lightVertical,
		// Token: 0x04000EE8 RID: 3816
		lightDown,
		// Token: 0x04000EE9 RID: 3817
		lightUp,
		// Token: 0x04000EEA RID: 3818
		lightGrid,
		// Token: 0x04000EEB RID: 3819
		lightTrellis,
		// Token: 0x04000EEC RID: 3820
		gray125,
		// Token: 0x04000EED RID: 3821
		gray0625
	}
}
