using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003AE RID: 942
	public class CategorySeriesAxisRecord : StandardRecord
	{
		// Token: 0x0600221F RID: 8735 RVA: 0x00063A79 File Offset: 0x00061C79
		public CategorySeriesAxisRecord()
		{
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x00063AA8 File Offset: 0x00061CA8
		public CategorySeriesAxisRecord(RecordInputStream in1)
		{
			this.field_1_crossingPoint = in1.ReadShort();
			this.field_2_labelFrequency = in1.ReadShort();
			this.field_3_tickMarkFrequency = in1.ReadShort();
			this.field_4_options = in1.ReadShort();
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x00063B10 File Offset: 0x00061D10
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CATSERRANGE]\n");
			stringBuilder.Append("    .crossingPoint        = ").Append("0x").Append(HexDump.ToHex(this.CrossingPoint)).Append(" (").Append(this.CrossingPoint).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .labelFrequency       = ").Append("0x").Append(HexDump.ToHex(this.LabelFrequency)).Append(" (").Append(this.LabelFrequency).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .tickMarkFrequency    = ").Append("0x").Append(HexDump.ToHex(this.TickMarkFrequency)).Append(" (").Append(this.TickMarkFrequency).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .valueAxisCrossing        = ").Append(this.IsValueAxisCrossing).Append('\n');
			stringBuilder.Append("         .crossesFarRight          = ").Append(this.IsCrossesFarRight).Append('\n');
			stringBuilder.Append("         .reversed                 = ").Append(this.IsReversed).Append('\n');
			stringBuilder.Append("[/CATSERRANGE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x00063CDF File Offset: 0x00061EDF
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_crossingPoint);
			out1.WriteShort((int)this.field_2_labelFrequency);
			out1.WriteShort((int)this.field_3_tickMarkFrequency);
			out1.WriteShort((int)this.field_4_options);
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x00063D11 File Offset: 0x00061F11
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x00063D14 File Offset: 0x00061F14
		public override short Sid
		{
			get
			{
				return 4128;
			}
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x00063D1C File Offset: 0x00061F1C
		public override object Clone()
		{
			return new CategorySeriesAxisRecord
			{
				field_1_crossingPoint = this.field_1_crossingPoint,
				field_2_labelFrequency = this.field_2_labelFrequency,
				field_3_tickMarkFrequency = this.field_3_tickMarkFrequency,
				field_4_options = this.field_4_options
			};
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x00063D60 File Offset: 0x00061F60
		// (set) Token: 0x06002227 RID: 8743 RVA: 0x00063D68 File Offset: 0x00061F68
		public short CrossingPoint
		{
			get
			{
				return this.field_1_crossingPoint;
			}
			set
			{
				this.field_1_crossingPoint = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002228 RID: 8744 RVA: 0x00063D71 File Offset: 0x00061F71
		// (set) Token: 0x06002229 RID: 8745 RVA: 0x00063D79 File Offset: 0x00061F79
		public short LabelFrequency
		{
			get
			{
				return this.field_2_labelFrequency;
			}
			set
			{
				this.field_2_labelFrequency = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x00063D82 File Offset: 0x00061F82
		// (set) Token: 0x0600222B RID: 8747 RVA: 0x00063D8A File Offset: 0x00061F8A
		public short TickMarkFrequency
		{
			get
			{
				return this.field_3_tickMarkFrequency;
			}
			set
			{
				this.field_3_tickMarkFrequency = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x0600222C RID: 8748 RVA: 0x00063D93 File Offset: 0x00061F93
		// (set) Token: 0x0600222D RID: 8749 RVA: 0x00063D9B File Offset: 0x00061F9B
		public short Options
		{
			get
			{
				return this.field_4_options;
			}
			set
			{
				this.field_4_options = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x00063DA4 File Offset: 0x00061FA4
		// (set) Token: 0x0600222F RID: 8751 RVA: 0x00063DB7 File Offset: 0x00061FB7
		public bool IsValueAxisCrossing
		{
			get
			{
				return this.valueAxisCrossing.IsSet((int)this.field_4_options);
			}
			set
			{
				this.field_4_options = this.valueAxisCrossing.SetShortBoolean(this.field_4_options, value);
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x00063DD1 File Offset: 0x00061FD1
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x00063DE4 File Offset: 0x00061FE4
		public bool IsCrossesFarRight
		{
			get
			{
				return this.crossesFarRight.IsSet((int)this.field_4_options);
			}
			set
			{
				this.field_4_options = this.crossesFarRight.SetShortBoolean(this.field_4_options, value);
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x00063DFE File Offset: 0x00061FFE
		// (set) Token: 0x06002233 RID: 8755 RVA: 0x00063E11 File Offset: 0x00062011
		public bool IsReversed
		{
			get
			{
				return this.reversed.IsSet((int)this.field_4_options);
			}
			set
			{
				this.field_4_options = this.reversed.SetShortBoolean(this.field_4_options, value);
			}
		}

		// Token: 0x0400101F RID: 4127
		public const short sid = 4128;

		// Token: 0x04001020 RID: 4128
		private short field_1_crossingPoint;

		// Token: 0x04001021 RID: 4129
		private short field_2_labelFrequency;

		// Token: 0x04001022 RID: 4130
		private short field_3_tickMarkFrequency;

		// Token: 0x04001023 RID: 4131
		private short field_4_options;

		// Token: 0x04001024 RID: 4132
		private BitField valueAxisCrossing = BitFieldFactory.GetInstance(1);

		// Token: 0x04001025 RID: 4133
		private BitField crossesFarRight = BitFieldFactory.GetInstance(2);

		// Token: 0x04001026 RID: 4134
		private BitField reversed = BitFieldFactory.GetInstance(4);
	}
}
