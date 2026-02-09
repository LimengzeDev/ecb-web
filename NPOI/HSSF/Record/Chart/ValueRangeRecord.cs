using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001F1 RID: 497
	public class ValueRangeRecord : StandardRecord
	{
		// Token: 0x06001203 RID: 4611 RVA: 0x000420CC File Offset: 0x000402CC
		public ValueRangeRecord()
		{
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00042158 File Offset: 0x00040358
		public ValueRangeRecord(RecordInputStream in1)
		{
			this.field_1_minimumAxisValue = in1.ReadDouble();
			this.field_2_maximumAxisValue = in1.ReadDouble();
			this.field_3_majorIncrement = in1.ReadDouble();
			this.field_4_minorIncrement = in1.ReadDouble();
			this.field_5_categoryAxisCross = in1.ReadDouble();
			this.field_6_options = in1.ReadShort();
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x0004222C File Offset: 0x0004042C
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

		// Token: 0x06001206 RID: 4614 RVA: 0x000424D0 File Offset: 0x000406D0
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.field_1_minimumAxisValue);
			out1.WriteDouble(this.field_2_maximumAxisValue);
			out1.WriteDouble(this.field_3_majorIncrement);
			out1.WriteDouble(this.field_4_minorIncrement);
			out1.WriteDouble(this.field_5_categoryAxisCross);
			out1.WriteShort((int)this.field_6_options);
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x00042525 File Offset: 0x00040725
		protected override int DataSize
		{
			get
			{
				return 42;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x00042529 File Offset: 0x00040729
		public override short Sid
		{
			get
			{
				return 4127;
			}
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00042530 File Offset: 0x00040730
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

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0004258C File Offset: 0x0004078C
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x00042594 File Offset: 0x00040794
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

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0004259D File Offset: 0x0004079D
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x000425A5 File Offset: 0x000407A5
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

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x000425AE File Offset: 0x000407AE
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x000425B6 File Offset: 0x000407B6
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

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x000425BF File Offset: 0x000407BF
		// (set) Token: 0x06001211 RID: 4625 RVA: 0x000425C7 File Offset: 0x000407C7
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

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x000425D0 File Offset: 0x000407D0
		// (set) Token: 0x06001213 RID: 4627 RVA: 0x000425D8 File Offset: 0x000407D8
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

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x000425E1 File Offset: 0x000407E1
		// (set) Token: 0x06001215 RID: 4629 RVA: 0x000425E9 File Offset: 0x000407E9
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

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x000425F2 File Offset: 0x000407F2
		// (set) Token: 0x06001217 RID: 4631 RVA: 0x00042605 File Offset: 0x00040805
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

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0004261F File Offset: 0x0004081F
		// (set) Token: 0x06001219 RID: 4633 RVA: 0x00042632 File Offset: 0x00040832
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

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0004264C File Offset: 0x0004084C
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x0004265F File Offset: 0x0004085F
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

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600121C RID: 4636 RVA: 0x00042679 File Offset: 0x00040879
		// (set) Token: 0x0600121D RID: 4637 RVA: 0x0004268C File Offset: 0x0004088C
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

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x000426A6 File Offset: 0x000408A6
		// (set) Token: 0x0600121F RID: 4639 RVA: 0x000426B9 File Offset: 0x000408B9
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

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x000426D3 File Offset: 0x000408D3
		// (set) Token: 0x06001221 RID: 4641 RVA: 0x000426E6 File Offset: 0x000408E6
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

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x00042700 File Offset: 0x00040900
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x00042713 File Offset: 0x00040913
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

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0004272D File Offset: 0x0004092D
		// (set) Token: 0x06001225 RID: 4645 RVA: 0x00042740 File Offset: 0x00040940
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

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0004275A File Offset: 0x0004095A
		// (set) Token: 0x06001227 RID: 4647 RVA: 0x0004276D File Offset: 0x0004096D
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

		// Token: 0x04000A71 RID: 2673
		public const short sid = 4127;

		// Token: 0x04000A72 RID: 2674
		private double field_1_minimumAxisValue;

		// Token: 0x04000A73 RID: 2675
		private double field_2_maximumAxisValue;

		// Token: 0x04000A74 RID: 2676
		private double field_3_majorIncrement;

		// Token: 0x04000A75 RID: 2677
		private double field_4_minorIncrement;

		// Token: 0x04000A76 RID: 2678
		private double field_5_categoryAxisCross;

		// Token: 0x04000A77 RID: 2679
		private short field_6_options;

		// Token: 0x04000A78 RID: 2680
		private BitField automaticMinimum = BitFieldFactory.GetInstance(1);

		// Token: 0x04000A79 RID: 2681
		private BitField automaticMaximum = BitFieldFactory.GetInstance(2);

		// Token: 0x04000A7A RID: 2682
		private BitField automaticMajor = BitFieldFactory.GetInstance(4);

		// Token: 0x04000A7B RID: 2683
		private BitField automaticMinor = BitFieldFactory.GetInstance(8);

		// Token: 0x04000A7C RID: 2684
		private BitField automaticCategoryCrossing = BitFieldFactory.GetInstance(16);

		// Token: 0x04000A7D RID: 2685
		private BitField logarithmicScale = BitFieldFactory.GetInstance(32);

		// Token: 0x04000A7E RID: 2686
		private BitField valuesInReverse = BitFieldFactory.GetInstance(64);

		// Token: 0x04000A7F RID: 2687
		private BitField crossCategoryAxisAtMaximum = BitFieldFactory.GetInstance(128);

		// Token: 0x04000A80 RID: 2688
		private BitField reserved = BitFieldFactory.GetInstance(256);
	}
}
