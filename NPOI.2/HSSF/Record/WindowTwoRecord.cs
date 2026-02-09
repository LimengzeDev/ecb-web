using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F1 RID: 753
	public class WindowTwoRecord : Record
	{
		// Token: 0x06001B9C RID: 7068 RVA: 0x0004E944 File Offset: 0x0004CB44
		public WindowTwoRecord()
		{
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x0004EA00 File Offset: 0x0004CC00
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

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x0004EB1F File Offset: 0x0004CD1F
		// (set) Token: 0x06001B9F RID: 7071 RVA: 0x0004EB27 File Offset: 0x0004CD27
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

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x0004EB30 File Offset: 0x0004CD30
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x0004EB43 File Offset: 0x0004CD43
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

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x0004EB5D File Offset: 0x0004CD5D
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x0004EB70 File Offset: 0x0004CD70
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

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x0004EB8A File Offset: 0x0004CD8A
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x0004EB9D File Offset: 0x0004CD9D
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

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x0004EBB7 File Offset: 0x0004CDB7
		// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x0004EBCA File Offset: 0x0004CDCA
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

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x0004EBE4 File Offset: 0x0004CDE4
		// (set) Token: 0x06001BA9 RID: 7081 RVA: 0x0004EBF7 File Offset: 0x0004CDF7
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

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06001BAA RID: 7082 RVA: 0x0004EC11 File Offset: 0x0004CE11
		// (set) Token: 0x06001BAB RID: 7083 RVA: 0x0004EC24 File Offset: 0x0004CE24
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

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001BAC RID: 7084 RVA: 0x0004EC3E File Offset: 0x0004CE3E
		// (set) Token: 0x06001BAD RID: 7085 RVA: 0x0004EC51 File Offset: 0x0004CE51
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

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x0004EC6B File Offset: 0x0004CE6B
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x0004EC7E File Offset: 0x0004CE7E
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

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x0004EC98 File Offset: 0x0004CE98
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x0004ECAB File Offset: 0x0004CEAB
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

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x0004ECC5 File Offset: 0x0004CEC5
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x0004ECD8 File Offset: 0x0004CED8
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

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x0004ECF2 File Offset: 0x0004CEF2
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x0004ED05 File Offset: 0x0004CF05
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

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x0004ED1F File Offset: 0x0004CF1F
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x0004ED27 File Offset: 0x0004CF27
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

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x0004ED30 File Offset: 0x0004CF30
		// (set) Token: 0x06001BB9 RID: 7097 RVA: 0x0004ED43 File Offset: 0x0004CF43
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

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x0004ED5D File Offset: 0x0004CF5D
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x0004ED65 File Offset: 0x0004CF65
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

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x0004ED6E File Offset: 0x0004CF6E
		// (set) Token: 0x06001BBD RID: 7101 RVA: 0x0004ED76 File Offset: 0x0004CF76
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

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x0004ED7F File Offset: 0x0004CF7F
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x0004ED87 File Offset: 0x0004CF87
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

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x0004ED90 File Offset: 0x0004CF90
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x0004ED98 File Offset: 0x0004CF98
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

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x0004EDA1 File Offset: 0x0004CFA1
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x0004EDA9 File Offset: 0x0004CFA9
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

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x0004EDB2 File Offset: 0x0004CFB2
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x0004EDBA File Offset: 0x0004CFBA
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

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0004EDC4 File Offset: 0x0004CFC4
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

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0004F08C File Offset: 0x0004D28C
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 574);
			LittleEndian.PutShort(data, 2 + offset, 18);
			LittleEndian.PutShort(data, 4 + offset, this.Options);
			LittleEndian.PutShort(data, 6 + offset, this.TopRow);
			LittleEndian.PutShort(data, 8 + offset, this.LeftCol);
			LittleEndian.PutInt(data, 10 + offset, this.HeaderColor);
			LittleEndian.PutShort(data, 14 + offset, this.PageBreakZoom);
			LittleEndian.PutShort(data, 16 + offset, this.NormalZoom);
			LittleEndian.PutInt(data, 18 + offset, this.Reserved);
			return this.RecordSize;
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001BC8 RID: 7112 RVA: 0x0004F123 File Offset: 0x0004D323
		public override int RecordSize
		{
			get
			{
				return 22;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x0004F127 File Offset: 0x0004D327
		public override short Sid
		{
			get
			{
				return 574;
			}
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0004F130 File Offset: 0x0004D330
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

		// Token: 0x04000D23 RID: 3363
		public const short sid = 574;

		// Token: 0x04000D24 RID: 3364
		private short field_1_options;

		// Token: 0x04000D25 RID: 3365
		private BitField displayFormulas = BitFieldFactory.GetInstance(1);

		// Token: 0x04000D26 RID: 3366
		private BitField displayGridlines = BitFieldFactory.GetInstance(2);

		// Token: 0x04000D27 RID: 3367
		private BitField displayRowColHeadings = BitFieldFactory.GetInstance(4);

		// Token: 0x04000D28 RID: 3368
		private BitField freezePanes = BitFieldFactory.GetInstance(8);

		// Token: 0x04000D29 RID: 3369
		private BitField displayZeros = BitFieldFactory.GetInstance(16);

		// Token: 0x04000D2A RID: 3370
		private BitField defaultHeader = BitFieldFactory.GetInstance(32);

		// Token: 0x04000D2B RID: 3371
		private BitField arabic = BitFieldFactory.GetInstance(64);

		// Token: 0x04000D2C RID: 3372
		private BitField displayGuts = BitFieldFactory.GetInstance(128);

		// Token: 0x04000D2D RID: 3373
		private BitField freezePanesNoSplit = BitFieldFactory.GetInstance(256);

		// Token: 0x04000D2E RID: 3374
		private BitField selected = BitFieldFactory.GetInstance(512);

		// Token: 0x04000D2F RID: 3375
		private BitField active = BitFieldFactory.GetInstance(1024);

		// Token: 0x04000D30 RID: 3376
		private BitField savedInPageBreakPreview = BitFieldFactory.GetInstance(2048);

		// Token: 0x04000D31 RID: 3377
		private short field_2_top_row;

		// Token: 0x04000D32 RID: 3378
		private short field_3_left_col;

		// Token: 0x04000D33 RID: 3379
		private int field_4_header_color;

		// Token: 0x04000D34 RID: 3380
		private short field_5_page_break_zoom;

		// Token: 0x04000D35 RID: 3381
		private short field_6_normal_zoom;

		// Token: 0x04000D36 RID: 3382
		private int field_7_reserved;
	}
}
