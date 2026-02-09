using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200022F RID: 559
	public class EscherSplitMenuColorsRecord : EscherRecord
	{
		// Token: 0x0600146F RID: 5231 RVA: 0x00037190 File Offset: 0x00035390
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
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

		// Token: 0x06001470 RID: 5232 RVA: 0x00037220 File Offset: 0x00035420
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

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x000372CF File Offset: 0x000354CF
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x000372D3 File Offset: 0x000354D3
		public override short RecordId
		{
			get
			{
				return -3810;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x000372DA File Offset: 0x000354DA
		public override string RecordName
		{
			get
			{
				return "SplitMenuColors";
			}
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000372E4 File Offset: 0x000354E4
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
				"  Options: 0x",
				HexDump.ToHex(this.Options),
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

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x000373C6 File Offset: 0x000355C6
		// (set) Token: 0x06001476 RID: 5238 RVA: 0x000373CE File Offset: 0x000355CE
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

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x000373D7 File Offset: 0x000355D7
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x000373DF File Offset: 0x000355DF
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

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x000373E8 File Offset: 0x000355E8
		// (set) Token: 0x0600147A RID: 5242 RVA: 0x000373F0 File Offset: 0x000355F0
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

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x000373F9 File Offset: 0x000355F9
		// (set) Token: 0x0600147C RID: 5244 RVA: 0x00037401 File Offset: 0x00035601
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

		// Token: 0x04000918 RID: 2328
		public const short RECORD_ID = -3810;

		// Token: 0x04000919 RID: 2329
		public const string RECORD_DESCRIPTION = "MsofbtSplitMenuColors";

		// Token: 0x0400091A RID: 2330
		private int field_1_color1;

		// Token: 0x0400091B RID: 2331
		private int field_2_color2;

		// Token: 0x0400091C RID: 2332
		private int field_3_color3;

		// Token: 0x0400091D RID: 2333
		private int field_4_color4;
	}
}
