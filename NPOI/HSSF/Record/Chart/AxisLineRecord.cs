using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000049 RID: 73
	public class AxisLineRecord : StandardRecord
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00008A49 File Offset: 0x00006C49
		public AxisLineRecord()
		{
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00008A51 File Offset: 0x00006C51
		public AxisLineRecord(RecordInputStream in1)
		{
			this.field_1_axisType = in1.ReadShort();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00008A68 File Offset: 0x00006C68
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXISLINEFORMAT]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.AxisType)).Append(" (").Append(this.AxisType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXISLINEFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00008AEA File Offset: 0x00006CEA
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_axisType);
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00008AF8 File Offset: 0x00006CF8
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00008AFB File Offset: 0x00006CFB
		public override short Sid
		{
			get
			{
				return 4129;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00008B04 File Offset: 0x00006D04
		public override object Clone()
		{
			return new AxisLineRecord
			{
				field_1_axisType = this.field_1_axisType
			};
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00008B24 File Offset: 0x00006D24
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00008B2C File Offset: 0x00006D2C
		public short AxisType
		{
			get
			{
				return this.field_1_axisType;
			}
			set
			{
				this.field_1_axisType = value;
			}
		}

		// Token: 0x04000146 RID: 326
		public const short sid = 4129;

		// Token: 0x04000147 RID: 327
		public const short AXIS_TYPE_AXIS_LINE = 0;

		// Token: 0x04000148 RID: 328
		public const short AXIS_TYPE_MAJOR_GRID_LINE = 1;

		// Token: 0x04000149 RID: 329
		public const short AXIS_TYPE_MINOR_GRID_LINE = 2;

		// Token: 0x0400014A RID: 330
		public const short AXIS_TYPE_WALLS_OR_FLOOR = 3;

		// Token: 0x0400014B RID: 331
		private short field_1_axisType;
	}
}
