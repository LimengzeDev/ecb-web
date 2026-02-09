using System;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200059D RID: 1437
	public enum ObjectKind : short
	{
		// Token: 0x0400181D RID: 6173
		AxisGroup,
		// Token: 0x0400181E RID: 6174
		AttachedLabelRecord = 2,
		// Token: 0x0400181F RID: 6175
		Axis = 4,
		// Token: 0x04001820 RID: 6176
		ChartGroup,
		// Token: 0x04001821 RID: 6177
		DatRecord,
		// Token: 0x04001822 RID: 6178
		Frame,
		// Token: 0x04001823 RID: 6179
		Legend = 9,
		// Token: 0x04001824 RID: 6180
		LegendException,
		// Token: 0x04001825 RID: 6181
		Series = 12,
		// Token: 0x04001826 RID: 6182
		Sheet,
		// Token: 0x04001827 RID: 6183
		DataFormatRecord,
		// Token: 0x04001828 RID: 6184
		DropBarRecord
	}
}
