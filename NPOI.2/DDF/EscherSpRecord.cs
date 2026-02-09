using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000052 RID: 82
	public class EscherSpRecord : EscherRecord
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00007574 File Offset: 0x00005774
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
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

		// Token: 0x06000295 RID: 661 RVA: 0x000075BC File Offset: 0x000057BC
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

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000763B File Offset: 0x0000583B
		public override int RecordSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000763F File Offset: 0x0000583F
		public override short RecordId
		{
			get
			{
				return -4086;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00007646 File Offset: 0x00005846
		public override string RecordName
		{
			get
			{
				return "Sp";
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00007650 File Offset: 0x00005850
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
				"  Options: 0x",
				HexDump.ToHex(this.Options),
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

		// Token: 0x0600029A RID: 666 RVA: 0x0000771C File Offset: 0x0000591C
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000787E File Offset: 0x00005A7E
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00007886 File Offset: 0x00005A86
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000788F File Offset: 0x00005A8F
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00007897 File Offset: 0x00005A97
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

		// Token: 0x04000134 RID: 308
		public const short RECORD_ID = -4086;

		// Token: 0x04000135 RID: 309
		public const string RECORD_DESCRIPTION = "MsofbtSp";

		// Token: 0x04000136 RID: 310
		public const int FLAG_GROUP = 1;

		// Token: 0x04000137 RID: 311
		public const int FLAG_CHILD = 2;

		// Token: 0x04000138 RID: 312
		public const int FLAG_PATRIARCH = 4;

		// Token: 0x04000139 RID: 313
		public const int FLAG_DELETED = 8;

		// Token: 0x0400013A RID: 314
		public const int FLAG_OLESHAPE = 16;

		// Token: 0x0400013B RID: 315
		public const int FLAG_HAVEMASTER = 32;

		// Token: 0x0400013C RID: 316
		public const int FLAG_FLIPHORIZ = 64;

		// Token: 0x0400013D RID: 317
		public const int FLAG_FLIPVERT = 128;

		// Token: 0x0400013E RID: 318
		public const int FLAG_CONNECTOR = 256;

		// Token: 0x0400013F RID: 319
		public const int FLAG_HAVEANCHOR = 512;

		// Token: 0x04000140 RID: 320
		public const int FLAG_BACKGROUND = 1024;

		// Token: 0x04000141 RID: 321
		public const int FLAG_HASSHAPETYPE = 2048;

		// Token: 0x04000142 RID: 322
		private int field_1_shapeId;

		// Token: 0x04000143 RID: 323
		private int field_2_flags;
	}
}
