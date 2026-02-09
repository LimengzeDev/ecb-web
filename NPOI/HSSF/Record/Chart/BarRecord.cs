using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001CD RID: 461
	public class BarRecord : StandardRecord
	{
		// Token: 0x06001013 RID: 4115 RVA: 0x0003C9C9 File Offset: 0x0003ABC9
		public BarRecord()
		{
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0003CA04 File Offset: 0x0003AC04
		public BarRecord(RecordInputStream in1)
		{
			this.field_1_barSpace = in1.ReadShort();
			this.field_2_categorySpace = in1.ReadShort();
			this.field_3_formatFlags = in1.ReadShort();
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0003CA6C File Offset: 0x0003AC6C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BAR]\n");
			stringBuilder.Append("    .barSpace             = ").Append("0x").Append(HexDump.ToHex(this.BarSpace)).Append(" (").Append(this.BarSpace).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .categorySpace        = ").Append("0x").Append(HexDump.ToHex(this.CategorySpace)).Append(" (").Append(this.CategorySpace).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .formatFlags          = ").Append("0x").Append(HexDump.ToHex(this.FormatFlags)).Append(" (").Append(this.FormatFlags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .horizontal               = ").Append(this.IsHorizontal).Append('\n');
			stringBuilder.Append("         .stacked                  = ").Append(this.IsStacked).Append('\n');
			stringBuilder.Append("         .DisplayAsPercentage      = ").Append(this.IsDisplayAsPercentage).Append('\n');
			stringBuilder.Append("         .shadow                   = ").Append(this.IsShadow).Append('\n');
			stringBuilder.Append("[/BAR]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0003CC08 File Offset: 0x0003AE08
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_barSpace);
			out1.WriteShort((int)this.field_2_categorySpace);
			out1.WriteShort((int)this.field_3_formatFlags);
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0003CC2E File Offset: 0x0003AE2E
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x0003CC31 File Offset: 0x0003AE31
		public override short Sid
		{
			get
			{
				return 4119;
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0003CC38 File Offset: 0x0003AE38
		public override object Clone()
		{
			return new BarRecord
			{
				field_1_barSpace = this.field_1_barSpace,
				field_2_categorySpace = this.field_2_categorySpace,
				field_3_formatFlags = this.field_3_formatFlags
			};
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x0003CC70 File Offset: 0x0003AE70
		// (set) Token: 0x0600101B RID: 4123 RVA: 0x0003CC78 File Offset: 0x0003AE78
		public short BarSpace
		{
			get
			{
				return this.field_1_barSpace;
			}
			set
			{
				this.field_1_barSpace = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x0003CC81 File Offset: 0x0003AE81
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x0003CC89 File Offset: 0x0003AE89
		public short CategorySpace
		{
			get
			{
				return this.field_2_categorySpace;
			}
			set
			{
				this.field_2_categorySpace = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x0003CC92 File Offset: 0x0003AE92
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x0003CC9A File Offset: 0x0003AE9A
		public short FormatFlags
		{
			get
			{
				return this.field_3_formatFlags;
			}
			set
			{
				this.field_3_formatFlags = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0003CCA3 File Offset: 0x0003AEA3
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x0003CCB6 File Offset: 0x0003AEB6
		public bool IsHorizontal
		{
			get
			{
				return this.horizontal.IsSet((int)this.field_3_formatFlags);
			}
			set
			{
				this.field_3_formatFlags = this.horizontal.SetShortBoolean(this.field_3_formatFlags, value);
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x0003CCD0 File Offset: 0x0003AED0
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x0003CCE3 File Offset: 0x0003AEE3
		public bool IsStacked
		{
			get
			{
				return this.stacked.IsSet((int)this.field_3_formatFlags);
			}
			set
			{
				this.field_3_formatFlags = this.stacked.SetShortBoolean(this.field_3_formatFlags, value);
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x0003CCFD File Offset: 0x0003AEFD
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x0003CD10 File Offset: 0x0003AF10
		public bool IsDisplayAsPercentage
		{
			get
			{
				return this.DisplayAsPercentage.IsSet((int)this.field_3_formatFlags);
			}
			set
			{
				this.field_3_formatFlags = this.DisplayAsPercentage.SetShortBoolean(this.field_3_formatFlags, value);
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0003CD2A File Offset: 0x0003AF2A
		// (set) Token: 0x06001027 RID: 4135 RVA: 0x0003CD3D File Offset: 0x0003AF3D
		public bool IsShadow
		{
			get
			{
				return this.shadow.IsSet((int)this.field_3_formatFlags);
			}
			set
			{
				this.field_3_formatFlags = this.shadow.SetShortBoolean(this.field_3_formatFlags, value);
			}
		}

		// Token: 0x04000956 RID: 2390
		public const short sid = 4119;

		// Token: 0x04000957 RID: 2391
		private short field_1_barSpace;

		// Token: 0x04000958 RID: 2392
		private short field_2_categorySpace;

		// Token: 0x04000959 RID: 2393
		private short field_3_formatFlags;

		// Token: 0x0400095A RID: 2394
		private BitField horizontal = BitFieldFactory.GetInstance(1);

		// Token: 0x0400095B RID: 2395
		private BitField stacked = BitFieldFactory.GetInstance(2);

		// Token: 0x0400095C RID: 2396
		private BitField DisplayAsPercentage = BitFieldFactory.GetInstance(4);

		// Token: 0x0400095D RID: 2397
		private BitField shadow = BitFieldFactory.GetInstance(8);
	}
}
