using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CC RID: 716
	public class WindowOneRecord : StandardRecord
	{
		// Token: 0x06001B3F RID: 6975 RVA: 0x0005FF2C File Offset: 0x0005E12C
		public WindowOneRecord()
		{
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x0005FF34 File Offset: 0x0005E134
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

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x0005FFB3 File Offset: 0x0005E1B3
		// (set) Token: 0x06001B42 RID: 6978 RVA: 0x0005FFBB File Offset: 0x0005E1BB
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

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001B43 RID: 6979 RVA: 0x0005FFC4 File Offset: 0x0005E1C4
		// (set) Token: 0x06001B44 RID: 6980 RVA: 0x0005FFCC File Offset: 0x0005E1CC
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

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001B45 RID: 6981 RVA: 0x0005FFD5 File Offset: 0x0005E1D5
		// (set) Token: 0x06001B46 RID: 6982 RVA: 0x0005FFDD File Offset: 0x0005E1DD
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

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x0005FFE6 File Offset: 0x0005E1E6
		// (set) Token: 0x06001B48 RID: 6984 RVA: 0x0005FFEE File Offset: 0x0005E1EE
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

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0005FFF7 File Offset: 0x0005E1F7
		// (set) Token: 0x06001B4A RID: 6986 RVA: 0x0005FFFF File Offset: 0x0005E1FF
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

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x00060008 File Offset: 0x0005E208
		// (set) Token: 0x06001B4C RID: 6988 RVA: 0x0006001A File Offset: 0x0005E21A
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

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x00060033 File Offset: 0x0005E233
		// (set) Token: 0x06001B4E RID: 6990 RVA: 0x00060045 File Offset: 0x0005E245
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

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001B4F RID: 6991 RVA: 0x0006005E File Offset: 0x0005E25E
		// (set) Token: 0x06001B50 RID: 6992 RVA: 0x00060070 File Offset: 0x0005E270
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

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001B51 RID: 6993 RVA: 0x00060089 File Offset: 0x0005E289
		// (set) Token: 0x06001B52 RID: 6994 RVA: 0x0006009B File Offset: 0x0005E29B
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

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001B53 RID: 6995 RVA: 0x000600B4 File Offset: 0x0005E2B4
		// (set) Token: 0x06001B54 RID: 6996 RVA: 0x000600C6 File Offset: 0x0005E2C6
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

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x000600DF File Offset: 0x0005E2DF
		// (set) Token: 0x06001B56 RID: 6998 RVA: 0x000600E7 File Offset: 0x0005E2E7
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

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001B57 RID: 6999 RVA: 0x000600F0 File Offset: 0x0005E2F0
		// (set) Token: 0x06001B58 RID: 7000 RVA: 0x000600F9 File Offset: 0x0005E2F9
		[Obsolete]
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

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001B59 RID: 7001 RVA: 0x00060102 File Offset: 0x0005E302
		// (set) Token: 0x06001B5A RID: 7002 RVA: 0x0006010A File Offset: 0x0005E30A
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

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x00060113 File Offset: 0x0005E313
		// (set) Token: 0x06001B5C RID: 7004 RVA: 0x0006011C File Offset: 0x0005E31C
		[Obsolete]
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

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001B5D RID: 7005 RVA: 0x00060125 File Offset: 0x0005E325
		// (set) Token: 0x06001B5E RID: 7006 RVA: 0x0006012D File Offset: 0x0005E32D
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

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x00060136 File Offset: 0x0005E336
		// (set) Token: 0x06001B60 RID: 7008 RVA: 0x0006013E File Offset: 0x0005E33E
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

		// Token: 0x06001B61 RID: 7009 RVA: 0x00060148 File Offset: 0x0005E348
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

		// Token: 0x06001B62 RID: 7010 RVA: 0x00060374 File Offset: 0x0005E574
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.HorizontalHold);
			out1.WriteShort((int)this.VerticalHold);
			out1.WriteShort((int)this.Width);
			out1.WriteShort((int)this.Height);
			out1.WriteShort((int)this.Options);
			out1.WriteShort(this.ActiveSheetIndex);
			out1.WriteShort(this.FirstVisibleTab);
			out1.WriteShort((int)this.NumSelectedTabs);
			out1.WriteShort((int)this.TabWidthRatio);
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x000603ED File Offset: 0x0005E5ED
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x000603F1 File Offset: 0x0005E5F1
		public override short Sid
		{
			get
			{
				return 61;
			}
		}

		// Token: 0x04000FCE RID: 4046
		public const short sid = 61;

		// Token: 0x04000FCF RID: 4047
		private short field_1_h_hold;

		// Token: 0x04000FD0 RID: 4048
		private short field_2_v_hold;

		// Token: 0x04000FD1 RID: 4049
		private short field_3_width;

		// Token: 0x04000FD2 RID: 4050
		private short field_4_height;

		// Token: 0x04000FD3 RID: 4051
		private short field_5_options;

		// Token: 0x04000FD4 RID: 4052
		private static BitField hidden = BitFieldFactory.GetInstance(1);

		// Token: 0x04000FD5 RID: 4053
		private static BitField iconic = BitFieldFactory.GetInstance(2);

		// Token: 0x04000FD6 RID: 4054
		private static BitField reserved = BitFieldFactory.GetInstance(4);

		// Token: 0x04000FD7 RID: 4055
		private static BitField hscroll = BitFieldFactory.GetInstance(8);

		// Token: 0x04000FD8 RID: 4056
		private static BitField vscroll = BitFieldFactory.GetInstance(16);

		// Token: 0x04000FD9 RID: 4057
		private static BitField tabs = BitFieldFactory.GetInstance(32);

		// Token: 0x04000FDA RID: 4058
		private int field_6_active_sheet;

		// Token: 0x04000FDB RID: 4059
		private int field_7_first_visible_tab;

		// Token: 0x04000FDC RID: 4060
		private short field_8_num_selected_tabs;

		// Token: 0x04000FDD RID: 4061
		private short field_9_tab_width_ratio;
	}
}
