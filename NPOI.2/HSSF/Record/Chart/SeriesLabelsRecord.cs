using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000274 RID: 628
	public class SeriesLabelsRecord : StandardRecord
	{
		// Token: 0x060016A4 RID: 5796 RVA: 0x0003D524 File Offset: 0x0003B724
		public SeriesLabelsRecord()
		{
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0003D584 File Offset: 0x0003B784
		public SeriesLabelsRecord(RecordInputStream in1)
		{
			this.field_1_formatFlags = in1.ReadShort();
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0003D5F0 File Offset: 0x0003B7F0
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

		// Token: 0x060016A7 RID: 5799 RVA: 0x0003D726 File Offset: 0x0003B926
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatFlags);
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060016A8 RID: 5800 RVA: 0x0003D734 File Offset: 0x0003B934
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x0003D737 File Offset: 0x0003B937
		public override short Sid
		{
			get
			{
				return SeriesLabelsRecord.sid;
			}
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0003D740 File Offset: 0x0003B940
		public override object Clone()
		{
			return new SeriesLabelsRecord
			{
				field_1_formatFlags = this.field_1_formatFlags
			};
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060016AB RID: 5803 RVA: 0x0003D760 File Offset: 0x0003B960
		// (set) Token: 0x060016AC RID: 5804 RVA: 0x0003D768 File Offset: 0x0003B968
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

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x0003D771 File Offset: 0x0003B971
		// (set) Token: 0x060016AE RID: 5806 RVA: 0x0003D784 File Offset: 0x0003B984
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

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x0003D79E File Offset: 0x0003B99E
		// (set) Token: 0x060016B0 RID: 5808 RVA: 0x0003D7B1 File Offset: 0x0003B9B1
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

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x0003D7CB File Offset: 0x0003B9CB
		// (set) Token: 0x060016B2 RID: 5810 RVA: 0x0003D7DE File Offset: 0x0003B9DE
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

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060016B3 RID: 5811 RVA: 0x0003D7F8 File Offset: 0x0003B9F8
		// (set) Token: 0x060016B4 RID: 5812 RVA: 0x0003D80B File Offset: 0x0003BA0B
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

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x0003D825 File Offset: 0x0003BA25
		// (set) Token: 0x060016B6 RID: 5814 RVA: 0x0003D838 File Offset: 0x0003BA38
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

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060016B7 RID: 5815 RVA: 0x0003D852 File Offset: 0x0003BA52
		// (set) Token: 0x060016B8 RID: 5816 RVA: 0x0003D865 File Offset: 0x0003BA65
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

		// Token: 0x040009FE RID: 2558
		public static short sid = 4108;

		// Token: 0x040009FF RID: 2559
		private short field_1_formatFlags;

		// Token: 0x04000A00 RID: 2560
		private BitField showActual = BitFieldFactory.GetInstance(1);

		// Token: 0x04000A01 RID: 2561
		private BitField showPercent = BitFieldFactory.GetInstance(2);

		// Token: 0x04000A02 RID: 2562
		private BitField labelAsPercentage = BitFieldFactory.GetInstance(4);

		// Token: 0x04000A03 RID: 2563
		private BitField smoothedLine = BitFieldFactory.GetInstance(8);

		// Token: 0x04000A04 RID: 2564
		private BitField showLabel = BitFieldFactory.GetInstance(16);

		// Token: 0x04000A05 RID: 2565
		private BitField showBubbleSizes = BitFieldFactory.GetInstance(32);
	}
}
