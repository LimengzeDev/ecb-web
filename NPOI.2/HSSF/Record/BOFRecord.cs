using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000A0 RID: 160
	public class BOFRecord : Record
	{
		// Token: 0x060004EB RID: 1259 RVA: 0x0000C609 File Offset: 0x0000A809
		public BOFRecord()
		{
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000C614 File Offset: 0x0000A814
		private BOFRecord(int type)
		{
			this.field_1_version = (int)BOFRecord.VERSION;
			this.field_2_type = type;
			this.field_3_build = (int)BOFRecord.BUILD;
			this.field_4_year = (int)BOFRecord.BUILD_YEAR;
			this.field_5_history = 1;
			this.field_6_rversion = (int)BOFRecord.VERSION;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000C661 File Offset: 0x0000A861
		public static BOFRecord CreateSheetBOF()
		{
			return new BOFRecord(16);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000C66C File Offset: 0x0000A86C
		public BOFRecord(RecordInputStream in1)
		{
			this.field_1_version = (int)in1.ReadShort();
			this.field_2_type = (int)in1.ReadShort();
			if (in1.Remaining >= 2)
			{
				this.field_3_build = (int)in1.ReadShort();
			}
			if (in1.Remaining >= 2)
			{
				this.field_4_year = (int)in1.ReadShort();
			}
			if (in1.Remaining >= 4)
			{
				this.field_5_history = in1.ReadInt();
			}
			if (in1.Remaining >= 4)
			{
				this.field_6_rversion = in1.ReadInt();
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0000C6EB File Offset: 0x0000A8EB
		public int Version
		{
			get
			{
				return this.field_1_version;
			}
			set
			{
				this.field_1_version = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000C705 File Offset: 0x0000A905
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0000C6FC File Offset: 0x0000A8FC
		public int HistoryBitMask
		{
			get
			{
				return this.field_5_history;
			}
			set
			{
				this.field_5_history = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0000C716 File Offset: 0x0000A916
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0000C70D File Offset: 0x0000A90D
		public int RequiredVersion
		{
			get
			{
				return this.field_6_rversion;
			}
			set
			{
				this.field_6_rversion = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000C71E File Offset: 0x0000A91E
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0000C726 File Offset: 0x0000A926
		public int Type
		{
			get
			{
				return this.field_2_type;
			}
			set
			{
				this.field_2_type = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000C730 File Offset: 0x0000A930
		private string TypeName
		{
			get
			{
				int num = this.field_2_type;
				if (num <= 16)
				{
					switch (num)
					{
					case 5:
						return "workbook";
					case 6:
						return "vb module";
					default:
						if (num == 16)
						{
							return "worksheet";
						}
						break;
					}
				}
				else
				{
					if (num == 32)
					{
						return "chart";
					}
					if (num == 64)
					{
						return "excel 4 macro";
					}
					if (num == 256)
					{
						return "workspace file";
					}
				}
				return "#error unknown type#";
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000C79D File Offset: 0x0000A99D
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0000C7A5 File Offset: 0x0000A9A5
		public int Build
		{
			get
			{
				return this.field_3_build;
			}
			set
			{
				this.field_3_build = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000C7AE File Offset: 0x0000A9AE
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0000C7B6 File Offset: 0x0000A9B6
		public int BuildYear
		{
			get
			{
				return this.field_4_year;
			}
			set
			{
				this.field_4_year = value;
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000C7C0 File Offset: 0x0000A9C0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOF RECORD]\n");
			stringBuilder.Append("    .version         = ").Append(StringUtil.ToHexString(this.Version)).Append("\n");
			stringBuilder.Append("    .type            = ").Append(StringUtil.ToHexString(this.Type)).Append("\n");
			stringBuilder.Append(" (").Append(this.TypeName).Append(")").Append("\n");
			stringBuilder.Append("    .build           = ").Append(StringUtil.ToHexString(this.Build)).Append("\n");
			stringBuilder.Append("    .buildyear       = ").Append(this.BuildYear).Append("\n");
			stringBuilder.Append("    .history         = ").Append(StringUtil.ToHexString(this.HistoryBitMask)).Append("\n");
			stringBuilder.Append("    .requiredversion = ").Append(StringUtil.ToHexString(this.RequiredVersion)).Append("\n");
			stringBuilder.Append("[/BOF RECORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0000C8FC File Offset: 0x0000AAFC
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 2057);
			LittleEndian.PutShort(data, 2 + offset, 16);
			LittleEndian.PutShort(data, 4 + offset, (short)this.Version);
			LittleEndian.PutShort(data, 6 + offset, (short)this.Type);
			LittleEndian.PutShort(data, 8 + offset, (short)this.Build);
			LittleEndian.PutShort(data, 10 + offset, (short)this.BuildYear);
			LittleEndian.PutInt(data, 12 + offset, this.HistoryBitMask);
			LittleEndian.PutInt(data, 16 + offset, this.RequiredVersion);
			return this.RecordSize;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0000C987 File Offset: 0x0000AB87
		public override int RecordSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0000C98B File Offset: 0x0000AB8B
		public override short Sid
		{
			get
			{
				return 2057;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000C994 File Offset: 0x0000AB94
		public override object Clone()
		{
			return new BOFRecord
			{
				field_1_version = this.field_1_version,
				field_2_type = this.field_2_type,
				field_3_build = this.field_3_build,
				field_4_year = this.field_4_year,
				field_5_history = this.field_5_history,
				field_6_rversion = this.field_6_rversion
			};
		}

		// Token: 0x04000241 RID: 577
		public const short sid = 2057;

		// Token: 0x04000242 RID: 578
		public const short HISTORY_MASK = 65;

		// Token: 0x04000243 RID: 579
		public const short TYPE_WORKBOOK = 5;

		// Token: 0x04000244 RID: 580
		public const short TYPE_VB_MODULE = 6;

		// Token: 0x04000245 RID: 581
		public const short TYPE_WORKSHEET = 16;

		// Token: 0x04000246 RID: 582
		public const short TYPE_CHART = 32;

		// Token: 0x04000247 RID: 583
		public const short TYPE_EXCEL_4_MACRO = 64;

		// Token: 0x04000248 RID: 584
		public const short TYPE_WORKSPACE_FILE = 256;

		// Token: 0x04000249 RID: 585
		private int field_1_version;

		// Token: 0x0400024A RID: 586
		private int field_2_type;

		// Token: 0x0400024B RID: 587
		private int field_3_build;

		// Token: 0x0400024C RID: 588
		private int field_4_year;

		// Token: 0x0400024D RID: 589
		private int field_5_history;

		// Token: 0x0400024E RID: 590
		private int field_6_rversion;

		// Token: 0x0400024F RID: 591
		public static short VERSION = 6;

		// Token: 0x04000250 RID: 592
		public static short BUILD = 4307;

		// Token: 0x04000251 RID: 593
		public static short BUILD_YEAR = 1996;
	}
}
