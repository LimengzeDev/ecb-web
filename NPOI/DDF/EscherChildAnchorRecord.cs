using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000125 RID: 293
	public class EscherChildAnchorRecord : EscherRecord
	{
		// Token: 0x060007BE RID: 1982 RVA: 0x0001BA98 File Offset: 0x00019C98
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			base.ReadHeader(data, offset);
			int num = offset + 8;
			int num2 = 0;
			this.field_1_dx1 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_2_dy1 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_3_dx2 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_4_dy2 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			return 8 + num2;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001BB04 File Offset: 0x00019D04
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			LittleEndian.PutInt(data, num, this.RecordSize - 8);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_1_dx1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_2_dy1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_dx2);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_dy2);
			num += 4;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0001BBAE File Offset: 0x00019DAE
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0001BBB2 File Offset: 0x00019DB2
		public override short RecordId
		{
			get
			{
				return -4081;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0001BBB9 File Offset: 0x00019DB9
		public override string RecordName
		{
			get
			{
				return "ChildAnchor";
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0001BBC0 File Offset: 0x00019DC0
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4081),
				newLine,
				"  Version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  Instance: 0x",
				HexDump.ToHex(this.Instance),
				newLine,
				"  X1: ",
				this.field_1_dx1,
				newLine,
				"  Y1: ",
				this.field_2_dy1,
				newLine,
				"  X2: ",
				this.field_3_dx2,
				newLine,
				"  Y2: ",
				this.field_4_dy2,
				newLine
			});
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001BCC0 File Offset: 0x00019EC0
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<X1>").Append(this.field_1_dx1).Append("</X1>\n").Append(tab).Append("\t").Append("<Y1>").Append(this.field_2_dy1).Append("</Y1>\n").Append(tab).Append("\t").Append("<X2>").Append(this.field_3_dx2).Append("</X2>\n").Append(tab).Append("\t").Append("<Y2>").Append(this.field_4_dy2).Append("</Y2>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0001BE00 File Offset: 0x0001A000
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x0001BE08 File Offset: 0x0001A008
		public int Dx1
		{
			get
			{
				return this.field_1_dx1;
			}
			set
			{
				this.field_1_dx1 = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0001BE11 File Offset: 0x0001A011
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0001BE19 File Offset: 0x0001A019
		public int Dy1
		{
			get
			{
				return this.field_2_dy1;
			}
			set
			{
				this.field_2_dy1 = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0001BE22 File Offset: 0x0001A022
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x0001BE2A File Offset: 0x0001A02A
		public int Dx2
		{
			get
			{
				return this.field_3_dx2;
			}
			set
			{
				this.field_3_dx2 = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0001BE33 File Offset: 0x0001A033
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x0001BE3B File Offset: 0x0001A03B
		public int Dy2
		{
			get
			{
				return this.field_4_dy2;
			}
			set
			{
				this.field_4_dy2 = value;
			}
		}

		// Token: 0x040004F2 RID: 1266
		public const short RECORD_ID = -4081;

		// Token: 0x040004F3 RID: 1267
		public const string RECORD_DESCRIPTION = "MsofbtChildAnchor";

		// Token: 0x040004F4 RID: 1268
		private int field_1_dx1;

		// Token: 0x040004F5 RID: 1269
		private int field_2_dy1;

		// Token: 0x040004F6 RID: 1270
		private int field_3_dx2;

		// Token: 0x040004F7 RID: 1271
		private int field_4_dy2;
	}
}
