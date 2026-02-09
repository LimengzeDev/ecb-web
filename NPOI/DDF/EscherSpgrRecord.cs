using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000138 RID: 312
	public class EscherSpgrRecord : EscherRecord
	{
		// Token: 0x06000886 RID: 2182 RVA: 0x00022998 File Offset: 0x00020B98
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			int num3 = 0;
			this.field_1_rectX1 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_2_rectY1 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_3_rectX2 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_4_rectY2 = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			num -= num3;
			if (num != 0)
			{
				throw new RecordFormatException("Expected no remaining bytes but got " + num);
			}
			return 8 + num3 + num;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00022A24 File Offset: 0x00020C24
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = 16;
			LittleEndian.PutInt(data, offset + 4, value);
			LittleEndian.PutInt(data, offset + 8, this.field_1_rectX1);
			LittleEndian.PutInt(data, offset + 12, this.field_2_rectY1);
			LittleEndian.PutInt(data, offset + 16, this.field_3_rectX2);
			LittleEndian.PutInt(data, offset + 20, this.field_4_rectY2);
			listener.AfterRecordSerialize(offset + this.RecordSize, this.RecordId, offset + this.RecordSize, this);
			return 24;
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00022AC6 File Offset: 0x00020CC6
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00022ACA File Offset: 0x00020CCA
		public override short RecordId
		{
			get
			{
				return -4087;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00022AD1 File Offset: 0x00020CD1
		public override string RecordName
		{
			get
			{
				return "Spgr";
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00022AD8 File Offset: 0x00020CD8
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4087),
				newLine,
				"  Version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  Instance: 0x",
				HexDump.ToHex(this.Instance),
				newLine,
				"  RectX: ",
				this.field_1_rectX1,
				newLine,
				"  RectY: ",
				this.field_2_rectY1,
				newLine,
				"  RectWidth: ",
				this.field_3_rectX2,
				newLine,
				"  RectHeight: ",
				this.field_4_rectY2,
				newLine
			});
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00022BD8 File Offset: 0x00020DD8
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<RectX>").Append(this.field_1_rectX1).Append("</RectX>\n").Append(tab).Append("\t").Append("<RectY>").Append(this.field_2_rectY1).Append("</RectY>\n").Append(tab).Append("\t").Append("<RectWidth>").Append(this.field_3_rectX2).Append("</RectWidth>\n").Append(tab).Append("\t").Append("<RectHeight>").Append(this.field_4_rectY2).Append("</RectHeight>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00022D18 File Offset: 0x00020F18
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x00022D20 File Offset: 0x00020F20
		public int RectX1
		{
			get
			{
				return this.field_1_rectX1;
			}
			set
			{
				this.field_1_rectX1 = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x00022D29 File Offset: 0x00020F29
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x00022D31 File Offset: 0x00020F31
		public int RectX2
		{
			get
			{
				return this.field_3_rectX2;
			}
			set
			{
				this.field_3_rectX2 = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00022D3A File Offset: 0x00020F3A
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x00022D42 File Offset: 0x00020F42
		public int RectY1
		{
			get
			{
				return this.field_2_rectY1;
			}
			set
			{
				this.field_2_rectY1 = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00022D4B File Offset: 0x00020F4B
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00022D53 File Offset: 0x00020F53
		public int RectY2
		{
			get
			{
				return this.field_4_rectY2;
			}
			set
			{
				this.field_4_rectY2 = value;
			}
		}

		// Token: 0x04000680 RID: 1664
		public const short RECORD_ID = -4087;

		// Token: 0x04000681 RID: 1665
		public const string RECORD_DESCRIPTION = "MsofbtSpgr";

		// Token: 0x04000682 RID: 1666
		private int field_1_rectX1;

		// Token: 0x04000683 RID: 1667
		private int field_2_rectY1;

		// Token: 0x04000684 RID: 1668
		private int field_3_rectX2;

		// Token: 0x04000685 RID: 1669
		private int field_4_rectY2;
	}
}
