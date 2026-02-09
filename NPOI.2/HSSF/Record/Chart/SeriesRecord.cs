using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020002D0 RID: 720
	public class SeriesRecord : StandardRecord
	{
		// Token: 0x06001A33 RID: 6707 RVA: 0x000496D3 File Offset: 0x000478D3
		public SeriesRecord()
		{
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000496DC File Offset: 0x000478DC
		public SeriesRecord(RecordInputStream in1)
		{
			this.field_1_categoryDataType = in1.ReadShort();
			this.field_2_valuesDataType = in1.ReadShort();
			this.field_3_numCategories = in1.ReadShort();
			this.field_4_numValues = in1.ReadShort();
			this.field_5_bubbleSeriesType = in1.ReadShort();
			this.field_6_numBubbleValues = in1.ReadShort();
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00049738 File Offset: 0x00047938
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

		// Token: 0x06001A36 RID: 6710 RVA: 0x00049950 File Offset: 0x00047B50
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_categoryDataType);
			out1.WriteShort((int)this.field_2_valuesDataType);
			out1.WriteShort((int)this.field_3_numCategories);
			out1.WriteShort((int)this.field_4_numValues);
			out1.WriteShort((int)this.field_5_bubbleSeriesType);
			out1.WriteShort((int)this.field_6_numBubbleValues);
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x000499A5 File Offset: 0x00047BA5
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x000499A9 File Offset: 0x00047BA9
		public override short Sid
		{
			get
			{
				return SeriesRecord.sid;
			}
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x000499B0 File Offset: 0x00047BB0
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

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x00049A0C File Offset: 0x00047C0C
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x00049A14 File Offset: 0x00047C14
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

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x00049A1D File Offset: 0x00047C1D
		// (set) Token: 0x06001A3D RID: 6717 RVA: 0x00049A25 File Offset: 0x00047C25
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

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x00049A2E File Offset: 0x00047C2E
		// (set) Token: 0x06001A3F RID: 6719 RVA: 0x00049A36 File Offset: 0x00047C36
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

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x00049A3F File Offset: 0x00047C3F
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x00049A47 File Offset: 0x00047C47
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

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x00049A50 File Offset: 0x00047C50
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x00049A58 File Offset: 0x00047C58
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

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00049A61 File Offset: 0x00047C61
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x00049A69 File Offset: 0x00047C69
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

		// Token: 0x04000C5C RID: 3164
		public static short sid = 4099;

		// Token: 0x04000C5D RID: 3165
		private short field_1_categoryDataType;

		// Token: 0x04000C5E RID: 3166
		public static short CATEGORY_DATA_TYPE_DATES = 0;

		// Token: 0x04000C5F RID: 3167
		public static short CATEGORY_DATA_TYPE_NUMERIC = 1;

		// Token: 0x04000C60 RID: 3168
		public static short CATEGORY_DATA_TYPE_SEQUENCE = 2;

		// Token: 0x04000C61 RID: 3169
		public static short CATEGORY_DATA_TYPE_TEXT = 3;

		// Token: 0x04000C62 RID: 3170
		private short field_2_valuesDataType;

		// Token: 0x04000C63 RID: 3171
		public static short VALUES_DATA_TYPE_DATES = 0;

		// Token: 0x04000C64 RID: 3172
		public static short VALUES_DATA_TYPE_NUMERIC = 1;

		// Token: 0x04000C65 RID: 3173
		public static short VALUES_DATA_TYPE_SEQUENCE = 2;

		// Token: 0x04000C66 RID: 3174
		public static short VALUES_DATA_TYPE_TEXT = 3;

		// Token: 0x04000C67 RID: 3175
		private short field_3_numCategories;

		// Token: 0x04000C68 RID: 3176
		private short field_4_numValues;

		// Token: 0x04000C69 RID: 3177
		private short field_5_bubbleSeriesType;

		// Token: 0x04000C6A RID: 3178
		public static short BUBBLE_SERIES_TYPE_DATES = 0;

		// Token: 0x04000C6B RID: 3179
		public static short BUBBLE_SERIES_TYPE_NUMERIC = 1;

		// Token: 0x04000C6C RID: 3180
		public static short BUBBLE_SERIES_TYPE_SEQUENCE = 2;

		// Token: 0x04000C6D RID: 3181
		public static short BUBBLE_SERIES_TYPE_TEXT = 3;

		// Token: 0x04000C6E RID: 3182
		private short field_6_numBubbleValues;
	}
}
