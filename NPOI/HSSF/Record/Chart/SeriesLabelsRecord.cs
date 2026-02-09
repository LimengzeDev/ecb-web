using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E9 RID: 489
	public class SeriesLabelsRecord : StandardRecord
	{
		// Token: 0x06001158 RID: 4440 RVA: 0x0004005C File Offset: 0x0003E25C
		public SeriesLabelsRecord()
		{
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x000400BC File Offset: 0x0003E2BC
		public SeriesLabelsRecord(RecordInputStream in1)
		{
			this.field_1_formatFlags = in1.ReadShort();
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00040128 File Offset: 0x0003E328
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ATTACHEDLABEL]\n");
			stringBuilder.Append("    .formatFlags          = ").Append("0x").Append(HexDump.ToHex(this.FormatFlags)).Append(" (").Append(this.FormatFlags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .showActual               = ").Append(this.IsShowActual).Append('\n');
			stringBuilder.Append("         .showPercent              = ").Append(this.IsShowPercent).Append('\n');
			stringBuilder.Append("         .labelAsPercentage        = ").Append(this.IsLabelAsPercentage).Append('\n');
			stringBuilder.Append("         .smoothedLine             = ").Append(this.IsSmoothedLine).Append('\n');
			stringBuilder.Append("         .showLabel                = ").Append(this.IsShowLabel).Append('\n');
			stringBuilder.Append("         .showBubbleSizes          = ").Append(this.IsShowBubbleSizes).Append('\n');
			stringBuilder.Append("[/ATTACHEDLABEL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0004025E File Offset: 0x0003E45E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatFlags);
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0004026C File Offset: 0x0003E46C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x0004026F File Offset: 0x0003E46F
		public override short Sid
		{
			get
			{
				return SeriesLabelsRecord.sid;
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00040278 File Offset: 0x0003E478
		public override object Clone()
		{
			return new SeriesLabelsRecord
			{
				field_1_formatFlags = this.field_1_formatFlags
			};
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x00040298 File Offset: 0x0003E498
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x000402A0 File Offset: 0x0003E4A0
		public short FormatFlags
		{
			get
			{
				return this.field_1_formatFlags;
			}
			set
			{
				this.field_1_formatFlags = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x000402A9 File Offset: 0x0003E4A9
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x000402BC File Offset: 0x0003E4BC
		public bool IsShowActual
		{
			get
			{
				return this.showActual.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.showActual.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000402D6 File Offset: 0x0003E4D6
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x000402E9 File Offset: 0x0003E4E9
		public bool IsShowPercent
		{
			get
			{
				return this.showPercent.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.showPercent.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x00040303 File Offset: 0x0003E503
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x00040316 File Offset: 0x0003E516
		public bool IsLabelAsPercentage
		{
			get
			{
				return this.labelAsPercentage.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.labelAsPercentage.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x00040330 File Offset: 0x0003E530
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x00040343 File Offset: 0x0003E543
		public bool IsSmoothedLine
		{
			get
			{
				return this.smoothedLine.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.smoothedLine.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0004035D File Offset: 0x0003E55D
		// (set) Token: 0x0600116A RID: 4458 RVA: 0x00040370 File Offset: 0x0003E570
		public bool IsShowLabel
		{
			get
			{
				return this.showLabel.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.showLabel.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0004038A File Offset: 0x0003E58A
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x0004039D File Offset: 0x0003E59D
		public bool IsShowBubbleSizes
		{
			get
			{
				return this.showBubbleSizes.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.showBubbleSizes.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x04000A02 RID: 2562
		public static short sid = 4108;

		// Token: 0x04000A03 RID: 2563
		private short field_1_formatFlags;

		// Token: 0x04000A04 RID: 2564
		private BitField showActual = BitFieldFactory.GetInstance(1);

		// Token: 0x04000A05 RID: 2565
		private BitField showPercent = BitFieldFactory.GetInstance(2);

		// Token: 0x04000A06 RID: 2566
		private BitField labelAsPercentage = BitFieldFactory.GetInstance(4);

		// Token: 0x04000A07 RID: 2567
		private BitField smoothedLine = BitFieldFactory.GetInstance(8);

		// Token: 0x04000A08 RID: 2568
		private BitField showLabel = BitFieldFactory.GetInstance(16);

		// Token: 0x04000A09 RID: 2569
		private BitField showBubbleSizes = BitFieldFactory.GetInstance(32);
	}
}
