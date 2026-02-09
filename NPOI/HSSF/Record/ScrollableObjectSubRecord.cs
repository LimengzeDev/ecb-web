using System;
using System.Globalization;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BD RID: 701
	public class ScrollableObjectSubRecord : SubRecord
	{
		// Token: 0x06001A89 RID: 6793 RVA: 0x0005DA12 File Offset: 0x0005BC12
		public ScrollableObjectSubRecord()
		{
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x0005DA4C File Offset: 0x0005BC4C
		public ScrollableObjectSubRecord(ILittleEndianInput in1, int size)
		{
			if (size != this.DataSize)
			{
				throw new RecordFormatException(string.Format(CultureInfo.CurrentCulture, "Expected size {0} but got ({1})", new object[]
				{
					this.DataSize,
					size
				}));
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

		// Token: 0x06001A8B RID: 6795 RVA: 0x0005DB34 File Offset: 0x0005BD34
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x0005DBBC File Offset: 0x0005BDBC
		public override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x0005DBC0 File Offset: 0x0005BDC0
		public override short Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x0005DBC4 File Offset: 0x0005BDC4
		// (set) Token: 0x06001A8F RID: 6799 RVA: 0x0005DBCC File Offset: 0x0005BDCC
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

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x0005DBFC File Offset: 0x0005BDFC
		// (set) Token: 0x06001A91 RID: 6801 RVA: 0x0005DC04 File Offset: 0x0005BE04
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

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x0005DC0D File Offset: 0x0005BE0D
		// (set) Token: 0x06001A93 RID: 6803 RVA: 0x0005DC15 File Offset: 0x0005BE15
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

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x0005DC1E File Offset: 0x0005BE1E
		// (set) Token: 0x06001A95 RID: 6805 RVA: 0x0005DC26 File Offset: 0x0005BE26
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

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x0005DC2F File Offset: 0x0005BE2F
		// (set) Token: 0x06001A97 RID: 6807 RVA: 0x0005DC37 File Offset: 0x0005BE37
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

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x0005DC40 File Offset: 0x0005BE40
		// (set) Token: 0x06001A99 RID: 6809 RVA: 0x0005DC4B File Offset: 0x0005BE4B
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

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x0005DC5A File Offset: 0x0005BE5A
		// (set) Token: 0x06001A9B RID: 6811 RVA: 0x0005DC62 File Offset: 0x0005BE62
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

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x0005DC6B File Offset: 0x0005BE6B
		// (set) Token: 0x06001A9D RID: 6813 RVA: 0x0005DC7E File Offset: 0x0005BE7E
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

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x0005DC98 File Offset: 0x0005BE98
		// (set) Token: 0x06001A9F RID: 6815 RVA: 0x0005DCAB File Offset: 0x0005BEAB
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

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x0005DCC5 File Offset: 0x0005BEC5
		// (set) Token: 0x06001AA1 RID: 6817 RVA: 0x0005DCD8 File Offset: 0x0005BED8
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

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x0005DCF2 File Offset: 0x0005BEF2
		// (set) Token: 0x06001AA3 RID: 6819 RVA: 0x0005DD05 File Offset: 0x0005BF05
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

		// Token: 0x06001AA4 RID: 6820 RVA: 0x0005DD20 File Offset: 0x0005BF20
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

		// Token: 0x04000F6B RID: 3947
		public const short sid = 12;

		// Token: 0x04000F6C RID: 3948
		private short field_1_iVal;

		// Token: 0x04000F6D RID: 3949
		private short field_2_iMin;

		// Token: 0x04000F6E RID: 3950
		private short field_3_iMax;

		// Token: 0x04000F6F RID: 3951
		private short field_4_dInc;

		// Token: 0x04000F70 RID: 3952
		private short field_5_dPage;

		// Token: 0x04000F71 RID: 3953
		private short field_6_fHoriz;

		// Token: 0x04000F72 RID: 3954
		private short field_7_dxScroll;

		// Token: 0x04000F73 RID: 3955
		private short field_8_options;

		// Token: 0x04000F74 RID: 3956
		private BitField fDrawFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000F75 RID: 3957
		private BitField fDrawSliderOnly = BitFieldFactory.GetInstance(2);

		// Token: 0x04000F76 RID: 3958
		private BitField fTrackElevator = BitFieldFactory.GetInstance(4);

		// Token: 0x04000F77 RID: 3959
		private BitField fNo3d = BitFieldFactory.GetInstance(8);
	}
}
