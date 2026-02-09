using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D9 RID: 473
	public class DataFormatRecord : StandardRecord
	{
		// Token: 0x06001082 RID: 4226 RVA: 0x0003DFE4 File Offset: 0x0003C1E4
		public DataFormatRecord()
		{
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0003DFF8 File Offset: 0x0003C1F8
		public DataFormatRecord(RecordInputStream in1)
		{
			this.field_1_pointNumber = in1.ReadShort();
			this.field_2_seriesIndex = in1.ReadShort();
			this.field_3_seriesNumber = in1.ReadShort();
			this.field_4_formatFlags = in1.ReadShort();
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0003E048 File Offset: 0x0003C248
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

		// Token: 0x06001085 RID: 4229 RVA: 0x0003E1DB File Offset: 0x0003C3DB
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_pointNumber);
			out1.WriteShort((int)this.field_2_seriesIndex);
			out1.WriteShort((int)this.field_3_seriesNumber);
			out1.WriteShort((int)this.field_4_formatFlags);
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0003E20D File Offset: 0x0003C40D
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0003E210 File Offset: 0x0003C410
		public override short Sid
		{
			get
			{
				return 4102;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0003E218 File Offset: 0x0003C418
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

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0003E25C File Offset: 0x0003C45C
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0003E264 File Offset: 0x0003C464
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

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0003E26D File Offset: 0x0003C46D
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0003E275 File Offset: 0x0003C475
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

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0003E27E File Offset: 0x0003C47E
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0003E286 File Offset: 0x0003C486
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

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x0003E28F File Offset: 0x0003C48F
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x0003E297 File Offset: 0x0003C497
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

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0003E2A0 File Offset: 0x0003C4A0
		// (set) Token: 0x06001092 RID: 4242 RVA: 0x0003E2B3 File Offset: 0x0003C4B3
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

		// Token: 0x04000996 RID: 2454
		public const short sid = 4102;

		// Token: 0x04000997 RID: 2455
		private short field_1_pointNumber;

		// Token: 0x04000998 RID: 2456
		private short field_2_seriesIndex;

		// Token: 0x04000999 RID: 2457
		private short field_3_seriesNumber;

		// Token: 0x0400099A RID: 2458
		private short field_4_formatFlags;

		// Token: 0x0400099B RID: 2459
		private BitField useExcel4Colors = BitFieldFactory.GetInstance(1);
	}
}
