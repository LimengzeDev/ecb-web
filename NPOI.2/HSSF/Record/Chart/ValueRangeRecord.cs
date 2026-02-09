using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200003E RID: 62
	public class ValueRangeRecord : StandardRecord
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x000056B4 File Offset: 0x000038B4
		public ValueRangeRecord()
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00005740 File Offset: 0x00003940
		public ValueRangeRecord(RecordInputStream in1)
		{
			this.field_1_minimumAxisValue = in1.ReadDouble();
			this.field_2_maximumAxisValue = in1.ReadDouble();
			this.field_3_majorIncrement = in1.ReadDouble();
			this.field_4_minorIncrement = in1.ReadDouble();
			this.field_5_categoryAxisCross = in1.ReadDouble();
			this.field_6_options = in1.ReadShort();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00005814 File Offset: 0x00003A14
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[VALUERANGE]\n");
			stringBuilder.Append("    .minimumAxisValue     = ").Append(" (").Append(this.MinimumAxisValue).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .maximumAxisValue     = ").Append(" (").Append(this.MaximumAxisValue).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .majorIncrement       = ").Append(" (").Append(this.MajorIncrement).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .minorIncrement       = ").Append(" (").Append(this.MinorIncrement).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .categoryAxisCross    = ").Append(" (").Append(this.CategoryAxisCross).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .automaticMinimum         = ").Append(this.IsAutomaticMinimum).Append('\n');
			stringBuilder.Append("         .automaticMaximum         = ").Append(this.IsAutomaticMaximum).Append('\n');
			stringBuilder.Append("         .automaticMajor           = ").Append(this.IsAutomaticMajor).Append('\n');
			stringBuilder.Append("         .automaticMinor           = ").Append(this.IsAutomaticMinor).Append('\n');
			stringBuilder.Append("         .automaticCategoryCrossing     = ").Append(this.IsAutomaticCategoryCrossing).Append('\n');
			stringBuilder.Append("         .logarithmicScale         = ").Append(this.IsLogarithmicScale).Append('\n');
			stringBuilder.Append("         .valuesInReverse          = ").Append(this.IsValuesInReverse).Append('\n');
			stringBuilder.Append("         .crossCategoryAxisAtMaximum     = ").Append(this.IsCrossCategoryAxisAtMaximum).Append('\n');
			stringBuilder.Append("         .reserved                 = ").Append(this.IsReserved).Append('\n');
			stringBuilder.Append("[/VALUERANGE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00005AB8 File Offset: 0x00003CB8
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteDouble(this.field_1_minimumAxisValue);
			out1.WriteDouble(this.field_2_maximumAxisValue);
			out1.WriteDouble(this.field_3_majorIncrement);
			out1.WriteDouble(this.field_4_minorIncrement);
			out1.WriteDouble(this.field_5_categoryAxisCross);
			out1.WriteShort((int)this.field_6_options);
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00005B0D File Offset: 0x00003D0D
		protected override int DataSize
		{
			get
			{
				return 42;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00005B11 File Offset: 0x00003D11
		public override short Sid
		{
			get
			{
				return ValueRangeRecord.sid;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00005B18 File Offset: 0x00003D18
		public override object Clone()
		{
			return new ValueRangeRecord
			{
				field_1_minimumAxisValue = this.field_1_minimumAxisValue,
				field_2_maximumAxisValue = this.field_2_maximumAxisValue,
				field_3_majorIncrement = this.field_3_majorIncrement,
				field_4_minorIncrement = this.field_4_minorIncrement,
				field_5_categoryAxisCross = this.field_5_categoryAxisCross,
				field_6_options = this.field_6_options
			};
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00005B74 File Offset: 0x00003D74
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00005B7C File Offset: 0x00003D7C
		public double MinimumAxisValue
		{
			get
			{
				return this.field_1_minimumAxisValue;
			}
			set
			{
				this.field_1_minimumAxisValue = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00005B85 File Offset: 0x00003D85
		// (set) Token: 0x060001EA RID: 490 RVA: 0x00005B8D File Offset: 0x00003D8D
		public double MaximumAxisValue
		{
			get
			{
				return this.field_2_maximumAxisValue;
			}
			set
			{
				this.field_2_maximumAxisValue = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00005B96 File Offset: 0x00003D96
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00005B9E File Offset: 0x00003D9E
		public double MajorIncrement
		{
			get
			{
				return this.field_3_majorIncrement;
			}
			set
			{
				this.field_3_majorIncrement = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00005BA7 File Offset: 0x00003DA7
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00005BAF File Offset: 0x00003DAF
		public double MinorIncrement
		{
			get
			{
				return this.field_4_minorIncrement;
			}
			set
			{
				this.field_4_minorIncrement = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00005BB8 File Offset: 0x00003DB8
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public double CategoryAxisCross
		{
			get
			{
				return this.field_5_categoryAxisCross;
			}
			set
			{
				this.field_5_categoryAxisCross = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00005BC9 File Offset: 0x00003DC9
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00005BD1 File Offset: 0x00003DD1
		public short Options
		{
			get
			{
				return this.field_6_options;
			}
			set
			{
				this.field_6_options = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00005BDA File Offset: 0x00003DDA
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00005BED File Offset: 0x00003DED
		public bool IsAutomaticMinimum
		{
			get
			{
				return this.automaticMinimum.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.automaticMinimum.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00005C07 File Offset: 0x00003E07
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x00005C1A File Offset: 0x00003E1A
		public bool IsAutomaticMaximum
		{
			get
			{
				return this.automaticMaximum.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.automaticMaximum.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00005C34 File Offset: 0x00003E34
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x00005C47 File Offset: 0x00003E47
		public bool IsAutomaticMajor
		{
			get
			{
				return this.automaticMajor.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.automaticMajor.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00005C61 File Offset: 0x00003E61
		// (set) Token: 0x060001FA RID: 506 RVA: 0x00005C74 File Offset: 0x00003E74
		public bool IsAutomaticMinor
		{
			get
			{
				return this.automaticMinor.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.automaticMinor.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00005C8E File Offset: 0x00003E8E
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00005CA1 File Offset: 0x00003EA1
		public bool IsAutomaticCategoryCrossing
		{
			get
			{
				return this.automaticCategoryCrossing.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.automaticCategoryCrossing.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00005CBB File Offset: 0x00003EBB
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00005CCE File Offset: 0x00003ECE
		public bool IsLogarithmicScale
		{
			get
			{
				return this.logarithmicScale.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.logarithmicScale.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00005CE8 File Offset: 0x00003EE8
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00005CFB File Offset: 0x00003EFB
		public bool IsValuesInReverse
		{
			get
			{
				return this.valuesInReverse.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.valuesInReverse.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00005D15 File Offset: 0x00003F15
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00005D28 File Offset: 0x00003F28
		public bool IsCrossCategoryAxisAtMaximum
		{
			get
			{
				return this.crossCategoryAxisAtMaximum.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.crossCategoryAxisAtMaximum.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00005D42 File Offset: 0x00003F42
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00005D55 File Offset: 0x00003F55
		public bool IsReserved
		{
			get
			{
				return this.reserved.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.reserved.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x040000E1 RID: 225
		public static short sid = 4127;

		// Token: 0x040000E2 RID: 226
		private double field_1_minimumAxisValue;

		// Token: 0x040000E3 RID: 227
		private double field_2_maximumAxisValue;

		// Token: 0x040000E4 RID: 228
		private double field_3_majorIncrement;

		// Token: 0x040000E5 RID: 229
		private double field_4_minorIncrement;

		// Token: 0x040000E6 RID: 230
		private double field_5_categoryAxisCross;

		// Token: 0x040000E7 RID: 231
		private short field_6_options;

		// Token: 0x040000E8 RID: 232
		private BitField automaticMinimum = BitFieldFactory.GetInstance(1);

		// Token: 0x040000E9 RID: 233
		private BitField automaticMaximum = BitFieldFactory.GetInstance(2);

		// Token: 0x040000EA RID: 234
		private BitField automaticMajor = BitFieldFactory.GetInstance(4);

		// Token: 0x040000EB RID: 235
		private BitField automaticMinor = BitFieldFactory.GetInstance(8);

		// Token: 0x040000EC RID: 236
		private BitField automaticCategoryCrossing = BitFieldFactory.GetInstance(16);

		// Token: 0x040000ED RID: 237
		private BitField logarithmicScale = BitFieldFactory.GetInstance(32);

		// Token: 0x040000EE RID: 238
		private BitField valuesInReverse = BitFieldFactory.GetInstance(64);

		// Token: 0x040000EF RID: 239
		private BitField crossCategoryAxisAtMaximum = BitFieldFactory.GetInstance(128);

		// Token: 0x040000F0 RID: 240
		private BitField reserved = BitFieldFactory.GetInstance(256);
	}
}
