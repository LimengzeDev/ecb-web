using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001CC RID: 460
	public class AxisRecord : StandardRecord
	{
		// Token: 0x06001002 RID: 4098 RVA: 0x0003C6B9 File Offset: 0x0003A8B9
		public AxisRecord()
		{
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0003C6C4 File Offset: 0x0003A8C4
		public AxisRecord(RecordInputStream in1)
		{
			this.field_1_axisType = in1.ReadShort();
			this.field_2_reserved1 = in1.ReadInt();
			this.field_3_reserved2 = in1.ReadInt();
			this.field_4_reserved3 = in1.ReadInt();
			this.field_5_reserved4 = in1.ReadInt();
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0003C714 File Offset: 0x0003A914
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXIS]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.AxisType)).Append(" (").Append(this.AxisType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved1            = ").Append("0x").Append(HexDump.ToHex(this.Reserved1)).Append(" (").Append(this.Reserved1).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved2            = ").Append("0x").Append(HexDump.ToHex(this.Reserved2)).Append(" (").Append(this.Reserved2).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved3            = ").Append("0x").Append(HexDump.ToHex(this.Reserved3)).Append(" (").Append(this.Reserved3).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved4            = ").Append("0x").Append(HexDump.ToHex(this.Reserved4)).Append(" (").Append(this.Reserved4).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXIS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0003C8DA File Offset: 0x0003AADA
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_axisType);
			out1.WriteInt(this.field_2_reserved1);
			out1.WriteInt(this.field_3_reserved2);
			out1.WriteInt(this.field_4_reserved3);
			out1.WriteInt(this.field_5_reserved4);
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x0003C918 File Offset: 0x0003AB18
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0003C91C File Offset: 0x0003AB1C
		public override short Sid
		{
			get
			{
				return 4125;
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0003C924 File Offset: 0x0003AB24
		public override object Clone()
		{
			return new AxisRecord
			{
				field_1_axisType = this.field_1_axisType,
				field_2_reserved1 = this.field_2_reserved1,
				field_3_reserved2 = this.field_3_reserved2,
				field_4_reserved3 = this.field_4_reserved3,
				field_5_reserved4 = this.field_5_reserved4
			};
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0003C974 File Offset: 0x0003AB74
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x0003C97C File Offset: 0x0003AB7C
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

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0003C985 File Offset: 0x0003AB85
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x0003C98D File Offset: 0x0003AB8D
		public int Reserved1
		{
			get
			{
				return this.field_2_reserved1;
			}
			set
			{
				this.field_2_reserved1 = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0003C996 File Offset: 0x0003AB96
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x0003C99E File Offset: 0x0003AB9E
		public int Reserved2
		{
			get
			{
				return this.field_3_reserved2;
			}
			set
			{
				this.field_3_reserved2 = value;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0003C9A7 File Offset: 0x0003ABA7
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x0003C9AF File Offset: 0x0003ABAF
		public int Reserved3
		{
			get
			{
				return this.field_4_reserved3;
			}
			set
			{
				this.field_4_reserved3 = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0003C9B8 File Offset: 0x0003ABB8
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0003C9C0 File Offset: 0x0003ABC0
		public int Reserved4
		{
			get
			{
				return this.field_5_reserved4;
			}
			set
			{
				this.field_5_reserved4 = value;
			}
		}

		// Token: 0x0400094D RID: 2381
		public const short sid = 4125;

		// Token: 0x0400094E RID: 2382
		public const short AXIS_TYPE_CATEGORY_OR_X_AXIS = 0;

		// Token: 0x0400094F RID: 2383
		public const short AXIS_TYPE_VALUE_AXIS = 1;

		// Token: 0x04000950 RID: 2384
		public const short AXIS_TYPE_SERIES_AXIS = 2;

		// Token: 0x04000951 RID: 2385
		private short field_1_axisType;

		// Token: 0x04000952 RID: 2386
		private int field_2_reserved1;

		// Token: 0x04000953 RID: 2387
		private int field_3_reserved2;

		// Token: 0x04000954 RID: 2388
		private int field_4_reserved3;

		// Token: 0x04000955 RID: 2389
		private int field_5_reserved4;
	}
}
