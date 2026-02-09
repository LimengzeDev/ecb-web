using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CE RID: 718
	public class WindowTwoRecord : StandardRecord
	{
		// Token: 0x06001B70 RID: 7024 RVA: 0x00060518 File Offset: 0x0005E718
		public WindowTwoRecord()
		{
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000605D4 File Offset: 0x0005E7D4
		public WindowTwoRecord(RecordInputStream in1)
		{
			int remaining = in1.Remaining;
			this.field_1_options = in1.ReadShort();
			this.field_2_top_row = in1.ReadShort();
			this.field_3_left_col = in1.ReadShort();
			this.field_4_header_color = in1.ReadInt();
			if (remaining > 10)
			{
				this.field_5_page_break_zoom = in1.ReadShort();
				this.field_6_normal_zoom = in1.ReadShort();
			}
			if (remaining > 14)
			{
				this.field_7_reserved = in1.ReadInt();
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x000606F3 File Offset: 0x0005E8F3
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x000606FB File Offset: 0x0005E8FB
		public short Options
		{
			get
			{
				return this.field_1_options;
			}
			set
			{
				this.field_1_options = value;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x00060704 File Offset: 0x0005E904
		// (set) Token: 0x06001B75 RID: 7029 RVA: 0x00060717 File Offset: 0x0005E917
		public bool DisplayFormulas
		{
			get
			{
				return this.displayFormulas.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.displayFormulas.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x00060731 File Offset: 0x0005E931
		// (set) Token: 0x06001B77 RID: 7031 RVA: 0x00060744 File Offset: 0x0005E944
		public bool DisplayGridlines
		{
			get
			{
				return this.displayGridlines.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.displayGridlines.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001B78 RID: 7032 RVA: 0x0006075E File Offset: 0x0005E95E
		// (set) Token: 0x06001B79 RID: 7033 RVA: 0x00060771 File Offset: 0x0005E971
		public bool DisplayRowColHeadings
		{
			get
			{
				return this.displayRowColHeadings.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.displayRowColHeadings.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x0006078B File Offset: 0x0005E98B
		// (set) Token: 0x06001B7B RID: 7035 RVA: 0x0006079E File Offset: 0x0005E99E
		public bool FreezePanes
		{
			get
			{
				return this.freezePanes.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.freezePanes.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x000607B8 File Offset: 0x0005E9B8
		// (set) Token: 0x06001B7D RID: 7037 RVA: 0x000607CB File Offset: 0x0005E9CB
		public bool DisplayZeros
		{
			get
			{
				return this.displayZeros.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.displayZeros.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x000607E5 File Offset: 0x0005E9E5
		// (set) Token: 0x06001B7F RID: 7039 RVA: 0x000607F8 File Offset: 0x0005E9F8
		public bool DefaultHeader
		{
			get
			{
				return this.defaultHeader.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.defaultHeader.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x00060812 File Offset: 0x0005EA12
		// (set) Token: 0x06001B81 RID: 7041 RVA: 0x00060825 File Offset: 0x0005EA25
		public bool Arabic
		{
			get
			{
				return this.arabic.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.arabic.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0006083F File Offset: 0x0005EA3F
		// (set) Token: 0x06001B83 RID: 7043 RVA: 0x00060852 File Offset: 0x0005EA52
		public bool DisplayGuts
		{
			get
			{
				return this.displayGuts.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.displayGuts.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0006086C File Offset: 0x0005EA6C
		// (set) Token: 0x06001B85 RID: 7045 RVA: 0x0006087F File Offset: 0x0005EA7F
		public bool FreezePanesNoSplit
		{
			get
			{
				return this.freezePanesNoSplit.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.freezePanesNoSplit.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001B86 RID: 7046 RVA: 0x00060899 File Offset: 0x0005EA99
		// (set) Token: 0x06001B87 RID: 7047 RVA: 0x000608AC File Offset: 0x0005EAAC
		public bool IsSelected
		{
			get
			{
				return this.selected.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.selected.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001B88 RID: 7048 RVA: 0x000608C6 File Offset: 0x0005EAC6
		// (set) Token: 0x06001B89 RID: 7049 RVA: 0x000608D9 File Offset: 0x0005EAD9
		public bool IsActive
		{
			get
			{
				return this.active.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.active.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x000608F3 File Offset: 0x0005EAF3
		// (set) Token: 0x06001B8B RID: 7051 RVA: 0x000608FB File Offset: 0x0005EAFB
		[Obsolete]
		public bool Paged
		{
			get
			{
				return this.IsActive;
			}
			set
			{
				this.IsActive = value;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x00060904 File Offset: 0x0005EB04
		// (set) Token: 0x06001B8D RID: 7053 RVA: 0x00060917 File Offset: 0x0005EB17
		public bool SavedInPageBreakPreview
		{
			get
			{
				return this.savedInPageBreakPreview.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = this.savedInPageBreakPreview.SetShortBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x00060931 File Offset: 0x0005EB31
		// (set) Token: 0x06001B8F RID: 7055 RVA: 0x00060939 File Offset: 0x0005EB39
		public short TopRow
		{
			get
			{
				return this.field_2_top_row;
			}
			set
			{
				this.field_2_top_row = value;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x00060942 File Offset: 0x0005EB42
		// (set) Token: 0x06001B91 RID: 7057 RVA: 0x0006094A File Offset: 0x0005EB4A
		public short LeftCol
		{
			get
			{
				return this.field_3_left_col;
			}
			set
			{
				this.field_3_left_col = value;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x00060953 File Offset: 0x0005EB53
		// (set) Token: 0x06001B93 RID: 7059 RVA: 0x0006095B File Offset: 0x0005EB5B
		public int HeaderColor
		{
			get
			{
				return this.field_4_header_color;
			}
			set
			{
				this.field_4_header_color = value;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x00060964 File Offset: 0x0005EB64
		// (set) Token: 0x06001B95 RID: 7061 RVA: 0x0006096C File Offset: 0x0005EB6C
		public short PageBreakZoom
		{
			get
			{
				return this.field_5_page_break_zoom;
			}
			set
			{
				this.field_5_page_break_zoom = value;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x00060975 File Offset: 0x0005EB75
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x0006097D File Offset: 0x0005EB7D
		public short NormalZoom
		{
			get
			{
				return this.field_6_normal_zoom;
			}
			set
			{
				this.field_6_normal_zoom = value;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x00060986 File Offset: 0x0005EB86
		// (set) Token: 0x06001B99 RID: 7065 RVA: 0x0006098E File Offset: 0x0005EB8E
		public int Reserved
		{
			get
			{
				return this.field_7_reserved;
			}
			set
			{
				this.field_7_reserved = value;
			}
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00060998 File Offset: 0x0005EB98
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WINDOW2]\n");
			stringBuilder.Append("    .options        = ").Append(StringUtil.ToHexString(this.Options)).Append("\n");
			stringBuilder.Append("       .dispformulas= ").Append(this.DisplayFormulas).Append("\n");
			stringBuilder.Append("       .dispgridlins= ").Append(this.DisplayGridlines).Append("\n");
			stringBuilder.Append("       .disprcheadin= ").Append(this.DisplayRowColHeadings).Append("\n");
			stringBuilder.Append("       .freezepanes = ").Append(this.FreezePanes).Append("\n");
			stringBuilder.Append("       .Displayzeros= ").Append(this.DisplayZeros).Append("\n");
			stringBuilder.Append("       .defaultheadr= ").Append(this.DefaultHeader).Append("\n");
			stringBuilder.Append("       .arabic      = ").Append(this.Arabic).Append("\n");
			stringBuilder.Append("       .Displayguts = ").Append(this.DisplayGuts).Append("\n");
			stringBuilder.Append("       .frzpnsnosplt= ").Append(this.FreezePanesNoSplit).Append("\n");
			stringBuilder.Append("       .selected    = ").Append(this.IsSelected).Append("\n");
			stringBuilder.Append("       .active       = ").Append(this.IsActive).Append("\n");
			stringBuilder.Append("       .svdinpgbrkpv= ").Append(this.SavedInPageBreakPreview).Append("\n");
			stringBuilder.Append("    .toprow         = ").Append(StringUtil.ToHexString(this.TopRow)).Append("\n");
			stringBuilder.Append("    .leftcol        = ").Append(StringUtil.ToHexString(this.LeftCol)).Append("\n");
			stringBuilder.Append("    .headercolor    = ").Append(StringUtil.ToHexString(this.HeaderColor)).Append("\n");
			stringBuilder.Append("    .pagebreakzoom  = ").Append(StringUtil.ToHexString(this.PageBreakZoom)).Append("\n");
			stringBuilder.Append("    .normalzoom     = ").Append(StringUtil.ToHexString(this.NormalZoom)).Append("\n");
			stringBuilder.Append("    .reserved       = ").Append(StringUtil.ToHexString(this.Reserved)).Append("\n");
			stringBuilder.Append("[/WINDOW2]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x00060C60 File Offset: 0x0005EE60
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Options);
			out1.WriteShort((int)this.TopRow);
			out1.WriteShort((int)this.LeftCol);
			out1.WriteInt(this.HeaderColor);
			out1.WriteShort((int)this.PageBreakZoom);
			out1.WriteShort((int)this.NormalZoom);
			out1.WriteInt(this.Reserved);
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x00060CC1 File Offset: 0x0005EEC1
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x00060CC5 File Offset: 0x0005EEC5
		public override short Sid
		{
			get
			{
				return 574;
			}
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x00060CCC File Offset: 0x0005EECC
		public override object Clone()
		{
			return new WindowTwoRecord
			{
				field_1_options = this.field_1_options,
				field_2_top_row = this.field_2_top_row,
				field_3_left_col = this.field_3_left_col,
				field_4_header_color = this.field_4_header_color,
				field_5_page_break_zoom = this.field_5_page_break_zoom,
				field_6_normal_zoom = this.field_6_normal_zoom,
				field_7_reserved = this.field_7_reserved
			};
		}

		// Token: 0x04000FE1 RID: 4065
		public const short sid = 574;

		// Token: 0x04000FE2 RID: 4066
		private BitField displayFormulas = BitFieldFactory.GetInstance(1);

		// Token: 0x04000FE3 RID: 4067
		private BitField displayGridlines = BitFieldFactory.GetInstance(2);

		// Token: 0x04000FE4 RID: 4068
		private BitField displayRowColHeadings = BitFieldFactory.GetInstance(4);

		// Token: 0x04000FE5 RID: 4069
		private BitField freezePanes = BitFieldFactory.GetInstance(8);

		// Token: 0x04000FE6 RID: 4070
		private BitField displayZeros = BitFieldFactory.GetInstance(16);

		// Token: 0x04000FE7 RID: 4071
		private BitField defaultHeader = BitFieldFactory.GetInstance(32);

		// Token: 0x04000FE8 RID: 4072
		private BitField arabic = BitFieldFactory.GetInstance(64);

		// Token: 0x04000FE9 RID: 4073
		private BitField displayGuts = BitFieldFactory.GetInstance(128);

		// Token: 0x04000FEA RID: 4074
		private BitField freezePanesNoSplit = BitFieldFactory.GetInstance(256);

		// Token: 0x04000FEB RID: 4075
		private BitField selected = BitFieldFactory.GetInstance(512);

		// Token: 0x04000FEC RID: 4076
		private BitField active = BitFieldFactory.GetInstance(1024);

		// Token: 0x04000FED RID: 4077
		private BitField savedInPageBreakPreview = BitFieldFactory.GetInstance(2048);

		// Token: 0x04000FEE RID: 4078
		private short field_1_options;

		// Token: 0x04000FEF RID: 4079
		private short field_2_top_row;

		// Token: 0x04000FF0 RID: 4080
		private short field_3_left_col;

		// Token: 0x04000FF1 RID: 4081
		private int field_4_header_color;

		// Token: 0x04000FF2 RID: 4082
		private short field_5_page_break_zoom;

		// Token: 0x04000FF3 RID: 4083
		private short field_6_normal_zoom;

		// Token: 0x04000FF4 RID: 4084
		private int field_7_reserved;
	}
}
