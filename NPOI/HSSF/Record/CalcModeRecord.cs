using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001C2 RID: 450
	public class CalcModeRecord : StandardRecord
	{
		// Token: 0x06000F0C RID: 3852 RVA: 0x00039DE8 File Offset: 0x00037FE8
		public CalcModeRecord()
		{
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00039DF0 File Offset: 0x00037FF0
		public CalcModeRecord(RecordInputStream in1)
		{
			this.field_1_calcmode = in1.ReadShort();
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00039E04 File Offset: 0x00038004
		public void SetCalcMode(short calcmode)
		{
			this.field_1_calcmode = calcmode;
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00039E0D File Offset: 0x0003800D
		public short GetCalcMode()
		{
			return this.field_1_calcmode;
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00039E18 File Offset: 0x00038018
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CALCMODE]\n");
			stringBuilder.Append("    .calcmode       = ").Append(StringUtil.ToHexString(this.GetCalcMode())).Append("\n");
			stringBuilder.Append("[/CALCMODE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x00039E6F File Offset: 0x0003806F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.GetCalcMode());
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00039E7D File Offset: 0x0003807D
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00039E80 File Offset: 0x00038080
		public override short Sid
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00039E84 File Offset: 0x00038084
		public override object Clone()
		{
			return new CalcModeRecord
			{
				field_1_calcmode = this.field_1_calcmode
			};
		}

		// Token: 0x040008BE RID: 2238
		public const short sid = 13;

		// Token: 0x040008BF RID: 2239
		public const short MANUAL = 0;

		// Token: 0x040008C0 RID: 2240
		public const short AUTOMATIC = 1;

		// Token: 0x040008C1 RID: 2241
		public const short AUTOMATIC_EXCEPT_TABLES = -1;

		// Token: 0x040008C2 RID: 2242
		private short field_1_calcmode;
	}
}
