using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B9 RID: 441
	public class BOFRecord : StandardRecord
	{
		// Token: 0x06000EA6 RID: 3750 RVA: 0x0003910C File Offset: 0x0003730C
		public BOFRecord()
		{
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00039114 File Offset: 0x00037314
		private BOFRecord(BOFRecordType type)
		{
			this.field_1_version = 6;
			this.field_2_type = (int)type;
			this.field_3_build = 4307;
			this.field_4_year = 1996;
			this.field_5_history = 1;
			this.field_6_rversion = 6;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0003914E File Offset: 0x0003734E
		public static BOFRecord CreateSheetBOF()
		{
			return new BOFRecord(BOFRecordType.Worksheet);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00039158 File Offset: 0x00037358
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

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x000391E0 File Offset: 0x000373E0
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x000391D7 File Offset: 0x000373D7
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

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000391F1 File Offset: 0x000373F1
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x000391E8 File Offset: 0x000373E8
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

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00039202 File Offset: 0x00037402
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x000391F9 File Offset: 0x000373F9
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

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0003920A File Offset: 0x0003740A
		// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x00039212 File Offset: 0x00037412
		public BOFRecordType Type
		{
			get
			{
				return (BOFRecordType)this.field_2_type;
			}
			set
			{
				this.field_2_type = (int)value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0003921C File Offset: 0x0003741C
		private string TypeName
		{
			get
			{
				BOFRecordType type = this.Type;
				if (type <= BOFRecordType.Worksheet)
				{
					switch (type)
					{
					case BOFRecordType.Workbook:
						return "workbook";
					case BOFRecordType.VBModule:
						return "vb module";
					default:
						if (type == BOFRecordType.Worksheet)
						{
							return "worksheet";
						}
						break;
					}
				}
				else
				{
					if (type == BOFRecordType.Chart)
					{
						return "chart";
					}
					if (type == BOFRecordType.Excel4Macro)
					{
						return "excel 4 macro";
					}
					if (type == BOFRecordType.WorkspaceFile)
					{
						return "workspace file";
					}
				}
				return "#error unknown type#";
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00039289 File Offset: 0x00037489
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x00039291 File Offset: 0x00037491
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

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0003929A File Offset: 0x0003749A
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x000392A2 File Offset: 0x000374A2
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

		// Token: 0x06000EB7 RID: 3767 RVA: 0x000392AC File Offset: 0x000374AC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOF RECORD]\n");
			stringBuilder.Append("    .version         = ").Append(StringUtil.ToHexString(this.Version)).Append("\n");
			stringBuilder.Append("    .type            = ").Append(StringUtil.ToHexString((int)this.Type)).Append("\n");
			stringBuilder.Append(" (").Append(this.TypeName).Append(")").Append("\n");
			stringBuilder.Append("    .build           = ").Append(StringUtil.ToHexString(this.Build)).Append("\n");
			stringBuilder.Append("    .buildyear       = ").Append(this.BuildYear).Append("\n");
			stringBuilder.Append("    .history         = ").Append(StringUtil.ToHexString(this.HistoryBitMask)).Append("\n");
			stringBuilder.Append("    .requiredversion = ").Append(StringUtil.ToHexString(this.RequiredVersion)).Append("\n");
			stringBuilder.Append("[/BOF RECORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x000393E8 File Offset: 0x000375E8
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.Version);
			out1.WriteShort((int)this.Type);
			out1.WriteShort(this.Build);
			out1.WriteShort(this.BuildYear);
			out1.WriteInt(this.HistoryBitMask);
			out1.WriteInt(this.RequiredVersion);
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0003943D File Offset: 0x0003763D
		protected override int DataSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00039441 File Offset: 0x00037641
		public override short Sid
		{
			get
			{
				return 2057;
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00039448 File Offset: 0x00037648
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

		// Token: 0x0400089C RID: 2204
		public const short sid = 2057;

		// Token: 0x0400089D RID: 2205
		public const short biff2_sid = 9;

		// Token: 0x0400089E RID: 2206
		public const short biff3_sid = 521;

		// Token: 0x0400089F RID: 2207
		public const short biff4_sid = 1033;

		// Token: 0x040008A0 RID: 2208
		public const short biff5_sid = 2057;

		// Token: 0x040008A1 RID: 2209
		public const short VERSION = 6;

		// Token: 0x040008A2 RID: 2210
		public const short BUILD = 4307;

		// Token: 0x040008A3 RID: 2211
		public const short BUILD_YEAR = 1996;

		// Token: 0x040008A4 RID: 2212
		public const short HISTORY_MASK = 65;

		// Token: 0x040008A5 RID: 2213
		private int field_1_version;

		// Token: 0x040008A6 RID: 2214
		private int field_2_type;

		// Token: 0x040008A7 RID: 2215
		private int field_3_build;

		// Token: 0x040008A8 RID: 2216
		private int field_4_year;

		// Token: 0x040008A9 RID: 2217
		private int field_5_history;

		// Token: 0x040008AA RID: 2218
		private int field_6_rversion;
	}
}
