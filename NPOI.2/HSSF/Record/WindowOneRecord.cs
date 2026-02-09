using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FB RID: 251
	public class WindowOneRecord : Record
	{
		// Token: 0x060008DE RID: 2270 RVA: 0x00014D61 File Offset: 0x00012F61
		public WindowOneRecord()
		{
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00014D6C File Offset: 0x00012F6C
		public WindowOneRecord(RecordInputStream in1)
		{
			this.field_1_h_hold = in1.ReadShort();
			this.field_2_v_hold = in1.ReadShort();
			this.field_3_width = in1.ReadShort();
			this.field_4_height = in1.ReadShort();
			this.field_5_options = in1.ReadShort();
			this.field_6_active_sheet = (int)in1.ReadShort();
			this.field_7_first_visible_tab = (int)in1.ReadShort();
			this.field_8_num_selected_tabs = in1.ReadShort();
			this.field_9_tab_width_ratio = in1.ReadShort();
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00014DEB File Offset: 0x00012FEB
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x00014DF3 File Offset: 0x00012FF3
		public short HorizontalHold
		{
			get
			{
				return this.field_1_h_hold;
			}
			set
			{
				this.field_1_h_hold = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00014DFC File Offset: 0x00012FFC
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x00014E04 File Offset: 0x00013004
		public short VerticalHold
		{
			get
			{
				return this.field_2_v_hold;
			}
			set
			{
				this.field_2_v_hold = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00014E0D File Offset: 0x0001300D
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x00014E15 File Offset: 0x00013015
		public short Width
		{
			get
			{
				return this.field_3_width;
			}
			set
			{
				this.field_3_width = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00014E1E File Offset: 0x0001301E
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x00014E26 File Offset: 0x00013026
		public short Height
		{
			get
			{
				return this.field_4_height;
			}
			set
			{
				this.field_4_height = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00014E2F File Offset: 0x0001302F
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00014E37 File Offset: 0x00013037
		public short Options
		{
			get
			{
				return this.field_5_options;
			}
			set
			{
				this.field_5_options = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00014E40 File Offset: 0x00013040
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x00014E52 File Offset: 0x00013052
		public bool Hidden
		{
			get
			{
				return WindowOneRecord.hidden.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = WindowOneRecord.hidden.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00014E6B File Offset: 0x0001306B
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x00014E7D File Offset: 0x0001307D
		public bool Iconic
		{
			get
			{
				return WindowOneRecord.iconic.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = WindowOneRecord.iconic.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00014E96 File Offset: 0x00013096
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x00014EA8 File Offset: 0x000130A8
		public bool DisplayHorizontalScrollbar
		{
			get
			{
				return WindowOneRecord.hscroll.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = WindowOneRecord.hscroll.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00014EC1 File Offset: 0x000130C1
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00014ED3 File Offset: 0x000130D3
		public bool DisplayVerticalScrollbar
		{
			get
			{
				return WindowOneRecord.vscroll.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = WindowOneRecord.vscroll.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00014EEC File Offset: 0x000130EC
		// (set) Token: 0x060008F3 RID: 2291 RVA: 0x00014EFE File Offset: 0x000130FE
		public bool DisplayTabs
		{
			get
			{
				return WindowOneRecord.tabs.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = WindowOneRecord.tabs.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00014F17 File Offset: 0x00013117
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x00014F1F File Offset: 0x0001311F
		public int ActiveSheetIndex
		{
			get
			{
				return this.field_6_active_sheet;
			}
			set
			{
				this.field_6_active_sheet = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00014F28 File Offset: 0x00013128
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x00014F31 File Offset: 0x00013131
		public short SelectedTab
		{
			get
			{
				return (short)this.ActiveSheetIndex;
			}
			set
			{
				this.ActiveSheetIndex = (int)value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x00014F3A File Offset: 0x0001313A
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x00014F42 File Offset: 0x00013142
		public int FirstVisibleTab
		{
			get
			{
				return this.field_7_first_visible_tab;
			}
			set
			{
				this.field_7_first_visible_tab = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x00014F4B File Offset: 0x0001314B
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x00014F54 File Offset: 0x00013154
		public short DisplayedTab
		{
			get
			{
				return (short)this.FirstVisibleTab;
			}
			set
			{
				this.FirstVisibleTab = (int)value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00014F5D File Offset: 0x0001315D
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x00014F65 File Offset: 0x00013165
		public short NumSelectedTabs
		{
			get
			{
				return this.field_8_num_selected_tabs;
			}
			set
			{
				this.field_8_num_selected_tabs = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00014F6E File Offset: 0x0001316E
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x00014F76 File Offset: 0x00013176
		public short TabWidthRatio
		{
			get
			{
				return this.field_9_tab_width_ratio;
			}
			set
			{
				this.field_9_tab_width_ratio = value;
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00014F80 File Offset: 0x00013180
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WINDOW1]\n");
			stringBuilder.Append("    .h_hold          = ").Append(StringUtil.ToHexString(this.HorizontalHold)).Append("\n");
			stringBuilder.Append("    .v_hold          = ").Append(StringUtil.ToHexString(this.VerticalHold)).Append("\n");
			stringBuilder.Append("    .width           = ").Append(StringUtil.ToHexString(this.Width)).Append("\n");
			stringBuilder.Append("    .height          = ").Append(StringUtil.ToHexString(this.Height)).Append("\n");
			stringBuilder.Append("    .options         = ").Append(StringUtil.ToHexString(this.Options)).Append("\n");
			stringBuilder.Append("        .hidden      = ").Append(this.Hidden).Append("\n");
			stringBuilder.Append("        .iconic      = ").Append(this.Iconic).Append("\n");
			stringBuilder.Append("        .hscroll     = ").Append(this.DisplayHorizontalScrollbar).Append("\n");
			stringBuilder.Append("        .vscroll     = ").Append(this.DisplayVerticalScrollbar).Append("\n");
			stringBuilder.Append("        .tabs        = ").Append(this.DisplayTabs).Append("\n");
			stringBuilder.Append("    .activeSheet     = ").Append(StringUtil.ToHexString(this.ActiveSheetIndex)).Append("\n");
			stringBuilder.Append("    .firstVisibleTab    = ").Append(StringUtil.ToHexString(this.FirstVisibleTab)).Append("\n");
			stringBuilder.Append("    .numselectedtabs = ").Append(StringUtil.ToHexString(this.NumSelectedTabs)).Append("\n");
			stringBuilder.Append("    .tabwidthratio   = ").Append(StringUtil.ToHexString(this.TabWidthRatio)).Append("\n");
			stringBuilder.Append("[/WINDOW1]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x000151AC File Offset: 0x000133AC
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 61);
			LittleEndian.PutShort(data, 2 + offset, 18);
			LittleEndian.PutShort(data, 4 + offset, this.HorizontalHold);
			LittleEndian.PutShort(data, 6 + offset, this.VerticalHold);
			LittleEndian.PutShort(data, 8 + offset, this.Width);
			LittleEndian.PutShort(data, 10 + offset, this.Height);
			LittleEndian.PutShort(data, 12 + offset, this.Options);
			LittleEndian.PutUShort(data, 14 + offset, this.ActiveSheetIndex);
			LittleEndian.PutUShort(data, 16 + offset, this.FirstVisibleTab);
			LittleEndian.PutShort(data, 18 + offset, this.NumSelectedTabs);
			LittleEndian.PutShort(data, 20 + offset, this.TabWidthRatio);
			return this.RecordSize;
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x00015260 File Offset: 0x00013460
		public override int RecordSize
		{
			get
			{
				return 22;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00015264 File Offset: 0x00013464
		public override short Sid
		{
			get
			{
				return 61;
			}
		}

		// Token: 0x0400039D RID: 925
		public const short sid = 61;

		// Token: 0x0400039E RID: 926
		private short field_1_h_hold;

		// Token: 0x0400039F RID: 927
		private short field_2_v_hold;

		// Token: 0x040003A0 RID: 928
		private short field_3_width;

		// Token: 0x040003A1 RID: 929
		private short field_4_height;

		// Token: 0x040003A2 RID: 930
		private short field_5_options;

		// Token: 0x040003A3 RID: 931
		private static BitField hidden = BitFieldFactory.GetInstance(1);

		// Token: 0x040003A4 RID: 932
		private static BitField iconic = BitFieldFactory.GetInstance(2);

		// Token: 0x040003A5 RID: 933
		private static BitField reserved = BitFieldFactory.GetInstance(4);

		// Token: 0x040003A6 RID: 934
		private static BitField hscroll = BitFieldFactory.GetInstance(8);

		// Token: 0x040003A7 RID: 935
		private static BitField vscroll = BitFieldFactory.GetInstance(16);

		// Token: 0x040003A8 RID: 936
		private static BitField tabs = BitFieldFactory.GetInstance(32);

		// Token: 0x040003A9 RID: 937
		private int field_6_active_sheet;

		// Token: 0x040003AA RID: 938
		private int field_7_first_visible_tab;

		// Token: 0x040003AB RID: 939
		private short field_8_num_selected_tabs;

		// Token: 0x040003AC RID: 940
		private short field_9_tab_width_ratio;
	}
}
