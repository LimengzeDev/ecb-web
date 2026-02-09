using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000230 RID: 560
	public class EscherSpgrRecord : EscherRecord
	{
		// Token: 0x0600147E RID: 5246 RVA: 0x00037414 File Offset: 0x00035614
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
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

		// Token: 0x0600147F RID: 5247 RVA: 0x000374A0 File Offset: 0x000356A0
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

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x00037542 File Offset: 0x00035742
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x00037546 File Offset: 0x00035746
		public override short RecordId
		{
			get
			{
				return -4087;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x0003754D File Offset: 0x0003574D
		public override string RecordName
		{
			get
			{
				return "Spgr";
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00037554 File Offset: 0x00035754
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
				"  Options: 0x",
				HexDump.ToHex(this.Options),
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

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x00037636 File Offset: 0x00035836
		// (set) Token: 0x06001485 RID: 5253 RVA: 0x0003763E File Offset: 0x0003583E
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

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x00037647 File Offset: 0x00035847
		// (set) Token: 0x06001487 RID: 5255 RVA: 0x0003764F File Offset: 0x0003584F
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

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x00037658 File Offset: 0x00035858
		// (set) Token: 0x06001489 RID: 5257 RVA: 0x00037660 File Offset: 0x00035860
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

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x00037669 File Offset: 0x00035869
		// (set) Token: 0x0600148B RID: 5259 RVA: 0x00037671 File Offset: 0x00035871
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

		// Token: 0x0400091E RID: 2334
		public const short RECORD_ID = -4087;

		// Token: 0x0400091F RID: 2335
		public const string RECORD_DESCRIPTION = "MsofbtSpgr";

		// Token: 0x04000920 RID: 2336
		private int field_1_rectX1;

		// Token: 0x04000921 RID: 2337
		private int field_2_rectY1;

		// Token: 0x04000922 RID: 2338
		private int field_3_rectX2;

		// Token: 0x04000923 RID: 2339
		private int field_4_rectY2;
	}
}
