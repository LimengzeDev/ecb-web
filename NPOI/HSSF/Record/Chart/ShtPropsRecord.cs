using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200006A RID: 106
	public class ShtPropsRecord : StandardRecord
	{
		// Token: 0x06000240 RID: 576 RVA: 0x00009FE0 File Offset: 0x000081E0
		public ShtPropsRecord()
		{
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000A030 File Offset: 0x00008230
		public ShtPropsRecord(RecordInputStream in1)
		{
			this.field_1_flags = in1.ReadShort();
			this.field_2_mdBlank = (byte)in1.ReadByte();
			this.field_3_reserved = (byte)in1.ReadByte();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000A0A8 File Offset: 0x000082A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SHTPROPS]\n");
			stringBuilder.Append("    .flags                = ").Append("0x").Append(HexDump.ToHex(this.Flags)).Append(" (").Append(this.Flags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .chartTypeManuallyFormatted     = ").Append(this.IsManSerAlloc).Append('\n');
			stringBuilder.Append("         .plotVisibleOnly          = ").Append(this.IsPlotVisibleOnly).Append('\n');
			stringBuilder.Append("         .doNotSizeWithWindow      = ").Append(this.IsNotSizeWithWindow).Append('\n');
			stringBuilder.Append("         .defaultPlotDimensions     = ").Append(this.IsManPlotArea).Append('\n');
			stringBuilder.Append("         .autoPlotArea             = ").Append(this.IsAlwaysAutoPlotArea).Append('\n');
			stringBuilder.Append("    .empty                = ").Append("0x").Append(HexDump.ToHex(this.Blank)).Append(" (").Append(this.Blank).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SHTPROPS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000A211 File Offset: 0x00008411
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_flags);
			out1.WriteByte((int)this.field_2_mdBlank);
			out1.WriteByte(0);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000A232 File Offset: 0x00008432
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000A235 File Offset: 0x00008435
		public override short Sid
		{
			get
			{
				return 4164;
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000A23C File Offset: 0x0000843C
		public override object Clone()
		{
			return new ShtPropsRecord
			{
				field_1_flags = this.field_1_flags,
				field_2_mdBlank = this.field_2_mdBlank,
				field_3_reserved = this.field_3_reserved
			};
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000A274 File Offset: 0x00008474
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000A27C File Offset: 0x0000847C
		public short Flags
		{
			get
			{
				return this.field_1_flags;
			}
			set
			{
				this.field_1_flags = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000A285 File Offset: 0x00008485
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000A28D File Offset: 0x0000848D
		public byte Blank
		{
			get
			{
				return this.field_2_mdBlank;
			}
			set
			{
				this.field_2_mdBlank = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000A296 File Offset: 0x00008496
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000A2A9 File Offset: 0x000084A9
		public bool IsManSerAlloc
		{
			get
			{
				return this.manSerAlloc.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.manSerAlloc.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000A2C3 File Offset: 0x000084C3
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000A2D6 File Offset: 0x000084D6
		public bool IsPlotVisibleOnly
		{
			get
			{
				return this.plotVisibleOnly.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.plotVisibleOnly.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000A2F0 File Offset: 0x000084F0
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0000A303 File Offset: 0x00008503
		public bool IsNotSizeWithWindow
		{
			get
			{
				return this.doNotSizeWithWindow.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.doNotSizeWithWindow.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000A31D File Offset: 0x0000851D
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000A330 File Offset: 0x00008530
		public bool IsManPlotArea
		{
			get
			{
				return this.manPlotArea.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.manPlotArea.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000A34A File Offset: 0x0000854A
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000A35D File Offset: 0x0000855D
		public bool IsAlwaysAutoPlotArea
		{
			get
			{
				return this.alwaysAutoPlotArea.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.alwaysAutoPlotArea.SetShortBoolean(this.field_1_flags, value);
				if (value)
				{
					this.IsManPlotArea = value;
				}
			}
		}

		// Token: 0x04000198 RID: 408
		public const short sid = 4164;

		// Token: 0x04000199 RID: 409
		public const byte EMPTY_NOT_PLOTTED = 0;

		// Token: 0x0400019A RID: 410
		public const byte EMPTY_ZERO = 1;

		// Token: 0x0400019B RID: 411
		public const byte EMPTY_INTERPOLATED = 2;

		// Token: 0x0400019C RID: 412
		private short field_1_flags;

		// Token: 0x0400019D RID: 413
		private BitField manSerAlloc = BitFieldFactory.GetInstance(1);

		// Token: 0x0400019E RID: 414
		private BitField plotVisibleOnly = BitFieldFactory.GetInstance(2);

		// Token: 0x0400019F RID: 415
		private BitField doNotSizeWithWindow = BitFieldFactory.GetInstance(4);

		// Token: 0x040001A0 RID: 416
		private BitField manPlotArea = BitFieldFactory.GetInstance(8);

		// Token: 0x040001A1 RID: 417
		private BitField alwaysAutoPlotArea = BitFieldFactory.GetInstance(16);

		// Token: 0x040001A2 RID: 418
		private byte field_2_mdBlank;

		// Token: 0x040001A3 RID: 419
		private byte field_3_reserved;
	}
}
