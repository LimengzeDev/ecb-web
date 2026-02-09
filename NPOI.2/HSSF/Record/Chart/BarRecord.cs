using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001B7 RID: 439
	public class BarRecord : StandardRecord
	{
		// Token: 0x060010B5 RID: 4277 RVA: 0x0002C746 File Offset: 0x0002A946
		public BarRecord()
		{
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0002C780 File Offset: 0x0002A980
		public BarRecord(RecordInputStream in1)
		{
			this.field_1_barSpace = in1.ReadShort();
			this.field_2_categorySpace = in1.ReadShort();
			this.field_3_formatFlags = in1.ReadShort();
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0002C7E8 File Offset: 0x0002A9E8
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

		// Token: 0x060010B8 RID: 4280 RVA: 0x0002C984 File Offset: 0x0002AB84
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_barSpace);
			out1.WriteShort((int)this.field_2_categorySpace);
			out1.WriteShort((int)this.field_3_formatFlags);
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0002C9AA File Offset: 0x0002ABAA
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x0002C9AD File Offset: 0x0002ABAD
		public override short Sid
		{
			get
			{
				return 4119;
			}
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0002C9B4 File Offset: 0x0002ABB4
		public override object Clone()
		{
			return new BarRecord
			{
				field_1_barSpace = this.field_1_barSpace,
				field_2_categorySpace = this.field_2_categorySpace,
				field_3_formatFlags = this.field_3_formatFlags
			};
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x0002C9EC File Offset: 0x0002ABEC
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x0002C9F4 File Offset: 0x0002ABF4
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

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x0002C9FD File Offset: 0x0002ABFD
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x0002CA05 File Offset: 0x0002AC05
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

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0002CA0E File Offset: 0x0002AC0E
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0002CA16 File Offset: 0x0002AC16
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

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0002CA1F File Offset: 0x0002AC1F
		// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0002CA32 File Offset: 0x0002AC32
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

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0002CA4C File Offset: 0x0002AC4C
		// (set) Token: 0x060010C5 RID: 4293 RVA: 0x0002CA5F File Offset: 0x0002AC5F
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

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0002CA79 File Offset: 0x0002AC79
		// (set) Token: 0x060010C7 RID: 4295 RVA: 0x0002CA8C File Offset: 0x0002AC8C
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

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0002CAA6 File Offset: 0x0002ACA6
		// (set) Token: 0x060010C9 RID: 4297 RVA: 0x0002CAB9 File Offset: 0x0002ACB9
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

		// Token: 0x04000748 RID: 1864
		public const short sid = 4119;

		// Token: 0x04000749 RID: 1865
		private short field_1_barSpace;

		// Token: 0x0400074A RID: 1866
		private short field_2_categorySpace;

		// Token: 0x0400074B RID: 1867
		private short field_3_formatFlags;

		// Token: 0x0400074C RID: 1868
		private BitField horizontal = BitFieldFactory.GetInstance(1);

		// Token: 0x0400074D RID: 1869
		private BitField stacked = BitFieldFactory.GetInstance(2);

		// Token: 0x0400074E RID: 1870
		private BitField DisplayAsPercentage = BitFieldFactory.GetInstance(4);

		// Token: 0x0400074F RID: 1871
		private BitField shadow = BitFieldFactory.GetInstance(8);
	}
}
