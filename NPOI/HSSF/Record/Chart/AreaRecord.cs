using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001CA RID: 458
	public class AreaRecord : StandardRecord
	{
		// Token: 0x06000FE2 RID: 4066 RVA: 0x0003C19C File Offset: 0x0003A39C
		public AreaRecord()
		{
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x0003C1C8 File Offset: 0x0003A3C8
		public AreaRecord(RecordInputStream in1)
		{
			this.field_1_formatFlags = in1.ReadShort();
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0003C200 File Offset: 0x0003A400
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AREA]\n");
			stringBuilder.Append("    .formatFlags          = ").Append("0x").Append(HexDump.ToHex(this.FormatFlags)).Append(" (").Append(this.FormatFlags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .stacked                  = ").Append(this.IsStacked).Append('\n');
			stringBuilder.Append("         .DisplayAsPercentage      = ").Append(this.IsDisplayAsPercentage).Append('\n');
			stringBuilder.Append("         .shadow                   = ").Append(this.IsShadow).Append('\n');
			stringBuilder.Append("[/AREA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0003C2DC File Offset: 0x0003A4DC
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatFlags);
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0003C2EA File Offset: 0x0003A4EA
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0003C2ED File Offset: 0x0003A4ED
		public override short Sid
		{
			get
			{
				return 4122;
			}
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0003C2F4 File Offset: 0x0003A4F4
		public override object Clone()
		{
			return new AreaRecord
			{
				field_1_formatFlags = this.field_1_formatFlags
			};
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0003C314 File Offset: 0x0003A514
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x0003C31C File Offset: 0x0003A51C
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

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0003C325 File Offset: 0x0003A525
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x0003C338 File Offset: 0x0003A538
		public bool IsStacked
		{
			get
			{
				return this.stacked.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.stacked.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0003C352 File Offset: 0x0003A552
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x0003C365 File Offset: 0x0003A565
		public bool IsDisplayAsPercentage
		{
			get
			{
				return this.DisplayAsPercentage.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.DisplayAsPercentage.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0003C37F File Offset: 0x0003A57F
		// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x0003C392 File Offset: 0x0003A592
		public bool IsShadow
		{
			get
			{
				return this.shadow.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.shadow.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x04000940 RID: 2368
		public const short sid = 4122;

		// Token: 0x04000941 RID: 2369
		private short field_1_formatFlags;

		// Token: 0x04000942 RID: 2370
		private BitField stacked = BitFieldFactory.GetInstance(1);

		// Token: 0x04000943 RID: 2371
		private BitField DisplayAsPercentage = BitFieldFactory.GetInstance(2);

		// Token: 0x04000944 RID: 2372
		private BitField shadow = BitFieldFactory.GetInstance(4);
	}
}
