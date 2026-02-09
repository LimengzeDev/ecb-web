using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020002D2 RID: 722
	public class DataFormatRecord : StandardRecord
	{
		// Token: 0x06001A5F RID: 6751 RVA: 0x00049F67 File Offset: 0x00048167
		public DataFormatRecord()
		{
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00049F7C File Offset: 0x0004817C
		public DataFormatRecord(RecordInputStream in1)
		{
			this.field_1_pointNumber = in1.ReadShort();
			this.field_2_seriesIndex = in1.ReadShort();
			this.field_3_seriesNumber = in1.ReadShort();
			this.field_4_formatFlags = in1.ReadShort();
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x00049FCC File Offset: 0x000481CC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DATAFORMAT]\n");
			stringBuilder.Append("    .pointNumber          = ").Append("0x").Append(HexDump.ToHex(this.PointNumber)).Append(" (").Append(this.PointNumber).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .seriesIndex          = ").Append("0x").Append(HexDump.ToHex(this.SeriesIndex)).Append(" (").Append(this.SeriesIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .seriesNumber         = ").Append("0x").Append(HexDump.ToHex(this.SeriesNumber)).Append(" (").Append(this.SeriesNumber).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .formatFlags          = ").Append("0x").Append(HexDump.ToHex(this.FormatFlags)).Append(" (").Append(this.FormatFlags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .useExcel4Colors          = ").Append(this.UseExcel4Colors).Append('\n');
			stringBuilder.Append("[/DATAFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x0004A15F File Offset: 0x0004835F
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_pointNumber);
			out1.WriteShort((int)this.field_2_seriesIndex);
			out1.WriteShort((int)this.field_3_seriesNumber);
			out1.WriteShort((int)this.field_4_formatFlags);
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x0004A191 File Offset: 0x00048391
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001A64 RID: 6756 RVA: 0x0004A194 File Offset: 0x00048394
		public override short Sid
		{
			get
			{
				return 4102;
			}
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x0004A19C File Offset: 0x0004839C
		public override object Clone()
		{
			return new DataFormatRecord
			{
				field_1_pointNumber = this.field_1_pointNumber,
				field_2_seriesIndex = this.field_2_seriesIndex,
				field_3_seriesNumber = this.field_3_seriesNumber,
				field_4_formatFlags = this.field_4_formatFlags
			};
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x0004A1E0 File Offset: 0x000483E0
		// (set) Token: 0x06001A67 RID: 6759 RVA: 0x0004A1E8 File Offset: 0x000483E8
		public short PointNumber
		{
			get
			{
				return this.field_1_pointNumber;
			}
			set
			{
				this.field_1_pointNumber = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x0004A1F1 File Offset: 0x000483F1
		// (set) Token: 0x06001A69 RID: 6761 RVA: 0x0004A1F9 File Offset: 0x000483F9
		public short SeriesIndex
		{
			get
			{
				return this.field_2_seriesIndex;
			}
			set
			{
				this.field_2_seriesIndex = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x0004A202 File Offset: 0x00048402
		// (set) Token: 0x06001A6B RID: 6763 RVA: 0x0004A20A File Offset: 0x0004840A
		public short SeriesNumber
		{
			get
			{
				return this.field_3_seriesNumber;
			}
			set
			{
				this.field_3_seriesNumber = value;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x0004A213 File Offset: 0x00048413
		// (set) Token: 0x06001A6D RID: 6765 RVA: 0x0004A21B File Offset: 0x0004841B
		public short FormatFlags
		{
			get
			{
				return this.field_4_formatFlags;
			}
			set
			{
				this.field_4_formatFlags = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x0004A224 File Offset: 0x00048424
		// (set) Token: 0x06001A6F RID: 6767 RVA: 0x0004A237 File Offset: 0x00048437
		public bool UseExcel4Colors
		{
			get
			{
				return this.useExcel4Colors.IsSet((int)this.field_4_formatFlags);
			}
			set
			{
				this.field_4_formatFlags = this.useExcel4Colors.SetShortBoolean(this.field_4_formatFlags, value);
			}
		}

		// Token: 0x04000C85 RID: 3205
		public const short sid = 4102;

		// Token: 0x04000C86 RID: 3206
		private short field_1_pointNumber;

		// Token: 0x04000C87 RID: 3207
		private short field_2_seriesIndex;

		// Token: 0x04000C88 RID: 3208
		private short field_3_seriesNumber;

		// Token: 0x04000C89 RID: 3209
		private short field_4_formatFlags;

		// Token: 0x04000C8A RID: 3210
		private BitField useExcel4Colors = BitFieldFactory.GetInstance(1);
	}
}
