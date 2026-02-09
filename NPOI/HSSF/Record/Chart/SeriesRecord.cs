using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001EB RID: 491
	public class SeriesRecord : StandardRecord
	{
		// Token: 0x06001177 RID: 4471 RVA: 0x000404F0 File Offset: 0x0003E6F0
		public SeriesRecord()
		{
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000404F8 File Offset: 0x0003E6F8
		public SeriesRecord(RecordInputStream in1)
		{
			this.field_1_categoryDataType = in1.ReadShort();
			this.field_2_valuesDataType = in1.ReadShort();
			this.field_3_numCategories = in1.ReadShort();
			this.field_4_numValues = in1.ReadShort();
			this.field_5_bubbleSeriesType = in1.ReadShort();
			this.field_6_numBubbleValues = in1.ReadShort();
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00040554 File Offset: 0x0003E754
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERIES]\n");
			stringBuilder.Append("    .categoryDataType     = ").Append("0x").Append(HexDump.ToHex(this.CategoryDataType)).Append(" (").Append(this.CategoryDataType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .valuesDataType       = ").Append("0x").Append(HexDump.ToHex(this.ValuesDataType)).Append(" (").Append(this.ValuesDataType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .numCategories        = ").Append("0x").Append(HexDump.ToHex(this.NumCategories)).Append(" (").Append(this.NumCategories).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .numValues            = ").Append("0x").Append(HexDump.ToHex(this.NumValues)).Append(" (").Append(this.NumValues).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .bubbleSeriesType     = ").Append("0x").Append(HexDump.ToHex(this.BubbleSeriesType)).Append(" (").Append(this.BubbleSeriesType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .numBubbleValues      = ").Append("0x").Append(HexDump.ToHex(this.NumBubbleValues)).Append(" (").Append(this.NumBubbleValues).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERIES]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0004076C File Offset: 0x0003E96C
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_categoryDataType);
			out1.WriteShort((int)this.field_2_valuesDataType);
			out1.WriteShort((int)this.field_3_numCategories);
			out1.WriteShort((int)this.field_4_numValues);
			out1.WriteShort((int)this.field_5_bubbleSeriesType);
			out1.WriteShort((int)this.field_6_numBubbleValues);
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x000407C1 File Offset: 0x0003E9C1
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x000407C5 File Offset: 0x0003E9C5
		public override short Sid
		{
			get
			{
				return 4099;
			}
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x000407CC File Offset: 0x0003E9CC
		public override object Clone()
		{
			return new SeriesRecord
			{
				field_1_categoryDataType = this.field_1_categoryDataType,
				field_2_valuesDataType = this.field_2_valuesDataType,
				field_3_numCategories = this.field_3_numCategories,
				field_4_numValues = this.field_4_numValues,
				field_5_bubbleSeriesType = this.field_5_bubbleSeriesType,
				field_6_numBubbleValues = this.field_6_numBubbleValues
			};
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x00040828 File Offset: 0x0003EA28
		// (set) Token: 0x0600117F RID: 4479 RVA: 0x00040830 File Offset: 0x0003EA30
		public short CategoryDataType
		{
			get
			{
				return this.field_1_categoryDataType;
			}
			set
			{
				this.field_1_categoryDataType = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x00040839 File Offset: 0x0003EA39
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x00040841 File Offset: 0x0003EA41
		public short ValuesDataType
		{
			get
			{
				return this.field_2_valuesDataType;
			}
			set
			{
				this.field_2_valuesDataType = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x0004084A File Offset: 0x0003EA4A
		// (set) Token: 0x06001183 RID: 4483 RVA: 0x00040852 File Offset: 0x0003EA52
		public short NumCategories
		{
			get
			{
				return this.field_3_numCategories;
			}
			set
			{
				this.field_3_numCategories = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0004085B File Offset: 0x0003EA5B
		// (set) Token: 0x06001185 RID: 4485 RVA: 0x00040863 File Offset: 0x0003EA63
		public short NumValues
		{
			get
			{
				return this.field_4_numValues;
			}
			set
			{
				this.field_4_numValues = value;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0004086C File Offset: 0x0003EA6C
		// (set) Token: 0x06001187 RID: 4487 RVA: 0x00040874 File Offset: 0x0003EA74
		public short BubbleSeriesType
		{
			get
			{
				return this.field_5_bubbleSeriesType;
			}
			set
			{
				this.field_5_bubbleSeriesType = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x0004087D File Offset: 0x0003EA7D
		// (set) Token: 0x06001189 RID: 4489 RVA: 0x00040885 File Offset: 0x0003EA85
		public short NumBubbleValues
		{
			get
			{
				return this.field_6_numBubbleValues;
			}
			set
			{
				this.field_6_numBubbleValues = value;
			}
		}

		// Token: 0x04000A0C RID: 2572
		public const short sid = 4099;

		// Token: 0x04000A0D RID: 2573
		public const short CATEGORY_DATA_TYPE_DATES = 0;

		// Token: 0x04000A0E RID: 2574
		public const short CATEGORY_DATA_TYPE_NUMERIC = 1;

		// Token: 0x04000A0F RID: 2575
		public const short CATEGORY_DATA_TYPE_SEQUENCE = 2;

		// Token: 0x04000A10 RID: 2576
		public const short CATEGORY_DATA_TYPE_TEXT = 3;

		// Token: 0x04000A11 RID: 2577
		public const short VALUES_DATA_TYPE_DATES = 0;

		// Token: 0x04000A12 RID: 2578
		public const short VALUES_DATA_TYPE_NUMERIC = 1;

		// Token: 0x04000A13 RID: 2579
		public const short VALUES_DATA_TYPE_SEQUENCE = 2;

		// Token: 0x04000A14 RID: 2580
		public const short VALUES_DATA_TYPE_TEXT = 3;

		// Token: 0x04000A15 RID: 2581
		public const short BUBBLE_SERIES_TYPE_DATES = 0;

		// Token: 0x04000A16 RID: 2582
		public const short BUBBLE_SERIES_TYPE_NUMERIC = 1;

		// Token: 0x04000A17 RID: 2583
		public const short BUBBLE_SERIES_TYPE_SEQUENCE = 2;

		// Token: 0x04000A18 RID: 2584
		public const short BUBBLE_SERIES_TYPE_TEXT = 3;

		// Token: 0x04000A19 RID: 2585
		private short field_1_categoryDataType;

		// Token: 0x04000A1A RID: 2586
		private short field_2_valuesDataType;

		// Token: 0x04000A1B RID: 2587
		private short field_3_numCategories;

		// Token: 0x04000A1C RID: 2588
		private short field_4_numValues;

		// Token: 0x04000A1D RID: 2589
		private short field_5_bubbleSeriesType;

		// Token: 0x04000A1E RID: 2590
		private short field_6_numBubbleValues;
	}
}
