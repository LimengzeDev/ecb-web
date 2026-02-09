using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000126 RID: 294
	public class EscherClientAnchorRecord : EscherRecord
	{
		// Token: 0x060007CE RID: 1998 RVA: 0x0001BE4C File Offset: 0x0001A04C
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			int num3 = 0;
			if (num != 4)
			{
				this.field_1_flag = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				this.field_2_col1 = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				this.field_3_dx1 = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				this.field_4_row1 = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				if (num >= 18)
				{
					this.field_5_dy1 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_6_col2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_7_dx2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_8_row2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_9_dy2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.shortRecord = false;
				}
				else
				{
					this.shortRecord = true;
				}
			}
			num -= num3;
			this.remainingData = new byte[num];
			Array.Copy(data, num2 + num3, this.remainingData, 0, num);
			return 8 + num3 + num;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0001BF58 File Offset: 0x0001A158
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = this.remainingData.Length + (this.shortRecord ? 8 : 18);
			LittleEndian.PutInt(data, offset + 4, value);
			LittleEndian.PutShort(data, offset + 8, this.field_1_flag);
			LittleEndian.PutShort(data, offset + 10, this.field_2_col1);
			LittleEndian.PutShort(data, offset + 12, this.field_3_dx1);
			LittleEndian.PutShort(data, offset + 14, this.field_4_row1);
			if (!this.shortRecord)
			{
				LittleEndian.PutShort(data, offset + 16, this.field_5_dy1);
				LittleEndian.PutShort(data, offset + 18, this.field_6_col2);
				LittleEndian.PutShort(data, offset + 20, this.field_7_dx2);
				LittleEndian.PutShort(data, offset + 22, this.field_8_row2);
				LittleEndian.PutShort(data, offset + 24, this.field_9_dy2);
			}
			Array.Copy(this.remainingData, 0, data, offset + (this.shortRecord ? 16 : 26), this.remainingData.Length);
			int num = offset + 8 + (this.shortRecord ? 8 : 18) + this.remainingData.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0001C0AF File Offset: 0x0001A2AF
		public override int RecordSize
		{
			get
			{
				return 8 + (this.shortRecord ? 8 : 18) + ((this.remainingData == null) ? 0 : this.remainingData.Length);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0001C0D4 File Offset: 0x0001A2D4
		public override short RecordId
		{
			get
			{
				return -4080;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0001C0DB File Offset: 0x0001A2DB
		public override string RecordName
		{
			get
			{
				return "ClientAnchor";
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001C0E4 File Offset: 0x0001A2E4
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				string text;
				try
				{
					HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
					text = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
				catch (Exception)
				{
					text = "error\n";
				}
				result = string.Concat(new object[]
				{
					base.GetType().Name,
					":",
					newLine,
					"  RecordId: 0x",
					HexDump.ToHex(-4080),
					newLine,
					"  Version: 0x",
					HexDump.ToHex(this.Version),
					newLine,
					"  Instance: 0x",
					HexDump.ToHex(this.Instance),
					newLine,
					"  Flag: ",
					this.field_1_flag,
					newLine,
					"  Col1: ",
					this.field_2_col1,
					newLine,
					"  DX1: ",
					this.field_3_dx1,
					newLine,
					"  Row1: ",
					this.field_4_row1,
					newLine,
					"  DY1: ",
					this.field_5_dy1,
					newLine,
					"  Col2: ",
					this.field_6_col2,
					newLine,
					"  DX2: ",
					this.field_7_dx2,
					newLine,
					"  Row2: ",
					this.field_8_row2,
					newLine,
					"  DY2: ",
					this.field_9_dy2,
					newLine,
					"  Extra Data:",
					newLine,
					text
				});
			}
			return result;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001C328 File Offset: 0x0001A528
		public override string ToXml(string tab)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				string text;
				try
				{
					HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
					text = HexDump.ToHex(memoryStream.ToArray());
				}
				catch (Exception)
				{
					text = "error\n";
				}
				if (text.Contains("No Data"))
				{
					text = "No Data";
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<Flag>").Append(this.field_1_flag).Append("</Flag>\n").Append(tab).Append("\t").Append("<Col1>").Append(this.field_2_col1).Append("</Col1>\n").Append(tab).Append("\t").Append("<DX1>").Append(this.field_3_dx1).Append("</DX1>\n").Append(tab).Append("\t").Append("<Row1>").Append(this.field_4_row1).Append("</Row1>\n").Append(tab).Append("\t").Append("<DY1>").Append(this.field_5_dy1).Append("</DY1>\n").Append(tab).Append("\t").Append("<Col2>").Append(this.field_6_col2).Append("</Col2>\n").Append(tab).Append("\t").Append("<DX2>").Append(this.field_7_dx2).Append("</DX2>\n").Append(tab).Append("\t").Append("<Row2>").Append(this.field_8_row2).Append("</Row2>\n").Append(tab).Append("\t").Append("<DY2>").Append(this.field_9_dy2).Append("</DY2>\n").Append(tab).Append("\t").Append("<ExtraData>").Append(text).Append("</ExtraData>\n");
				stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0001C600 File Offset: 0x0001A800
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x0001C608 File Offset: 0x0001A808
		public short Flag
		{
			get
			{
				return this.field_1_flag;
			}
			set
			{
				this.field_1_flag = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0001C611 File Offset: 0x0001A811
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x0001C619 File Offset: 0x0001A819
		public short Col1
		{
			get
			{
				return this.field_2_col1;
			}
			set
			{
				this.field_2_col1 = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0001C622 File Offset: 0x0001A822
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x0001C62A File Offset: 0x0001A82A
		public short Dx1
		{
			get
			{
				return this.field_3_dx1;
			}
			set
			{
				this.field_3_dx1 = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0001C633 File Offset: 0x0001A833
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0001C63B File Offset: 0x0001A83B
		public short Row1
		{
			get
			{
				return this.field_4_row1;
			}
			set
			{
				this.field_4_row1 = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0001C644 File Offset: 0x0001A844
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x0001C64C File Offset: 0x0001A84C
		public short Dy1
		{
			get
			{
				return this.field_5_dy1;
			}
			set
			{
				this.shortRecord = false;
				this.field_5_dy1 = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0001C65C File Offset: 0x0001A85C
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x0001C664 File Offset: 0x0001A864
		public short Col2
		{
			get
			{
				return this.field_6_col2;
			}
			set
			{
				this.shortRecord = false;
				this.field_6_col2 = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001C674 File Offset: 0x0001A874
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x0001C67C File Offset: 0x0001A87C
		public short Dx2
		{
			get
			{
				return this.field_7_dx2;
			}
			set
			{
				this.shortRecord = false;
				this.field_7_dx2 = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0001C68C File Offset: 0x0001A88C
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0001C694 File Offset: 0x0001A894
		public short Row2
		{
			get
			{
				return this.field_8_row2;
			}
			set
			{
				this.shortRecord = false;
				this.field_8_row2 = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0001C6A4 File Offset: 0x0001A8A4
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0001C6AC File Offset: 0x0001A8AC
		public short Dy2
		{
			get
			{
				return this.field_9_dy2;
			}
			set
			{
				this.field_9_dy2 = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0001C6B5 File Offset: 0x0001A8B5
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0001C6BD File Offset: 0x0001A8BD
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

		// Token: 0x040004F8 RID: 1272
		public const short RECORD_ID = -4080;

		// Token: 0x040004F9 RID: 1273
		public const string RECORD_DESCRIPTION = "MsofbtClientAnchor";

		// Token: 0x040004FA RID: 1274
		private short field_1_flag;

		// Token: 0x040004FB RID: 1275
		private short field_2_col1;

		// Token: 0x040004FC RID: 1276
		private short field_3_dx1;

		// Token: 0x040004FD RID: 1277
		private short field_4_row1;

		// Token: 0x040004FE RID: 1278
		private short field_5_dy1;

		// Token: 0x040004FF RID: 1279
		private short field_6_col2;

		// Token: 0x04000500 RID: 1280
		private short field_7_dx2;

		// Token: 0x04000501 RID: 1281
		private short field_8_row2;

		// Token: 0x04000502 RID: 1282
		private short field_9_dy2;

		// Token: 0x04000503 RID: 1283
		private byte[] remainingData;

		// Token: 0x04000504 RID: 1284
		private bool shortRecord;
	}
}
