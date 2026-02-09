using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F4 RID: 756
	public class ScrollableObjectSubRecord : SubRecord
	{
		// Token: 0x06001BEF RID: 7151 RVA: 0x0004FC73 File Offset: 0x0004DE73
		public ScrollableObjectSubRecord()
		{
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x0004FCAC File Offset: 0x0004DEAC
		public ScrollableObjectSubRecord(LittleEndianInput in1, int size)
		{
			if (size != this.DataSize)
			{
				throw new RecordFormatException(string.Format("Expected size {0} but got ({1})", this.DataSize, size));
			}
			in1.ReadInt();
			this.field_1_iVal = in1.ReadShort();
			this.field_2_iMin = in1.ReadShort();
			this.field_3_iMax = in1.ReadShort();
			this.field_4_dInc = in1.ReadShort();
			this.field_5_dPage = in1.ReadShort();
			this.field_6_fHoriz = in1.ReadShort();
			this.field_7_dxScroll = in1.ReadShort();
			this.field_8_options = in1.ReadShort();
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0004FD80 File Offset: 0x0004DF80
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(12);
			out1.WriteShort(this.DataSize);
			out1.WriteInt(0);
			out1.WriteShort((int)this.field_1_iVal);
			out1.WriteShort((int)this.field_2_iMin);
			out1.WriteShort((int)this.field_3_iMax);
			out1.WriteShort((int)this.field_4_dInc);
			out1.WriteShort((int)this.field_5_dPage);
			out1.WriteShort((int)this.field_6_fHoriz);
			out1.WriteShort((int)this.field_7_dxScroll);
			out1.WriteShort((int)this.field_8_options);
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x0004FE08 File Offset: 0x0004E008
		public override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x0004FE0C File Offset: 0x0004E00C
		public override short Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0004FE10 File Offset: 0x0004E010
		// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x0004FE18 File Offset: 0x0004E018
		public short CurrentValue
		{
			get
			{
				return this.field_1_iVal;
			}
			set
			{
				if (this.field_1_iVal < this.field_2_iMin || this.field_1_iVal > this.field_3_iMax)
				{
					throw new ArgumentOutOfRangeException("invalid value");
				}
				this.field_1_iVal = value;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x0004FE48 File Offset: 0x0004E048
		// (set) Token: 0x06001BF7 RID: 7159 RVA: 0x0004FE50 File Offset: 0x0004E050
		public short MaxValue
		{
			get
			{
				return this.field_2_iMin;
			}
			set
			{
				this.field_2_iMin = value;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x0004FE59 File Offset: 0x0004E059
		// (set) Token: 0x06001BF9 RID: 7161 RVA: 0x0004FE61 File Offset: 0x0004E061
		public short MinValue
		{
			get
			{
				return this.field_3_iMax;
			}
			set
			{
				this.field_3_iMax = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001BFA RID: 7162 RVA: 0x0004FE6A File Offset: 0x0004E06A
		// (set) Token: 0x06001BFB RID: 7163 RVA: 0x0004FE72 File Offset: 0x0004E072
		public short IncreaseAmountChanged
		{
			get
			{
				return this.field_4_dInc;
			}
			set
			{
				this.field_4_dInc = value;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001BFC RID: 7164 RVA: 0x0004FE7B File Offset: 0x0004E07B
		// (set) Token: 0x06001BFD RID: 7165 RVA: 0x0004FE83 File Offset: 0x0004E083
		public short PageAmountChanged
		{
			get
			{
				return this.field_5_dPage;
			}
			set
			{
				this.field_5_dPage = value;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001BFE RID: 7166 RVA: 0x0004FE8C File Offset: 0x0004E08C
		// (set) Token: 0x06001BFF RID: 7167 RVA: 0x0004FE97 File Offset: 0x0004E097
		public bool IsHorizontal
		{
			get
			{
				return this.field_6_fHoriz == 1;
			}
			set
			{
				this.field_6_fHoriz = (value ? 1 : 0);
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001C00 RID: 7168 RVA: 0x0004FEA6 File Offset: 0x0004E0A6
		// (set) Token: 0x06001C01 RID: 7169 RVA: 0x0004FEAE File Offset: 0x0004E0AE
		public short ScrollbarWidthInPixel
		{
			get
			{
				return this.field_7_dxScroll;
			}
			set
			{
				this.field_7_dxScroll = value;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001C02 RID: 7170 RVA: 0x0004FEB7 File Offset: 0x0004E0B7
		// (set) Token: 0x06001C03 RID: 7171 RVA: 0x0004FECA File Offset: 0x0004E0CA
		public bool IsVisible
		{
			get
			{
				return this.fDrawFlag.IsSet((int)this.field_8_options);
			}
			set
			{
				this.field_8_options = this.fDrawFlag.SetShortBoolean(this.field_8_options, value);
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001C04 RID: 7172 RVA: 0x0004FEE4 File Offset: 0x0004E0E4
		// (set) Token: 0x06001C05 RID: 7173 RVA: 0x0004FEF7 File Offset: 0x0004E0F7
		public bool IsOnlySilderPortionVisible
		{
			get
			{
				return this.fDrawSliderOnly.IsSet((int)this.field_8_options);
			}
			set
			{
				this.field_8_options = this.fDrawSliderOnly.SetShortBoolean(this.field_8_options, value);
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001C06 RID: 7174 RVA: 0x0004FF11 File Offset: 0x0004E111
		// (set) Token: 0x06001C07 RID: 7175 RVA: 0x0004FF24 File Offset: 0x0004E124
		public bool IsTrackElevator
		{
			get
			{
				return this.fTrackElevator.IsSet((int)this.field_8_options);
			}
			set
			{
				this.field_8_options = this.fTrackElevator.SetShortBoolean(this.field_8_options, value);
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0004FF3E File Offset: 0x0004E13E
		// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0004FF51 File Offset: 0x0004E151
		public bool IsNo3D
		{
			get
			{
				return this.fNo3d.IsSet((int)this.field_8_options);
			}
			set
			{
				this.field_8_options = this.fNo3d.SetShortBoolean(this.field_8_options, value);
			}
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x0004FF6C File Offset: 0x0004E16C
		public override object Clone()
		{
			return new ScrollableObjectSubRecord
			{
				field_1_iVal = this.field_1_iVal,
				field_2_iMin = this.field_2_iMin,
				field_3_iMax = this.field_3_iMax,
				field_4_dInc = this.field_4_dInc,
				field_5_dPage = this.field_5_dPage,
				field_6_fHoriz = this.field_6_fHoriz,
				field_7_dxScroll = this.field_7_dxScroll,
				field_8_options = this.field_8_options
			};
		}

		// Token: 0x04000D41 RID: 3393
		public const short sid = 12;

		// Token: 0x04000D42 RID: 3394
		private short field_1_iVal;

		// Token: 0x04000D43 RID: 3395
		private short field_2_iMin;

		// Token: 0x04000D44 RID: 3396
		private short field_3_iMax;

		// Token: 0x04000D45 RID: 3397
		private short field_4_dInc;

		// Token: 0x04000D46 RID: 3398
		private short field_5_dPage;

		// Token: 0x04000D47 RID: 3399
		private short field_6_fHoriz;

		// Token: 0x04000D48 RID: 3400
		private short field_7_dxScroll;

		// Token: 0x04000D49 RID: 3401
		private short field_8_options;

		// Token: 0x04000D4A RID: 3402
		private BitField fDrawFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000D4B RID: 3403
		private BitField fDrawSliderOnly = BitFieldFactory.GetInstance(2);

		// Token: 0x04000D4C RID: 3404
		private BitField fTrackElevator = BitFieldFactory.GetInstance(4);

		// Token: 0x04000D4D RID: 3405
		private BitField fNo3d = BitFieldFactory.GetInstance(8);
	}
}
