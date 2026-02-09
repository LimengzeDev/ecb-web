using System;
using System.IO;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200018B RID: 395
	public class EscherBSERecord : EscherRecord
	{
		// Token: 0x06000E91 RID: 3729 RVA: 0x00026140 File Offset: 0x00024340
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			this.field_1_blipTypeWin32 = data[num2];
			this.field_2_blipTypeMacOS = data[num2 + 1];
			Array.Copy(data, num2 + 2, this.field_3_uid = new byte[16], 0, 16);
			this.field_4_tag = LittleEndian.GetShort(data, num2 + 18);
			this.field_5_size = LittleEndian.GetInt(data, num2 + 20);
			this.field_6_ref = LittleEndian.GetInt(data, num2 + 24);
			this.field_7_offset = LittleEndian.GetInt(data, num2 + 28);
			this.field_8_usage = data[num2 + 32];
			this.field_9_name = data[num2 + 33];
			this.field_10_unused2 = data[num2 + 34];
			this.field_11_unused3 = data[num2 + 35];
			num -= 36;
			int num3 = 0;
			if (num > 0)
			{
				this.field_12_blipRecord = (EscherBlipRecord)recordFactory.CreateRecord(data, num2 + 36);
				num3 = this.field_12_blipRecord.FillFields(data, num2 + 36, recordFactory);
			}
			num2 += 36 + num3;
			num -= num3;
			this.remainingData = new byte[num];
			Array.Copy(data, num2, this.remainingData, 0, num);
			return num + 8 + 36 + ((this.field_12_blipRecord == null) ? 0 : this.field_12_blipRecord.RecordSize);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00026270 File Offset: 0x00024470
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			int num = (this.field_12_blipRecord == null) ? 0 : this.field_12_blipRecord.RecordSize;
			int value = this.remainingData.Length + 36 + num;
			LittleEndian.PutInt(data, offset + 4, value);
			data[offset + 8] = this.field_1_blipTypeWin32;
			data[offset + 9] = this.field_2_blipTypeMacOS;
			for (int i = 0; i < 16; i++)
			{
				data[offset + 10 + i] = this.field_3_uid[i];
			}
			LittleEndian.PutShort(data, offset + 26, this.field_4_tag);
			LittleEndian.PutInt(data, offset + 28, this.field_5_size);
			LittleEndian.PutInt(data, offset + 32, this.field_6_ref);
			LittleEndian.PutInt(data, offset + 36, this.field_7_offset);
			data[offset + 40] = this.field_8_usage;
			data[offset + 41] = this.field_9_name;
			data[offset + 42] = this.field_10_unused2;
			data[offset + 43] = this.field_11_unused3;
			int num2 = 0;
			if (this.field_12_blipRecord != null)
			{
				num2 = this.field_12_blipRecord.Serialize(offset + 44, data);
			}
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			Array.Copy(this.remainingData, 0, data, offset + 44 + num2, this.remainingData.Length);
			int num3 = offset + 8 + 36 + this.remainingData.Length + num2;
			listener.AfterRecordSerialize(num3, this.RecordId, num3 - offset, this);
			return num3 - offset;
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00026416 File Offset: 0x00024616
		public override int RecordSize
		{
			get
			{
				return 44 + this.field_12_blipRecord.RecordSize + ((this.remainingData == null) ? 0 : this.remainingData.Length);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x0002643A File Offset: 0x0002463A
		public override string RecordName
		{
			get
			{
				return "BSE";
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00026441 File Offset: 0x00024641
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x00026449 File Offset: 0x00024649
		public byte BlipTypeWin32
		{
			get
			{
				return this.field_1_blipTypeWin32;
			}
			set
			{
				this.field_1_blipTypeWin32 = value;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x00026452 File Offset: 0x00024652
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0002645A File Offset: 0x0002465A
		public byte BlipTypeMacOS
		{
			get
			{
				return this.field_2_blipTypeMacOS;
			}
			set
			{
				this.field_2_blipTypeMacOS = value;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00026463 File Offset: 0x00024663
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x0002646B File Offset: 0x0002466B
		public byte[] UID
		{
			get
			{
				return this.field_3_uid;
			}
			set
			{
				this.field_3_uid = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x00026474 File Offset: 0x00024674
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x0002647C File Offset: 0x0002467C
		public short Tag
		{
			get
			{
				return this.field_4_tag;
			}
			set
			{
				this.field_4_tag = value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00026485 File Offset: 0x00024685
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x0002648D File Offset: 0x0002468D
		public int Size
		{
			get
			{
				return this.field_5_size;
			}
			set
			{
				this.field_5_size = value;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00026496 File Offset: 0x00024696
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x0002649E File Offset: 0x0002469E
		public int Ref
		{
			get
			{
				return this.field_6_ref;
			}
			set
			{
				this.field_6_ref = value;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x000264A7 File Offset: 0x000246A7
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x000264AF File Offset: 0x000246AF
		public int Offset
		{
			get
			{
				return this.field_7_offset;
			}
			set
			{
				this.field_7_offset = value;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x000264B8 File Offset: 0x000246B8
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x000264C0 File Offset: 0x000246C0
		public byte Usage
		{
			get
			{
				return this.field_8_usage;
			}
			set
			{
				this.field_8_usage = value;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x000264C9 File Offset: 0x000246C9
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x000264D1 File Offset: 0x000246D1
		public byte Name
		{
			get
			{
				return this.field_9_name;
			}
			set
			{
				this.field_9_name = value;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x000264DA File Offset: 0x000246DA
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x000264E2 File Offset: 0x000246E2
		public byte Unused2
		{
			get
			{
				return this.field_10_unused2;
			}
			set
			{
				this.field_10_unused2 = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x000264EB File Offset: 0x000246EB
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x000264F3 File Offset: 0x000246F3
		public byte Unused3
		{
			get
			{
				return this.field_11_unused3;
			}
			set
			{
				this.field_11_unused3 = value;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x000264FC File Offset: 0x000246FC
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00026504 File Offset: 0x00024704
		public EscherBlipRecord BlipRecord
		{
			get
			{
				return this.field_12_blipRecord;
			}
			set
			{
				this.field_12_blipRecord = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0002650D File Offset: 0x0002470D
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x00026515 File Offset: 0x00024715
		public byte[] RemainingData
		{
			get
			{
				return this.remainingData;
			}
			set
			{
				this.remainingData = value;
			}
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00026520 File Offset: 0x00024720
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
				memoryStream.ToString();
			}
			catch (Exception ex)
			{
				ex.ToString();
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4089),
				newLine,
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  BlipTypeWin32: ",
				this.field_1_blipTypeWin32,
				newLine,
				"  BlipTypeMacOS: ",
				this.field_2_blipTypeMacOS,
				newLine,
				"  SUID: ",
				HexDump.ToHex(this.field_3_uid),
				newLine,
				"  Tag: ",
				this.field_4_tag,
				newLine,
				"  Size: ",
				this.field_5_size,
				newLine,
				"  Ref: ",
				this.field_6_ref,
				newLine,
				"  Offset: ",
				this.field_7_offset,
				newLine,
				"  Usage: ",
				this.field_8_usage,
				newLine,
				"  Name: ",
				this.field_9_name,
				newLine,
				"  Unused2: ",
				this.field_10_unused2,
				newLine,
				"  Unused3: ",
				this.field_11_unused3,
				newLine,
				"  blipRecord: ",
				(this.field_12_blipRecord == null) ? "null" : this.field_12_blipRecord.ToString(),
				newLine
			});
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00026734 File Offset: 0x00024934
		public string GetBlipType(byte b)
		{
			switch (b)
			{
			case 0:
				return " ERROR";
			case 1:
				return " UNKNOWN";
			case 2:
				return " EMF";
			case 3:
				return " WMF";
			case 4:
				return " PICT";
			case 5:
				return " JPEG";
			case 6:
				return " PNG";
			case 7:
				return " DIB";
			default:
				if (b < 32)
				{
					return " NotKnown";
				}
				return " Client";
			}
		}

		// Token: 0x040005CF RID: 1487
		public const short RECORD_ID = -4089;

		// Token: 0x040005D0 RID: 1488
		public const string RECORD_DESCRIPTION = "MsofbtBSE";

		// Token: 0x040005D1 RID: 1489
		public const byte BT_ERROR = 0;

		// Token: 0x040005D2 RID: 1490
		public const byte BT_UNKNOWN = 1;

		// Token: 0x040005D3 RID: 1491
		public const byte BT_EMF = 2;

		// Token: 0x040005D4 RID: 1492
		public const byte BT_WMF = 3;

		// Token: 0x040005D5 RID: 1493
		public const byte BT_PICT = 4;

		// Token: 0x040005D6 RID: 1494
		public const byte BT_JPEG = 5;

		// Token: 0x040005D7 RID: 1495
		public const byte BT_PNG = 6;

		// Token: 0x040005D8 RID: 1496
		public const byte BT_DIB = 7;

		// Token: 0x040005D9 RID: 1497
		private byte field_1_blipTypeWin32;

		// Token: 0x040005DA RID: 1498
		private byte field_2_blipTypeMacOS;

		// Token: 0x040005DB RID: 1499
		private byte[] field_3_uid;

		// Token: 0x040005DC RID: 1500
		private short field_4_tag;

		// Token: 0x040005DD RID: 1501
		private int field_5_size;

		// Token: 0x040005DE RID: 1502
		private int field_6_ref;

		// Token: 0x040005DF RID: 1503
		private int field_7_offset;

		// Token: 0x040005E0 RID: 1504
		private byte field_8_usage;

		// Token: 0x040005E1 RID: 1505
		private byte field_9_name;

		// Token: 0x040005E2 RID: 1506
		private byte field_10_unused2;

		// Token: 0x040005E3 RID: 1507
		private byte field_11_unused3;

		// Token: 0x040005E4 RID: 1508
		private EscherBlipRecord field_12_blipRecord;

		// Token: 0x040005E5 RID: 1509
		private byte[] remainingData;
	}
}
