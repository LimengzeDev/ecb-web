using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000044 RID: 68
	public class AttachedLabelRecord : StandardRecord
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00007D8C File Offset: 0x00005F8C
		public AttachedLabelRecord()
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007DEC File Offset: 0x00005FEC
		public AttachedLabelRecord(RecordInputStream in1)
		{
			this.field_1_formatFlags = in1.ReadShort();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007E58 File Offset: 0x00006058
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

		// Token: 0x06000126 RID: 294 RVA: 0x00007F8E File Offset: 0x0000618E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatFlags);
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00007F9C File Offset: 0x0000619C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00007F9F File Offset: 0x0000619F
		public override short Sid
		{
			get
			{
				return 4108;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007FA8 File Offset: 0x000061A8
		public override object Clone()
		{
			return new AttachedLabelRecord
			{
				field_1_formatFlags = this.field_1_formatFlags
			};
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00007FC8 File Offset: 0x000061C8
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00007FD0 File Offset: 0x000061D0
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00007FD9 File Offset: 0x000061D9
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00007FEC File Offset: 0x000061EC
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00008006 File Offset: 0x00006206
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00008019 File Offset: 0x00006219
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00008033 File Offset: 0x00006233
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00008046 File Offset: 0x00006246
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00008060 File Offset: 0x00006260
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00008073 File Offset: 0x00006273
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000808D File Offset: 0x0000628D
		// (set) Token: 0x06000135 RID: 309 RVA: 0x000080A0 File Offset: 0x000062A0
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000080BA File Offset: 0x000062BA
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000080CD File Offset: 0x000062CD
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

		// Token: 0x04000121 RID: 289
		public const short sid = 4108;

		// Token: 0x04000122 RID: 290
		private short field_1_formatFlags;

		// Token: 0x04000123 RID: 291
		private BitField showActual = BitFieldFactory.GetInstance(1);

		// Token: 0x04000124 RID: 292
		private BitField showPercent = BitFieldFactory.GetInstance(2);

		// Token: 0x04000125 RID: 293
		private BitField labelAsPercentage = BitFieldFactory.GetInstance(4);

		// Token: 0x04000126 RID: 294
		private BitField smoothedLine = BitFieldFactory.GetInstance(8);

		// Token: 0x04000127 RID: 295
		private BitField showLabel = BitFieldFactory.GetInstance(16);

		// Token: 0x04000128 RID: 296
		private BitField showBubbleSizes = BitFieldFactory.GetInstance(32);
	}
}
