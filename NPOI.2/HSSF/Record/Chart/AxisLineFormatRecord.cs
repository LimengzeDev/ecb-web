using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001B8 RID: 440
	public class AxisLineFormatRecord : StandardRecord
	{
		// Token: 0x060010CA RID: 4298 RVA: 0x0002CAD3 File Offset: 0x0002ACD3
		public AxisLineFormatRecord()
		{
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0002CADB File Offset: 0x0002ACDB
		public AxisLineFormatRecord(RecordInputStream in1)
		{
			this.field_1_axisType = in1.ReadShort();
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0002CAF0 File Offset: 0x0002ACF0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXISLINEFORMAT]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.AxisType)).Append(" (").Append(this.AxisType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXISLINEFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0002CB72 File Offset: 0x0002AD72
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_axisType);
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0002CB80 File Offset: 0x0002AD80
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0002CB83 File Offset: 0x0002AD83
		public override short Sid
		{
			get
			{
				return 4129;
			}
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0002CB8C File Offset: 0x0002AD8C
		public override object Clone()
		{
			return new AxisLineFormatRecord
			{
				field_1_axisType = this.field_1_axisType
			};
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0002CBAC File Offset: 0x0002ADAC
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0002CBB4 File Offset: 0x0002ADB4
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

		// Token: 0x04000750 RID: 1872
		public const short sid = 4129;

		// Token: 0x04000751 RID: 1873
		private short field_1_axisType;

		// Token: 0x04000752 RID: 1874
		public static short AXIS_TYPE_AXIS_LINE = 0;

		// Token: 0x04000753 RID: 1875
		public static short AXIS_TYPE_MAJOR_GRID_LINE = 1;

		// Token: 0x04000754 RID: 1876
		public static short AXIS_TYPE_MINOR_GRID_LINE = 2;

		// Token: 0x04000755 RID: 1877
		public static short AXIS_TYPE_WALLS_OR_FLOOR = 3;
	}
}
