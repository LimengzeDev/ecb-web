using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000298 RID: 664
	public class PrintSetupRecord : StandardRecord
	{
		// Token: 0x060018CC RID: 6348 RVA: 0x00057C18 File Offset: 0x00055E18
		public PrintSetupRecord()
		{
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00057CB4 File Offset: 0x00055EB4
		public PrintSetupRecord(RecordInputStream in1)
		{
			this.field_1_paper_size = in1.ReadShort();
			this.field_2_scale = in1.ReadShort();
			this.field_3_page_start = in1.ReadShort();
			this.field_4_fit_width = in1.ReadShort();
			this.field_5_fit_height = in1.ReadShort();
			this.field_6_options = in1.ReadShort();
			this.field_7_hresolution = in1.ReadShort();
			this.field_8_vresolution = in1.ReadShort();
			this.field_9_headermargin = in1.ReadDouble();
			this.field_10_footermargin = in1.ReadDouble();
			this.field_11_copies = in1.ReadShort();
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x00057DD2 File Offset: 0x00055FD2
		// (set) Token: 0x060018CF RID: 6351 RVA: 0x00057DDA File Offset: 0x00055FDA
		public short PaperSize
		{
			get
			{
				return this.field_1_paper_size;
			}
			set
			{
				this.field_1_paper_size = value;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x00057DE3 File Offset: 0x00055FE3
		// (set) Token: 0x060018D1 RID: 6353 RVA: 0x00057DEB File Offset: 0x00055FEB
		public short Scale
		{
			get
			{
				return this.field_2_scale;
			}
			set
			{
				this.field_2_scale = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x00057DF4 File Offset: 0x00055FF4
		// (set) Token: 0x060018D3 RID: 6355 RVA: 0x00057DFC File Offset: 0x00055FFC
		public short PageStart
		{
			get
			{
				return this.field_3_page_start;
			}
			set
			{
				this.field_3_page_start = value;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x00057E05 File Offset: 0x00056005
		// (set) Token: 0x060018D5 RID: 6357 RVA: 0x00057E0D File Offset: 0x0005600D
		public short FitWidth
		{
			get
			{
				return this.field_4_fit_width;
			}
			set
			{
				this.field_4_fit_width = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x00057E16 File Offset: 0x00056016
		// (set) Token: 0x060018D7 RID: 6359 RVA: 0x00057E1E File Offset: 0x0005601E
		public short FitHeight
		{
			get
			{
				return this.field_5_fit_height;
			}
			set
			{
				this.field_5_fit_height = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x00057E27 File Offset: 0x00056027
		// (set) Token: 0x060018D9 RID: 6361 RVA: 0x00057E2F File Offset: 0x0005602F
		public short Options
		{
			get
			{
				return this.field_6_options;
			}
			set
			{
				this.field_6_options = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x00057E38 File Offset: 0x00056038
		// (set) Token: 0x060018DB RID: 6363 RVA: 0x00057E4B File Offset: 0x0005604B
		public bool LeftToRight
		{
			get
			{
				return this.lefttoright.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.lefttoright.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x00057E65 File Offset: 0x00056065
		// (set) Token: 0x060018DD RID: 6365 RVA: 0x00057E78 File Offset: 0x00056078
		public bool Landscape
		{
			get
			{
				return this.landscape.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.landscape.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x00057E92 File Offset: 0x00056092
		// (set) Token: 0x060018DF RID: 6367 RVA: 0x00057EA5 File Offset: 0x000560A5
		public bool ValidSettings
		{
			get
			{
				return this.validSettings.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.validSettings.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x00057EBF File Offset: 0x000560BF
		// (set) Token: 0x060018E1 RID: 6369 RVA: 0x00057ED2 File Offset: 0x000560D2
		public bool NoColor
		{
			get
			{
				return this.nocolor.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.nocolor.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x00057EEC File Offset: 0x000560EC
		// (set) Token: 0x060018E3 RID: 6371 RVA: 0x00057EFF File Offset: 0x000560FF
		public bool Draft
		{
			get
			{
				return this.draft.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.draft.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x00057F19 File Offset: 0x00056119
		// (set) Token: 0x060018E5 RID: 6373 RVA: 0x00057F2C File Offset: 0x0005612C
		public bool Notes
		{
			get
			{
				return this.notes.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.notes.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x00057F46 File Offset: 0x00056146
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x00057F59 File Offset: 0x00056159
		public bool NoOrientation
		{
			get
			{
				return this.noOrientation.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.noOrientation.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x00057F73 File Offset: 0x00056173
		// (set) Token: 0x060018E9 RID: 6377 RVA: 0x00057F86 File Offset: 0x00056186
		public bool UsePage
		{
			get
			{
				return this.usepage.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.usepage.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x00057FA0 File Offset: 0x000561A0
		// (set) Token: 0x060018EB RID: 6379 RVA: 0x00057FA8 File Offset: 0x000561A8
		public short HResolution
		{
			get
			{
				return this.field_7_hresolution;
			}
			set
			{
				this.field_7_hresolution = value;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x00057FB1 File Offset: 0x000561B1
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x00057FB9 File Offset: 0x000561B9
		public short VResolution
		{
			get
			{
				return this.field_8_vresolution;
			}
			set
			{
				this.field_8_vresolution = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x00057FC2 File Offset: 0x000561C2
		// (set) Token: 0x060018EF RID: 6383 RVA: 0x00057FCA File Offset: 0x000561CA
		public double HeaderMargin
		{
			get
			{
				return this.field_9_headermargin;
			}
			set
			{
				this.field_9_headermargin = value;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x00057FD3 File Offset: 0x000561D3
		// (set) Token: 0x060018F1 RID: 6385 RVA: 0x00057FDB File Offset: 0x000561DB
		public double FooterMargin
		{
			get
			{
				return this.field_10_footermargin;
			}
			set
			{
				this.field_10_footermargin = value;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x00057FE4 File Offset: 0x000561E4
		// (set) Token: 0x060018F3 RID: 6387 RVA: 0x00057FF7 File Offset: 0x000561F7
		public bool EndNote
		{
			get
			{
				return this.endnote.IsSet((int)this.field_6_options);
			}
			set
			{
				this.field_6_options = this.endnote.SetShortBoolean(this.field_6_options, value);
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x00058011 File Offset: 0x00056211
		// (set) Token: 0x060018F5 RID: 6389 RVA: 0x00058024 File Offset: 0x00056224
		public short CellError
		{
			get
			{
				return this.ierror.GetShortValue(this.field_6_options);
			}
			set
			{
				this.field_6_options = this.ierror.SetShortValue(this.field_6_options, value);
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x0005803E File Offset: 0x0005623E
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x00058046 File Offset: 0x00056246
		public short Copies
		{
			get
			{
				return this.field_11_copies;
			}
			set
			{
				this.field_11_copies = value;
			}
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x00058050 File Offset: 0x00056250
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRINTSetUP]\n");
			stringBuilder.Append("    .papersize      = ").Append(this.PaperSize).Append("\n");
			stringBuilder.Append("    .scale          = ").Append(this.Scale).Append("\n");
			stringBuilder.Append("    .pagestart      = ").Append(this.PageStart).Append("\n");
			stringBuilder.Append("    .fitwidth       = ").Append(this.FitWidth).Append("\n");
			stringBuilder.Append("    .fitheight      = ").Append(this.FitHeight).Append("\n");
			stringBuilder.Append("    .options        = ").Append(this.Options).Append("\n");
			stringBuilder.Append("        .ltor       = ").Append(this.LeftToRight).Append("\n");
			stringBuilder.Append("        .landscape  = ").Append(this.Landscape).Append("\n");
			stringBuilder.Append("        .valid      = ").Append(this.ValidSettings).Append("\n");
			stringBuilder.Append("        .mono       = ").Append(this.NoColor).Append("\n");
			stringBuilder.Append("        .draft      = ").Append(this.Draft).Append("\n");
			stringBuilder.Append("        .notes      = ").Append(this.Notes).Append("\n");
			stringBuilder.Append("        .noOrientat = ").Append(this.NoOrientation).Append("\n");
			stringBuilder.Append("        .usepage    = ").Append(this.UsePage).Append("\n");
			stringBuilder.Append("    .hresolution    = ").Append(this.HResolution).Append("\n");
			stringBuilder.Append("    .vresolution    = ").Append(this.VResolution).Append("\n");
			stringBuilder.Append("    .headermargin   = ").Append(this.HeaderMargin).Append("\n");
			stringBuilder.Append("    .footermargin   = ").Append(this.FooterMargin).Append("\n");
			stringBuilder.Append("    .copies         = ").Append(this.Copies).Append("\n");
			stringBuilder.Append("[/PRINTSetUP]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000582F4 File Offset: 0x000564F4
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.PaperSize);
			out1.WriteShort((int)this.Scale);
			out1.WriteShort((int)this.PageStart);
			out1.WriteShort((int)this.FitWidth);
			out1.WriteShort((int)this.FitHeight);
			out1.WriteShort((int)this.Options);
			out1.WriteShort((int)this.HResolution);
			out1.WriteShort((int)this.VResolution);
			out1.WriteDouble(this.HeaderMargin);
			out1.WriteDouble(this.FooterMargin);
			out1.WriteShort((int)this.Copies);
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00058385 File Offset: 0x00056585
		protected override int DataSize
		{
			get
			{
				return 34;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x00058389 File Offset: 0x00056589
		public override short Sid
		{
			get
			{
				return 161;
			}
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x00058390 File Offset: 0x00056590
		public override object Clone()
		{
			return new PrintSetupRecord
			{
				field_1_paper_size = this.field_1_paper_size,
				field_2_scale = this.field_2_scale,
				field_3_page_start = this.field_3_page_start,
				field_4_fit_width = this.field_4_fit_width,
				field_5_fit_height = this.field_5_fit_height,
				field_6_options = this.field_6_options,
				field_7_hresolution = this.field_7_hresolution,
				field_8_vresolution = this.field_8_vresolution,
				field_9_headermargin = this.field_9_headermargin,
				field_10_footermargin = this.field_10_footermargin,
				field_11_copies = this.field_11_copies
			};
		}

		// Token: 0x04000E89 RID: 3721
		public const short sid = 161;

		// Token: 0x04000E8A RID: 3722
		private short field_1_paper_size;

		// Token: 0x04000E8B RID: 3723
		private short field_2_scale;

		// Token: 0x04000E8C RID: 3724
		private short field_3_page_start;

		// Token: 0x04000E8D RID: 3725
		private short field_4_fit_width;

		// Token: 0x04000E8E RID: 3726
		private short field_5_fit_height;

		// Token: 0x04000E8F RID: 3727
		private short field_6_options;

		// Token: 0x04000E90 RID: 3728
		private BitField lefttoright = BitFieldFactory.GetInstance(1);

		// Token: 0x04000E91 RID: 3729
		private BitField landscape = BitFieldFactory.GetInstance(2);

		// Token: 0x04000E92 RID: 3730
		private BitField validSettings = BitFieldFactory.GetInstance(4);

		// Token: 0x04000E93 RID: 3731
		private BitField nocolor = BitFieldFactory.GetInstance(8);

		// Token: 0x04000E94 RID: 3732
		private BitField draft = BitFieldFactory.GetInstance(16);

		// Token: 0x04000E95 RID: 3733
		private BitField notes = BitFieldFactory.GetInstance(32);

		// Token: 0x04000E96 RID: 3734
		private BitField noOrientation = BitFieldFactory.GetInstance(64);

		// Token: 0x04000E97 RID: 3735
		private BitField usepage = BitFieldFactory.GetInstance(128);

		// Token: 0x04000E98 RID: 3736
		private BitField endnote = BitFieldFactory.GetInstance(512);

		// Token: 0x04000E99 RID: 3737
		private BitField ierror = BitFieldFactory.GetInstance(3072);

		// Token: 0x04000E9A RID: 3738
		private short field_7_hresolution;

		// Token: 0x04000E9B RID: 3739
		private short field_8_vresolution;

		// Token: 0x04000E9C RID: 3740
		private double field_9_headermargin;

		// Token: 0x04000E9D RID: 3741
		private double field_10_footermargin;

		// Token: 0x04000E9E RID: 3742
		private short field_11_copies;
	}
}
