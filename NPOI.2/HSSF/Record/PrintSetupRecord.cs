using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024C RID: 588
	public class PrintSetupRecord : StandardRecord
	{
		// Token: 0x060015B0 RID: 5552 RVA: 0x0003AB44 File Offset: 0x00038D44
		public PrintSetupRecord()
		{
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0003ABE0 File Offset: 0x00038DE0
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

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x0003ACFE File Offset: 0x00038EFE
		// (set) Token: 0x060015B3 RID: 5555 RVA: 0x0003AD06 File Offset: 0x00038F06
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

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x0003AD0F File Offset: 0x00038F0F
		// (set) Token: 0x060015B5 RID: 5557 RVA: 0x0003AD17 File Offset: 0x00038F17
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

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0003AD20 File Offset: 0x00038F20
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x0003AD28 File Offset: 0x00038F28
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

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x0003AD31 File Offset: 0x00038F31
		// (set) Token: 0x060015B9 RID: 5561 RVA: 0x0003AD39 File Offset: 0x00038F39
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

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x0003AD42 File Offset: 0x00038F42
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x0003AD4A File Offset: 0x00038F4A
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

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x0003AD53 File Offset: 0x00038F53
		// (set) Token: 0x060015BD RID: 5565 RVA: 0x0003AD5B File Offset: 0x00038F5B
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

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x0003AD64 File Offset: 0x00038F64
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x0003AD77 File Offset: 0x00038F77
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

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x0003AD91 File Offset: 0x00038F91
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x0003ADA4 File Offset: 0x00038FA4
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

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x0003ADBE File Offset: 0x00038FBE
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x0003ADD1 File Offset: 0x00038FD1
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

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x0003ADEB File Offset: 0x00038FEB
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x0003ADFE File Offset: 0x00038FFE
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

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x0003AE18 File Offset: 0x00039018
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x0003AE2B File Offset: 0x0003902B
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

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x0003AE45 File Offset: 0x00039045
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x0003AE58 File Offset: 0x00039058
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

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x0003AE72 File Offset: 0x00039072
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x0003AE85 File Offset: 0x00039085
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

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x0003AE9F File Offset: 0x0003909F
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x0003AEB2 File Offset: 0x000390B2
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

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x0003AECC File Offset: 0x000390CC
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x0003AED4 File Offset: 0x000390D4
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

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x0003AEDD File Offset: 0x000390DD
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x0003AEE5 File Offset: 0x000390E5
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

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x0003AEEE File Offset: 0x000390EE
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x0003AEF6 File Offset: 0x000390F6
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

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x0003AEFF File Offset: 0x000390FF
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x0003AF07 File Offset: 0x00039107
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

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x0003AF10 File Offset: 0x00039110
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x0003AF23 File Offset: 0x00039123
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

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x0003AF3D File Offset: 0x0003913D
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x0003AF50 File Offset: 0x00039150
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

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x0003AF6A File Offset: 0x0003916A
		// (set) Token: 0x060015DB RID: 5595 RVA: 0x0003AF72 File Offset: 0x00039172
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

		// Token: 0x060015DC RID: 5596 RVA: 0x0003AF7C File Offset: 0x0003917C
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

		// Token: 0x060015DD RID: 5597 RVA: 0x0003B220 File Offset: 0x00039420
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x0003B2B1 File Offset: 0x000394B1
		protected override int DataSize
		{
			get
			{
				return 34;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x0003B2B5 File Offset: 0x000394B5
		public override short Sid
		{
			get
			{
				return 161;
			}
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x0003B2BC File Offset: 0x000394BC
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

		// Token: 0x04000992 RID: 2450
		public const short sid = 161;

		// Token: 0x04000993 RID: 2451
		private short field_1_paper_size;

		// Token: 0x04000994 RID: 2452
		private short field_2_scale;

		// Token: 0x04000995 RID: 2453
		private short field_3_page_start;

		// Token: 0x04000996 RID: 2454
		private short field_4_fit_width;

		// Token: 0x04000997 RID: 2455
		private short field_5_fit_height;

		// Token: 0x04000998 RID: 2456
		private short field_6_options;

		// Token: 0x04000999 RID: 2457
		private BitField lefttoright = BitFieldFactory.GetInstance(1);

		// Token: 0x0400099A RID: 2458
		private BitField landscape = BitFieldFactory.GetInstance(2);

		// Token: 0x0400099B RID: 2459
		private BitField validSettings = BitFieldFactory.GetInstance(4);

		// Token: 0x0400099C RID: 2460
		private BitField nocolor = BitFieldFactory.GetInstance(8);

		// Token: 0x0400099D RID: 2461
		private BitField draft = BitFieldFactory.GetInstance(16);

		// Token: 0x0400099E RID: 2462
		private BitField notes = BitFieldFactory.GetInstance(32);

		// Token: 0x0400099F RID: 2463
		private BitField noOrientation = BitFieldFactory.GetInstance(64);

		// Token: 0x040009A0 RID: 2464
		private BitField usepage = BitFieldFactory.GetInstance(128);

		// Token: 0x040009A1 RID: 2465
		private BitField endnote = BitFieldFactory.GetInstance(512);

		// Token: 0x040009A2 RID: 2466
		private BitField ierror = BitFieldFactory.GetInstance(3072);

		// Token: 0x040009A3 RID: 2467
		private short field_7_hresolution;

		// Token: 0x040009A4 RID: 2468
		private short field_8_vresolution;

		// Token: 0x040009A5 RID: 2469
		private double field_9_headermargin;

		// Token: 0x040009A6 RID: 2470
		private double field_10_footermargin;

		// Token: 0x040009A7 RID: 2471
		private short field_11_copies;
	}
}
