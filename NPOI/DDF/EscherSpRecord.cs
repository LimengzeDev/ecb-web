using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200013A RID: 314
	public class EscherSpRecord : EscherRecord
	{
		// Token: 0x060008A6 RID: 2214 RVA: 0x00023158 File Offset: 0x00021358
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			base.ReadHeader(data, offset);
			int num = offset + 8;
			int num2 = 0;
			this.field_1_shapeId = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_2_flags = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			return this.RecordSize;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000231A0 File Offset: 0x000213A0
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = 8;
			LittleEndian.PutInt(data, offset + 4, value);
			LittleEndian.PutInt(data, offset + 8, this.field_1_shapeId);
			LittleEndian.PutInt(data, offset + 12, this.field_2_flags);
			listener.AfterRecordSerialize(offset + this.RecordSize, this.RecordId, this.RecordSize, this);
			return 16;
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x0002321F File Offset: 0x0002141F
		public override int RecordSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00023223 File Offset: 0x00021423
		public override short RecordId
		{
			get
			{
				return -4086;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x0002322A File Offset: 0x0002142A
		public override string RecordName
		{
			get
			{
				return "Sp";
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00023234 File Offset: 0x00021434
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4086),
				newLine,
				"  Version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  ShapeType: 0x",
				HexDump.ToHex(this.ShapeType),
				newLine,
				"  ShapeId: ",
				this.field_1_shapeId,
				newLine,
				"  Flags: ",
				this.DecodeFlags(this.field_2_flags),
				" (0x",
				HexDump.ToHex(this.field_2_flags),
				")",
				newLine
			});
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002331C File Offset: 0x0002151C
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<ShapeType>0x").Append(HexDump.ToHex(this.ShapeType)).Append("</ShapeType>\n").Append(tab).Append("\t").Append("<ShapeId>").Append(this.field_1_shapeId).Append("</ShapeId>\n").Append(tab).Append("\t").Append("<Flags>").Append(this.DecodeFlags(this.field_2_flags) + " (0x" + HexDump.ToHex(this.field_2_flags) + ")").Append("</Flags>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00023454 File Offset: 0x00021654
		private string DecodeFlags(int flags)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(((flags & 1) != 0) ? "|GROUP" : "");
			stringBuilder.Append(((flags & 2) != 0) ? "|CHILD" : "");
			stringBuilder.Append(((flags & 4) != 0) ? "|PATRIARCH" : "");
			stringBuilder.Append(((flags & 8) != 0) ? "|DELETED" : "");
			stringBuilder.Append(((flags & 16) != 0) ? "|OLESHAPE" : "");
			stringBuilder.Append(((flags & 32) != 0) ? "|HAVEMASTER" : "");
			stringBuilder.Append(((flags & 64) != 0) ? "|FLIPHORIZ" : "");
			stringBuilder.Append(((flags & 128) != 0) ? "|FLIPVERT" : "");
			stringBuilder.Append(((flags & 256) != 0) ? "|CONNECTOR" : "");
			stringBuilder.Append(((flags & 512) != 0) ? "|HAVEANCHOR" : "");
			stringBuilder.Append(((flags & 1024) != 0) ? "|BACKGROUND" : "");
			stringBuilder.Append(((flags & 2048) != 0) ? "|HASSHAPETYPE" : "");
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(0, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x000235B6 File Offset: 0x000217B6
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x000235BE File Offset: 0x000217BE
		public int ShapeId
		{
			get
			{
				return this.field_1_shapeId;
			}
			set
			{
				this.field_1_shapeId = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x000235C7 File Offset: 0x000217C7
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x000235CF File Offset: 0x000217CF
		public int Flags
		{
			get
			{
				return this.field_2_flags;
			}
			set
			{
				this.field_2_flags = value;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x000235D8 File Offset: 0x000217D8
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x000235E0 File Offset: 0x000217E0
		public short ShapeType
		{
			get
			{
				return this.Instance;
			}
			set
			{
				this.Instance = value;
			}
		}

		// Token: 0x0400068C RID: 1676
		public const short RECORD_ID = -4086;

		// Token: 0x0400068D RID: 1677
		public const string RECORD_DESCRIPTION = "MsofbtSp";

		// Token: 0x0400068E RID: 1678
		public const int FLAG_GROUP = 1;

		// Token: 0x0400068F RID: 1679
		public const int FLAG_CHILD = 2;

		// Token: 0x04000690 RID: 1680
		public const int FLAG_PATRIARCH = 4;

		// Token: 0x04000691 RID: 1681
		public const int FLAG_DELETED = 8;

		// Token: 0x04000692 RID: 1682
		public const int FLAG_OLESHAPE = 16;

		// Token: 0x04000693 RID: 1683
		public const int FLAG_HAVEMASTER = 32;

		// Token: 0x04000694 RID: 1684
		public const int FLAG_FLIPHORIZ = 64;

		// Token: 0x04000695 RID: 1685
		public const int FLAG_FLIPVERT = 128;

		// Token: 0x04000696 RID: 1686
		public const int FLAG_CONNECTOR = 256;

		// Token: 0x04000697 RID: 1687
		public const int FLAG_HAVEANCHOR = 512;

		// Token: 0x04000698 RID: 1688
		public const int FLAG_BACKGROUND = 1024;

		// Token: 0x04000699 RID: 1689
		public const int FLAG_HASSHAPETYPE = 2048;

		// Token: 0x0400069A RID: 1690
		private int field_1_shapeId;

		// Token: 0x0400069B RID: 1691
		private int field_2_flags;
	}
}
