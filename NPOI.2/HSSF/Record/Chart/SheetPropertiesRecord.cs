using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003FF RID: 1023
	public class SheetPropertiesRecord : StandardRecord
	{
		// Token: 0x060024C3 RID: 9411 RVA: 0x0006F284 File Offset: 0x0006D484
		public SheetPropertiesRecord()
		{
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x0006F2D4 File Offset: 0x0006D4D4
		public SheetPropertiesRecord(RecordInputStream in1)
		{
			this.field_1_flags = in1.ReadShort();
			this.field_2_empty = (byte)in1.ReadByte();
			this.field_3_reserved = (byte)in1.ReadByte();
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x0006F34C File Offset: 0x0006D54C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SHTPROPS]\n");
			stringBuilder.Append("    .flags                = ").Append("0x").Append(HexDump.ToHex(this.Flags)).Append(" (").Append(this.Flags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .chartTypeManuallyFormatted     = ").Append(this.IsChartTypeManuallyFormatted).Append('\n');
			stringBuilder.Append("         .plotVisibleOnly          = ").Append(this.IsPlotVisibleOnly).Append('\n');
			stringBuilder.Append("         .doNotSizeWithWindow      = ").Append(this.IsDoNotSizeWithWindow).Append('\n');
			stringBuilder.Append("         .defaultPlotDimensions     = ").Append(this.IsDefaultPlotDimensions).Append('\n');
			stringBuilder.Append("         .autoPlotArea             = ").Append(this.IsAutoPlotArea).Append('\n');
			stringBuilder.Append("    .empty                = ").Append("0x").Append(HexDump.ToHex(this.Empty)).Append(" (").Append(this.Empty).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SHTPROPS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x0006F4B5 File Offset: 0x0006D6B5
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_flags);
			out1.WriteByte((int)this.field_2_empty);
			out1.WriteByte(0);
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x0006F4D6 File Offset: 0x0006D6D6
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x0006F4D9 File Offset: 0x0006D6D9
		public override short Sid
		{
			get
			{
				return SheetPropertiesRecord.sid;
			}
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0006F4E0 File Offset: 0x0006D6E0
		public override object Clone()
		{
			return new SheetPropertiesRecord
			{
				field_1_flags = this.field_1_flags,
				field_2_empty = this.field_2_empty,
				field_3_reserved = this.field_3_reserved
			};
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x0006F518 File Offset: 0x0006D718
		// (set) Token: 0x060024CB RID: 9419 RVA: 0x0006F520 File Offset: 0x0006D720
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

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x0006F529 File Offset: 0x0006D729
		// (set) Token: 0x060024CD RID: 9421 RVA: 0x0006F531 File Offset: 0x0006D731
		public byte Empty
		{
			get
			{
				return this.field_2_empty;
			}
			set
			{
				this.field_2_empty = value;
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x0006F53A File Offset: 0x0006D73A
		// (set) Token: 0x060024CF RID: 9423 RVA: 0x0006F54D File Offset: 0x0006D74D
		public bool IsChartTypeManuallyFormatted
		{
			get
			{
				return this.chartTypeManuallyFormatted.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.chartTypeManuallyFormatted.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x0006F567 File Offset: 0x0006D767
		// (set) Token: 0x060024D1 RID: 9425 RVA: 0x0006F57A File Offset: 0x0006D77A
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

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x0006F594 File Offset: 0x0006D794
		// (set) Token: 0x060024D3 RID: 9427 RVA: 0x0006F5A7 File Offset: 0x0006D7A7
		public bool IsDoNotSizeWithWindow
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

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x0006F5C1 File Offset: 0x0006D7C1
		// (set) Token: 0x060024D5 RID: 9429 RVA: 0x0006F5D4 File Offset: 0x0006D7D4
		public bool IsDefaultPlotDimensions
		{
			get
			{
				return this.defaultPlotDimensions.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.defaultPlotDimensions.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x0006F5EE File Offset: 0x0006D7EE
		// (set) Token: 0x060024D7 RID: 9431 RVA: 0x0006F601 File Offset: 0x0006D801
		public bool IsAutoPlotArea
		{
			get
			{
				return this.autoPlotArea.IsSet((int)this.field_1_flags);
			}
			set
			{
				this.field_1_flags = this.autoPlotArea.SetShortBoolean(this.field_1_flags, value);
			}
		}

		// Token: 0x04001239 RID: 4665
		public static short sid = 4164;

		// Token: 0x0400123A RID: 4666
		private short field_1_flags;

		// Token: 0x0400123B RID: 4667
		private BitField chartTypeManuallyFormatted = BitFieldFactory.GetInstance(1);

		// Token: 0x0400123C RID: 4668
		private BitField plotVisibleOnly = BitFieldFactory.GetInstance(2);

		// Token: 0x0400123D RID: 4669
		private BitField doNotSizeWithWindow = BitFieldFactory.GetInstance(4);

		// Token: 0x0400123E RID: 4670
		private BitField defaultPlotDimensions = BitFieldFactory.GetInstance(8);

		// Token: 0x0400123F RID: 4671
		private BitField autoPlotArea = BitFieldFactory.GetInstance(16);

		// Token: 0x04001240 RID: 4672
		private byte field_2_empty;

		// Token: 0x04001241 RID: 4673
		private byte field_3_reserved;

		// Token: 0x04001242 RID: 4674
		public static byte EMPTY_NOT_PLOTTED = 0;

		// Token: 0x04001243 RID: 4675
		public static byte EMPTY_ZERO = 1;

		// Token: 0x04001244 RID: 4676
		public static byte EMPTY_INTERPOLATED = 2;
	}
}
