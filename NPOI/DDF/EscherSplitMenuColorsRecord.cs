using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000139 RID: 313
	public class EscherSplitMenuColorsRecord : EscherRecord
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00022D64 File Offset: 0x00020F64
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			int num3 = 0;
			this.field_1_color1 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_2_color2 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_3_color3 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_4_color4 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			num -= num3;
			if (num != 0)
			{
				throw new RecordFormatException("Expecting no remaining data but got " + num + " byte(s).");
			}
			return 8 + num3 + num;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00022DF4 File Offset: 0x00020FF4
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			int value = this.RecordSize - 8;
			LittleEndian.PutInt(data, num, value);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_1_color1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_2_color2);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_color3);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_color4);
			num += 4;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return this.RecordSize;
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00022EA3 File Offset: 0x000210A3
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00022EA7 File Offset: 0x000210A7
		public override short RecordId
		{
			get
			{
				return -3810;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00022EAE File Offset: 0x000210AE
		public override string RecordName
		{
			get
			{
				return "SplitMenuColors";
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00022EB8 File Offset: 0x000210B8
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			return string.Concat(new string[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-3810),
				newLine,
				"  Version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  Instance: 0x",
				HexDump.ToHex(this.Instance),
				newLine,
				"  Color1: 0x",
				HexDump.ToHex(this.field_1_color1),
				newLine,
				"  Color2: 0x",
				HexDump.ToHex(this.field_2_color2),
				newLine,
				"  Color3: 0x",
				HexDump.ToHex(this.field_3_color3),
				newLine,
				"  Color4: 0x",
				HexDump.ToHex(this.field_4_color4),
				newLine
			});
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00022FB8 File Offset: 0x000211B8
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<Color1>0x").Append(HexDump.ToHex(this.field_1_color1)).Append("</Color1>\n").Append(tab).Append("\t").Append("<Color2>0x").Append(HexDump.ToHex(this.field_2_color2)).Append("</Color2>\n").Append(tab).Append("\t").Append("<Color3>0x").Append(HexDump.ToHex(this.field_3_color3)).Append("</Color3>\n").Append(tab).Append("\t").Append("<Color4>0x").Append(HexDump.ToHex(this.field_4_color4)).Append("</Color4>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0002310C File Offset: 0x0002130C
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00023114 File Offset: 0x00021314
		public int Color1
		{
			get
			{
				return this.field_1_color1;
			}
			set
			{
				this.field_1_color1 = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0002311D File Offset: 0x0002131D
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00023125 File Offset: 0x00021325
		public int Color2
		{
			get
			{
				return this.field_2_color2;
			}
			set
			{
				this.field_2_color2 = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0002312E File Offset: 0x0002132E
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x00023136 File Offset: 0x00021336
		public int Color3
		{
			get
			{
				return this.field_3_color3;
			}
			set
			{
				this.field_3_color3 = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0002313F File Offset: 0x0002133F
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x00023147 File Offset: 0x00021347
		public int Color4
		{
			get
			{
				return this.field_4_color4;
			}
			set
			{
				this.field_4_color4 = value;
			}
		}

		// Token: 0x04000686 RID: 1670
		public const short RECORD_ID = -3810;

		// Token: 0x04000687 RID: 1671
		public const string RECORD_DESCRIPTION = "MsofbtSplitMenuColors";

		// Token: 0x04000688 RID: 1672
		private int field_1_color1;

		// Token: 0x04000689 RID: 1673
		private int field_2_color2;

		// Token: 0x0400068A RID: 1674
		private int field_3_color3;

		// Token: 0x0400068B RID: 1675
		private int field_4_color4;
	}
}
