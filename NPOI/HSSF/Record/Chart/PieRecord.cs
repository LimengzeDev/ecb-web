using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000ED RID: 237
	public class PieRecord : StandardRecord
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001550F File Offset: 0x0001370F
		public PieRecord()
		{
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00015530 File Offset: 0x00013730
		public PieRecord(RecordInputStream ris)
		{
			this.field_1_anStart = ris.ReadShort();
			this.field_2_pcDonut = ris.ReadShort();
			this.field_3_option = ris.ReadShort();
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001557F File Offset: 0x0001377F
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00015582 File Offset: 0x00013782
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_anStart);
			out1.WriteShort((int)this.field_2_pcDonut);
			out1.WriteShort((int)this.field_3_option);
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x000155A8 File Offset: 0x000137A8
		public override short Sid
		{
			get
			{
				return 4121;
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x000155B0 File Offset: 0x000137B0
		public override object Clone()
		{
			return new PieRecord
			{
				Dount = this.Dount,
				HasShadow = this.HasShadow,
				ShowLdrLines = this.ShowLdrLines,
				Start = this.Start
			};
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000155F4 File Offset: 0x000137F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PIE]").AppendLine().Append("   .anStart             =").Append(HexDump.ToHex(this.field_1_anStart)).Append("(").Append(this.field_1_anStart).AppendLine(")").Append("   .anDount             =").Append(HexDump.ToHex(this.field_2_pcDonut)).Append("(").Append(this.field_2_pcDonut).AppendLine(")").Append("   .option              =").Append(HexDump.ToHex(this.field_3_option)).Append("(").Append(this.field_3_option).AppendLine(")").Append("       .fHasShadow         =").Append(this.HasShadow).AppendLine().Append("       .fShowLdrLines      =").Append(this.ShowLdrLines).AppendLine().AppendLine("[/PIE]");
			return stringBuilder.ToString();
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00015707 File Offset: 0x00013907
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x0001570F File Offset: 0x0001390F
		public int Start
		{
			get
			{
				return (int)this.field_1_anStart;
			}
			set
			{
				this.field_1_anStart = (short)value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00015719 File Offset: 0x00013919
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00015721 File Offset: 0x00013921
		public int Dount
		{
			get
			{
				return (int)this.field_2_pcDonut;
			}
			set
			{
				this.field_2_pcDonut = (short)value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001572B File Offset: 0x0001392B
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x0001573E File Offset: 0x0001393E
		public bool HasShadow
		{
			get
			{
				return this.fHasShadow.IsSet((int)this.field_3_option);
			}
			set
			{
				this.field_3_option = this.fHasShadow.SetShortBoolean(this.field_3_option, value);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00015758 File Offset: 0x00013958
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0001576B File Offset: 0x0001396B
		public bool ShowLdrLines
		{
			get
			{
				return this.fShowLdrLines.IsSet((int)this.field_3_option);
			}
			set
			{
				this.field_3_option = this.fShowLdrLines.SetShortBoolean(this.field_3_option, value);
			}
		}

		// Token: 0x04000415 RID: 1045
		public const short sid = 4121;

		// Token: 0x04000416 RID: 1046
		private short field_1_anStart;

		// Token: 0x04000417 RID: 1047
		private short field_2_pcDonut;

		// Token: 0x04000418 RID: 1048
		private short field_3_option;

		// Token: 0x04000419 RID: 1049
		private BitField fHasShadow = BitFieldFactory.GetInstance(1);

		// Token: 0x0400041A RID: 1050
		private BitField fShowLdrLines = BitFieldFactory.GetInstance(2);
	}
}
