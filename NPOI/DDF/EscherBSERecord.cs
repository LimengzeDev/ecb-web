using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000124 RID: 292
	public class EscherBSERecord : EscherRecord
	{
		// Token: 0x0600079C RID: 1948 RVA: 0x0001B0BC File Offset: 0x000192BC
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			this.field_1_blipTypeWin32 = data[num2];
			this.field_2_blipTypeMacOS = data[num2 + 1];
			this.field_3_uid = new byte[16];
			Array.Copy(data, num2 + 2, this.field_3_uid, 0, 16);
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
			this._remainingData = new byte[num];
			Array.Copy(data, num2, this._remainingData, 0, num);
			return num + 8 + 36 + ((this.field_12_blipRecord == null) ? 0 : this.field_12_blipRecord.RecordSize);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001B1F0 File Offset: 0x000193F0
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			if (this._remainingData == null)
			{
				this._remainingData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			if (this._remainingData == null)
			{
				this._remainingData = new byte[0];
			}
			int num = (this.field_12_blipRecord == null) ? 0 : this.field_12_blipRecord.RecordSize;
			int value = this._remainingData.Length + 36 + num;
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
			if (this._remainingData == null)
			{
				this._remainingData = new byte[0];
			}
			Array.Copy(this._remainingData, 0, data, offset + 44 + num2, this._remainingData.Length);
			int num3 = offset + 8 + 36 + this._remainingData.Length + num2;
			listener.AfterRecordSerialize(num3, this.RecordId, num3 - offset, this);
			return num3 - offset;
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0001B398 File Offset: 0x00019598
		public override int RecordSize
		{
			get
			{
				int num = 0;
				if (this.field_12_blipRecord != null)
				{
					num = this.field_12_blipRecord.RecordSize;
				}
				int num2 = 0;
				if (this._remainingData != null)
				{
					num2 = this._remainingData.Length;
				}
				return 44 + num + num2;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0001B3D4 File Offset: 0x000195D4
		public override string RecordName
		{
			get
			{
				return "BSE";
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0001B3DB File Offset: 0x000195DB
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x0001B3E3 File Offset: 0x000195E3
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

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0001B3EC File Offset: 0x000195EC
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x0001B3F4 File Offset: 0x000195F4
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

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0001B3FD File Offset: 0x000195FD
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x0001B405 File Offset: 0x00019605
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

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0001B40E File Offset: 0x0001960E
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x0001B416 File Offset: 0x00019616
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

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0001B41F File Offset: 0x0001961F
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x0001B427 File Offset: 0x00019627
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

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x0001B430 File Offset: 0x00019630
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x0001B438 File Offset: 0x00019638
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

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0001B441 File Offset: 0x00019641
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x0001B449 File Offset: 0x00019649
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

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x0001B452 File Offset: 0x00019652
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x0001B45A File Offset: 0x0001965A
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

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001B463 File Offset: 0x00019663
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0001B46B File Offset: 0x0001966B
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001B474 File Offset: 0x00019674
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0001B47C File Offset: 0x0001967C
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

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001B485 File Offset: 0x00019685
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0001B48D File Offset: 0x0001968D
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

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001B496 File Offset: 0x00019696
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0001B49E File Offset: 0x0001969E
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

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0001B4A7 File Offset: 0x000196A7
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x0001B4AF File Offset: 0x000196AF
		public byte[] RemainingData
		{
			get
			{
				return this._remainingData;
			}
			set
			{
				this._remainingData = value;
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001B4B8 File Offset: 0x000196B8
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				string text;
				try
				{
					HexDump.Dump(this._remainingData, 0L, memoryStream, 0);
					text = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
				catch (Exception ex)
				{
					text = ex.ToString();
				}
				result = string.Concat(new object[]
				{
					base.GetType().Name,
					":",
					newLine,
					"  RecordId: 0x",
					HexDump.ToHex(-4089),
					newLine,
					"  Version: 0x",
					HexDump.ToHex(this.Version),
					'\n',
					"  Instance: 0x",
					HexDump.ToHex(this.Instance),
					'\n',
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
					newLine,
					"  Extra Data:",
					newLine,
					text
				});
			}
			return result;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001B778 File Offset: 0x00019978
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<BlipTypeWin32>").Append(this.field_1_blipTypeWin32).Append("</BlipTypeWin32>\n").Append(tab).Append("\t").Append("<BlipTypeMacOS>").Append(this.field_2_blipTypeMacOS).Append("</BlipTypeMacOS>\n").Append(tab).Append("\t").Append("<SUID>").Append((this.field_3_uid == null) ? "" : HexDump.ToHex(this.field_3_uid)).Append("</SUID>\n").Append(tab).Append("\t").Append("<Tag>").Append(this.field_4_tag).Append("</Tag>\n").Append(tab).Append("\t").Append("<Size>").Append(this.field_5_size).Append("</Size>\n").Append(tab).Append("\t").Append("<Ref>").Append(this.field_6_ref).Append("</Ref>\n").Append(tab).Append("\t").Append("<Offset>").Append(this.field_7_offset).Append("</Offset>\n").Append(tab).Append("\t").Append("<Usage>").Append(this.field_8_usage).Append("</Usage>\n").Append(tab).Append("\t").Append("<Name>").Append(this.field_9_name).Append("</Name>\n").Append(tab).Append("\t").Append("<Unused2>").Append(this.field_10_unused2).Append("</Unused2>\n").Append(tab).Append("\t").Append("<Unused3>").Append(this.field_11_unused3).Append("</Unused3>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001BA18 File Offset: 0x00019C18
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

		// Token: 0x040004DB RID: 1243
		public const short RECORD_ID = -4089;

		// Token: 0x040004DC RID: 1244
		public const string RECORD_DESCRIPTION = "MsofbtBSE";

		// Token: 0x040004DD RID: 1245
		public const byte BT_ERROR = 0;

		// Token: 0x040004DE RID: 1246
		public const byte BT_UNKNOWN = 1;

		// Token: 0x040004DF RID: 1247
		public const byte BT_EMF = 2;

		// Token: 0x040004E0 RID: 1248
		public const byte BT_WMF = 3;

		// Token: 0x040004E1 RID: 1249
		public const byte BT_PICT = 4;

		// Token: 0x040004E2 RID: 1250
		public const byte BT_JPEG = 5;

		// Token: 0x040004E3 RID: 1251
		public const byte BT_PNG = 6;

		// Token: 0x040004E4 RID: 1252
		public const byte BT_DIB = 7;

		// Token: 0x040004E5 RID: 1253
		private byte field_1_blipTypeWin32;

		// Token: 0x040004E6 RID: 1254
		private byte field_2_blipTypeMacOS;

		// Token: 0x040004E7 RID: 1255
		private byte[] field_3_uid;

		// Token: 0x040004E8 RID: 1256
		private short field_4_tag;

		// Token: 0x040004E9 RID: 1257
		private int field_5_size;

		// Token: 0x040004EA RID: 1258
		private int field_6_ref;

		// Token: 0x040004EB RID: 1259
		private int field_7_offset;

		// Token: 0x040004EC RID: 1260
		private byte field_8_usage;

		// Token: 0x040004ED RID: 1261
		private byte field_9_name;

		// Token: 0x040004EE RID: 1262
		private byte field_10_unused2;

		// Token: 0x040004EF RID: 1263
		private byte field_11_unused3;

		// Token: 0x040004F0 RID: 1264
		private EscherBlipRecord field_12_blipRecord;

		// Token: 0x040004F1 RID: 1265
		private byte[] _remainingData;
	}
}
