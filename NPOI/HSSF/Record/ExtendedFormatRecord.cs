using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000259 RID: 601
	public class ExtendedFormatRecord : StandardRecord
	{
		// Token: 0x060015BB RID: 5563 RVA: 0x0004EADD File Offset: 0x0004CCDD
		public ExtendedFormatRecord()
		{
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x0004EAE8 File Offset: 0x0004CCE8
		public ExtendedFormatRecord(RecordInputStream in1)
		{
			this.field_1_font_index = in1.ReadShort();
			this.field_2_format_index = in1.ReadShort();
			this.field_3_cell_options = in1.ReadShort();
			this.field_4_alignment_options = in1.ReadShort();
			this.field_5_indention_options = in1.ReadShort();
			this.field_6_border_options = in1.ReadShort();
			this.field_7_palette_options = in1.ReadShort();
			this.field_8_adtl_palette_options = in1.ReadInt();
			this.field_9_fill_palette_options = in1.ReadShort();
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x0004EB68 File Offset: 0x0004CD68
		public void CloneStyleFrom(ExtendedFormatRecord source)
		{
			this.field_1_font_index = source.field_1_font_index;
			this.field_2_format_index = source.field_2_format_index;
			this.field_3_cell_options = source.field_3_cell_options;
			this.field_4_alignment_options = source.field_4_alignment_options;
			this.field_5_indention_options = source.field_5_indention_options;
			this.field_6_border_options = source.field_6_border_options;
			this.field_7_palette_options = source.field_7_palette_options;
			this.field_8_adtl_palette_options = source.field_8_adtl_palette_options;
			this.field_9_fill_palette_options = source.field_9_fill_palette_options;
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x0004EBE1 File Offset: 0x0004CDE1
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x0004EBE9 File Offset: 0x0004CDE9
		public short FontIndex
		{
			get
			{
				return this.field_1_font_index;
			}
			set
			{
				this.field_1_font_index = value;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x0004EBF2 File Offset: 0x0004CDF2
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x0004EBFA File Offset: 0x0004CDFA
		public short FormatIndex
		{
			get
			{
				return this.field_2_format_index;
			}
			set
			{
				this.field_2_format_index = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x0004EC03 File Offset: 0x0004CE03
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x0004EC0B File Offset: 0x0004CE0B
		public short CellOptions
		{
			get
			{
				return this.field_3_cell_options;
			}
			set
			{
				this.field_3_cell_options = value;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x0004EC14 File Offset: 0x0004CE14
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x0004EC26 File Offset: 0x0004CE26
		public bool IsLocked
		{
			get
			{
				return ExtendedFormatRecord._locked.IsSet((int)this.field_3_cell_options);
			}
			set
			{
				this.field_3_cell_options = ExtendedFormatRecord._locked.SetShortBoolean(this.field_3_cell_options, value);
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x0004EC3F File Offset: 0x0004CE3F
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x0004EC51 File Offset: 0x0004CE51
		public bool IsHidden
		{
			get
			{
				return ExtendedFormatRecord._hidden.IsSet((int)this.field_3_cell_options);
			}
			set
			{
				this.field_3_cell_options = ExtendedFormatRecord._hidden.SetShortBoolean(this.field_3_cell_options, value);
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x0004EC6A File Offset: 0x0004CE6A
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x0004EC7C File Offset: 0x0004CE7C
		public short XFType
		{
			get
			{
				return ExtendedFormatRecord._xf_type.GetShortValue(this.field_3_cell_options);
			}
			set
			{
				this.field_3_cell_options = ExtendedFormatRecord._xf_type.SetShortValue(this.field_3_cell_options, value);
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x0004EC95 File Offset: 0x0004CE95
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x0004ECA7 File Offset: 0x0004CEA7
		public bool _123Prefix
		{
			get
			{
				return ExtendedFormatRecord._123_prefix.IsSet((int)this.field_3_cell_options);
			}
			set
			{
				this.field_3_cell_options = ExtendedFormatRecord._123_prefix.SetShortBoolean(this.field_3_cell_options, value);
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x0004ECC0 File Offset: 0x0004CEC0
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x0004ECD2 File Offset: 0x0004CED2
		public short ParentIndex
		{
			get
			{
				return ExtendedFormatRecord._parent_index.GetShortValue(this.field_3_cell_options);
			}
			set
			{
				this.field_3_cell_options = ExtendedFormatRecord._parent_index.SetShortValue(this.field_3_cell_options, value);
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x0004ECEB File Offset: 0x0004CEEB
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x0004ECF3 File Offset: 0x0004CEF3
		public short AlignmentOptions
		{
			get
			{
				return this.field_4_alignment_options;
			}
			set
			{
				this.field_4_alignment_options = value;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x0004ECFC File Offset: 0x0004CEFC
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x0004ED0E File Offset: 0x0004CF0E
		public short Alignment
		{
			get
			{
				return ExtendedFormatRecord._alignment.GetShortValue(this.field_4_alignment_options);
			}
			set
			{
				this.field_4_alignment_options = ExtendedFormatRecord._alignment.SetShortValue(this.field_4_alignment_options, value);
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x0004ED27 File Offset: 0x0004CF27
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x0004ED39 File Offset: 0x0004CF39
		public bool WrapText
		{
			get
			{
				return ExtendedFormatRecord._wrap_text.IsSet((int)this.field_4_alignment_options);
			}
			set
			{
				this.field_4_alignment_options = ExtendedFormatRecord._wrap_text.SetShortBoolean(this.field_4_alignment_options, value);
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x0004ED52 File Offset: 0x0004CF52
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x0004ED64 File Offset: 0x0004CF64
		public short VerticalAlignment
		{
			get
			{
				return ExtendedFormatRecord._vertical_alignment.GetShortValue(this.field_4_alignment_options);
			}
			set
			{
				this.field_4_alignment_options = ExtendedFormatRecord._vertical_alignment.SetShortValue(this.field_4_alignment_options, value);
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x0004ED7D File Offset: 0x0004CF7D
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x0004ED8F File Offset: 0x0004CF8F
		public short JustifyLast
		{
			get
			{
				return ExtendedFormatRecord._justify_last.GetShortValue(this.field_4_alignment_options);
			}
			set
			{
				this.field_4_alignment_options = ExtendedFormatRecord._justify_last.SetShortValue(this.field_4_alignment_options, value);
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x0004EDA8 File Offset: 0x0004CFA8
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x0004EDBA File Offset: 0x0004CFBA
		public short Rotation
		{
			get
			{
				return ExtendedFormatRecord._rotation.GetShortValue(this.field_4_alignment_options);
			}
			set
			{
				this.field_4_alignment_options = ExtendedFormatRecord._rotation.SetShortValue(this.field_4_alignment_options, value);
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x0004EDD3 File Offset: 0x0004CFD3
		// (set) Token: 0x060015DB RID: 5595 RVA: 0x0004EDDB File Offset: 0x0004CFDB
		public short IndentionOptions
		{
			get
			{
				return this.field_5_indention_options;
			}
			set
			{
				this.field_5_indention_options = value;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x0004EDE4 File Offset: 0x0004CFE4
		// (set) Token: 0x060015DD RID: 5597 RVA: 0x0004EDF6 File Offset: 0x0004CFF6
		public short Indent
		{
			get
			{
				return ExtendedFormatRecord._indent.GetShortValue(this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent.SetShortValue(this.field_5_indention_options, value);
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x0004EE0F File Offset: 0x0004D00F
		// (set) Token: 0x060015DF RID: 5599 RVA: 0x0004EE21 File Offset: 0x0004D021
		public bool ShrinkToFit
		{
			get
			{
				return ExtendedFormatRecord._shrink_to_fit.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._shrink_to_fit.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x0004EE3A File Offset: 0x0004D03A
		// (set) Token: 0x060015E1 RID: 5601 RVA: 0x0004EE4C File Offset: 0x0004D04C
		public bool MergeCells
		{
			get
			{
				return ExtendedFormatRecord._merge_cells.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._merge_cells.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x0004EE65 File Offset: 0x0004D065
		// (set) Token: 0x060015E3 RID: 5603 RVA: 0x0004EE77 File Offset: 0x0004D077
		public short ReadingOrder
		{
			get
			{
				return ExtendedFormatRecord._Reading_order.GetShortValue(this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._Reading_order.SetShortValue(this.field_5_indention_options, value);
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x0004EE90 File Offset: 0x0004D090
		// (set) Token: 0x060015E5 RID: 5605 RVA: 0x0004EEA2 File Offset: 0x0004D0A2
		public bool IsIndentNotParentFormat
		{
			get
			{
				return ExtendedFormatRecord._indent_not_parent_format.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent_not_parent_format.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x0004EEBB File Offset: 0x0004D0BB
		// (set) Token: 0x060015E7 RID: 5607 RVA: 0x0004EECD File Offset: 0x0004D0CD
		public bool IsIndentNotParentFont
		{
			get
			{
				return ExtendedFormatRecord._indent_not_parent_font.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent_not_parent_font.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x0004EEE6 File Offset: 0x0004D0E6
		// (set) Token: 0x060015E9 RID: 5609 RVA: 0x0004EEF8 File Offset: 0x0004D0F8
		public bool IsIndentNotParentAlignment
		{
			get
			{
				return ExtendedFormatRecord._indent_not_parent_alignment.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent_not_parent_alignment.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x0004EF11 File Offset: 0x0004D111
		// (set) Token: 0x060015EB RID: 5611 RVA: 0x0004EF23 File Offset: 0x0004D123
		public bool IsIndentNotParentBorder
		{
			get
			{
				return ExtendedFormatRecord._indent_not_parent_border.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent_not_parent_border.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x0004EF3C File Offset: 0x0004D13C
		// (set) Token: 0x060015ED RID: 5613 RVA: 0x0004EF4E File Offset: 0x0004D14E
		public bool IsIndentNotParentPattern
		{
			get
			{
				return ExtendedFormatRecord._indent_not_parent_pattern.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent_not_parent_pattern.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x0004EF67 File Offset: 0x0004D167
		// (set) Token: 0x060015EF RID: 5615 RVA: 0x0004EF79 File Offset: 0x0004D179
		public bool IsIndentNotParentCellOptions
		{
			get
			{
				return ExtendedFormatRecord._indent_not_parent_cell_options.IsSet((int)this.field_5_indention_options);
			}
			set
			{
				this.field_5_indention_options = ExtendedFormatRecord._indent_not_parent_cell_options.SetShortBoolean(this.field_5_indention_options, value);
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x0004EF92 File Offset: 0x0004D192
		// (set) Token: 0x060015F1 RID: 5617 RVA: 0x0004EF9A File Offset: 0x0004D19A
		public short BorderOptions
		{
			get
			{
				return this.field_6_border_options;
			}
			set
			{
				this.field_6_border_options = value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x0004EFA3 File Offset: 0x0004D1A3
		// (set) Token: 0x060015F3 RID: 5619 RVA: 0x0004EFB5 File Offset: 0x0004D1B5
		public short BorderLeft
		{
			get
			{
				return ExtendedFormatRecord._border_left.GetShortValue(this.field_6_border_options);
			}
			set
			{
				this.field_6_border_options = ExtendedFormatRecord._border_left.SetShortValue(this.field_6_border_options, value);
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060015F4 RID: 5620 RVA: 0x0004EFCE File Offset: 0x0004D1CE
		// (set) Token: 0x060015F5 RID: 5621 RVA: 0x0004EFE0 File Offset: 0x0004D1E0
		public short BorderRight
		{
			get
			{
				return ExtendedFormatRecord._border_right.GetShortValue(this.field_6_border_options);
			}
			set
			{
				this.field_6_border_options = ExtendedFormatRecord._border_right.SetShortValue(this.field_6_border_options, value);
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x0004EFF9 File Offset: 0x0004D1F9
		// (set) Token: 0x060015F7 RID: 5623 RVA: 0x0004F00B File Offset: 0x0004D20B
		public short BorderTop
		{
			get
			{
				return ExtendedFormatRecord._border_top.GetShortValue(this.field_6_border_options);
			}
			set
			{
				this.field_6_border_options = ExtendedFormatRecord._border_top.SetShortValue(this.field_6_border_options, value);
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x0004F024 File Offset: 0x0004D224
		// (set) Token: 0x060015F9 RID: 5625 RVA: 0x0004F036 File Offset: 0x0004D236
		public short BorderBottom
		{
			get
			{
				return ExtendedFormatRecord._border_bottom.GetShortValue(this.field_6_border_options);
			}
			set
			{
				this.field_6_border_options = ExtendedFormatRecord._border_bottom.SetShortValue(this.field_6_border_options, value);
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x0004F04F File Offset: 0x0004D24F
		// (set) Token: 0x060015FB RID: 5627 RVA: 0x0004F057 File Offset: 0x0004D257
		public short PaletteOptions
		{
			get
			{
				return this.field_7_palette_options;
			}
			set
			{
				this.field_7_palette_options = value;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x0004F060 File Offset: 0x0004D260
		// (set) Token: 0x060015FD RID: 5629 RVA: 0x0004F072 File Offset: 0x0004D272
		public short LeftBorderPaletteIdx
		{
			get
			{
				return ExtendedFormatRecord._left_border_palette_idx.GetShortValue(this.field_7_palette_options);
			}
			set
			{
				this.field_7_palette_options = ExtendedFormatRecord._left_border_palette_idx.SetShortValue(this.field_7_palette_options, value);
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x0004F08B File Offset: 0x0004D28B
		// (set) Token: 0x060015FF RID: 5631 RVA: 0x0004F09D File Offset: 0x0004D29D
		public short RightBorderPaletteIdx
		{
			get
			{
				return ExtendedFormatRecord._right_border_palette_idx.GetShortValue(this.field_7_palette_options);
			}
			set
			{
				this.field_7_palette_options = ExtendedFormatRecord._right_border_palette_idx.SetShortValue(this.field_7_palette_options, value);
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x0004F0B6 File Offset: 0x0004D2B6
		// (set) Token: 0x06001601 RID: 5633 RVA: 0x0004F0BE File Offset: 0x0004D2BE
		public int AdtlPaletteOptions
		{
			get
			{
				return this.field_8_adtl_palette_options;
			}
			set
			{
				this.field_8_adtl_palette_options = value;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x0004F0C7 File Offset: 0x0004D2C7
		// (set) Token: 0x06001603 RID: 5635 RVA: 0x0004F0DA File Offset: 0x0004D2DA
		public short TopBorderPaletteIdx
		{
			get
			{
				return (short)ExtendedFormatRecord._top_border_palette_idx.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._top_border_palette_idx.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x0004F0F3 File Offset: 0x0004D2F3
		// (set) Token: 0x06001605 RID: 5637 RVA: 0x0004F106 File Offset: 0x0004D306
		public short BottomBorderPaletteIdx
		{
			get
			{
				return (short)ExtendedFormatRecord._bottom_border_palette_idx.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._bottom_border_palette_idx.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x0004F11F File Offset: 0x0004D31F
		// (set) Token: 0x06001607 RID: 5639 RVA: 0x0004F132 File Offset: 0x0004D332
		public short AdtlDiagBorderPaletteIdx
		{
			get
			{
				return (short)ExtendedFormatRecord._adtl_diag_border_palette_idx.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._adtl_diag_border_palette_idx.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x0004F14B File Offset: 0x0004D34B
		// (set) Token: 0x06001609 RID: 5641 RVA: 0x0004F15E File Offset: 0x0004D35E
		public short AdtlDiagLineStyle
		{
			get
			{
				return (short)ExtendedFormatRecord._adtl_diag_line_style.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._adtl_diag_line_style.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x0004F177 File Offset: 0x0004D377
		// (set) Token: 0x0600160B RID: 5643 RVA: 0x0004F189 File Offset: 0x0004D389
		public short Diagonal
		{
			get
			{
				return ExtendedFormatRecord._diag.GetShortValue(this.field_7_palette_options);
			}
			set
			{
				this.field_7_palette_options = ExtendedFormatRecord._diag.SetShortValue(this.field_7_palette_options, value);
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x0004F1A2 File Offset: 0x0004D3A2
		// (set) Token: 0x0600160D RID: 5645 RVA: 0x0004F1B5 File Offset: 0x0004D3B5
		public short AdtlFillPattern
		{
			get
			{
				return (short)ExtendedFormatRecord._adtl_fill_pattern.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._adtl_fill_pattern.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x0004F1CE File Offset: 0x0004D3CE
		// (set) Token: 0x0600160F RID: 5647 RVA: 0x0004F1D6 File Offset: 0x0004D3D6
		public short FillPaletteOptions
		{
			get
			{
				return this.field_9_fill_palette_options;
			}
			set
			{
				this.field_9_fill_palette_options = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x0004F1DF File Offset: 0x0004D3DF
		// (set) Token: 0x06001611 RID: 5649 RVA: 0x0004F1F1 File Offset: 0x0004D3F1
		public short FillForeground
		{
			get
			{
				return ExtendedFormatRecord._fill_foreground.GetShortValue(this.field_9_fill_palette_options);
			}
			set
			{
				this.field_9_fill_palette_options = ExtendedFormatRecord._fill_foreground.SetShortValue(this.field_9_fill_palette_options, value);
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x0004F20A File Offset: 0x0004D40A
		// (set) Token: 0x06001613 RID: 5651 RVA: 0x0004F21C File Offset: 0x0004D41C
		public short FillBackground
		{
			get
			{
				return ExtendedFormatRecord._fill_background.GetShortValue(this.field_9_fill_palette_options);
			}
			set
			{
				this.field_9_fill_palette_options = ExtendedFormatRecord._fill_background.SetShortValue(this.field_9_fill_palette_options, value);
			}
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x0004F238 File Offset: 0x0004D438
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EXTENDEDFORMAT]\n");
			if (this.XFType == 1)
			{
				stringBuilder.Append(" STYLE_RECORD_TYPE\n");
			}
			else if (this.XFType == 0)
			{
				stringBuilder.Append(" CELL_RECORD_TYPE\n");
			}
			stringBuilder.Append("    .fontindex       = ").Append(StringUtil.ToHexString(this.FontIndex)).Append("\n");
			stringBuilder.Append("    .formatindex     = ").Append(StringUtil.ToHexString(this.FormatIndex)).Append("\n");
			stringBuilder.Append("    .celloptions     = ").Append(StringUtil.ToHexString(this.CellOptions)).Append("\n");
			stringBuilder.Append("          .Islocked  = ").Append(this.IsLocked).Append("\n");
			stringBuilder.Append("          .Ishidden  = ").Append(this.IsHidden).Append("\n");
			stringBuilder.Append("          .recordtype= ").Append(StringUtil.ToHexString(this.XFType)).Append("\n");
			stringBuilder.Append("          .parentidx = ").Append(StringUtil.ToHexString(this.ParentIndex)).Append("\n");
			stringBuilder.Append("    .alignmentoptions= ").Append(StringUtil.ToHexString(this.AlignmentOptions)).Append("\n");
			stringBuilder.Append("          .alignment = ").Append(this.Alignment).Append("\n");
			stringBuilder.Append("          .wraptext  = ").Append(this.WrapText).Append("\n");
			stringBuilder.Append("          .valignment= ").Append(StringUtil.ToHexString(this.VerticalAlignment)).Append("\n");
			stringBuilder.Append("          .justlast  = ").Append(StringUtil.ToHexString(this.JustifyLast)).Append("\n");
			stringBuilder.Append("          .rotation  = ").Append(StringUtil.ToHexString(this.Rotation)).Append("\n");
			stringBuilder.Append("    .indentionoptions= ").Append(StringUtil.ToHexString(this.IndentionOptions)).Append("\n");
			stringBuilder.Append("          .indent    = ").Append(StringUtil.ToHexString(this.Indent)).Append("\n");
			stringBuilder.Append("          .shrinktoft= ").Append(this.ShrinkToFit).Append("\n");
			stringBuilder.Append("          .mergecells= ").Append(this.MergeCells).Append("\n");
			stringBuilder.Append("          .Readngordr= ").Append(StringUtil.ToHexString(this.ReadingOrder)).Append("\n");
			stringBuilder.Append("          .formatflag= ").Append(this.IsIndentNotParentFormat).Append("\n");
			stringBuilder.Append("          .fontflag  = ").Append(this.IsIndentNotParentFont).Append("\n");
			stringBuilder.Append("          .prntalgnmt= ").Append(this.IsIndentNotParentAlignment).Append("\n");
			stringBuilder.Append("          .borderflag= ").Append(this.IsIndentNotParentBorder).Append("\n");
			stringBuilder.Append("          .paternflag= ").Append(this.IsIndentNotParentPattern).Append("\n");
			stringBuilder.Append("          .celloption= ").Append(this.IsIndentNotParentCellOptions).Append("\n");
			stringBuilder.Append("    .borderoptns     = ").Append(StringUtil.ToHexString(this.BorderOptions)).Append("\n");
			stringBuilder.Append("          .lftln     = ").Append(StringUtil.ToHexString(this.BorderLeft)).Append("\n");
			stringBuilder.Append("          .rgtln     = ").Append(StringUtil.ToHexString(this.BorderRight)).Append("\n");
			stringBuilder.Append("          .topln     = ").Append(StringUtil.ToHexString(this.BorderTop)).Append("\n");
			stringBuilder.Append("          .btmln     = ").Append(StringUtil.ToHexString(this.BorderBottom)).Append("\n");
			stringBuilder.Append("    .paleteoptns     = ").Append(StringUtil.ToHexString(this.PaletteOptions)).Append("\n");
			stringBuilder.Append("          .leftborder= ").Append(StringUtil.ToHexString(this.LeftBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .rghtborder= ").Append(StringUtil.ToHexString(this.RightBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .diag      = ").Append(StringUtil.ToHexString(this.Diagonal)).Append("\n");
			stringBuilder.Append("    .paleteoptn2     = ").Append(StringUtil.ToHexString(this.AdtlPaletteOptions)).Append("\n");
			stringBuilder.Append("          .topborder = ").Append(StringUtil.ToHexString(this.TopBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .botmborder= ").Append(StringUtil.ToHexString(this.BottomBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .adtldiag  = ").Append(StringUtil.ToHexString(this.AdtlDiagBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .diaglnstyl= ").Append(StringUtil.ToHexString(this.AdtlDiagLineStyle)).Append("\n");
			stringBuilder.Append("          .Fillpattrn= ").Append(StringUtil.ToHexString(this.AdtlFillPattern)).Append("\n");
			stringBuilder.Append("    .Fillpaloptn     = ").Append(StringUtil.ToHexString(this.FillPaletteOptions)).Append("\n");
			stringBuilder.Append("          .foreground= ").Append(StringUtil.ToHexString(this.FillForeground)).Append("\n");
			stringBuilder.Append("          .background= ").Append(StringUtil.ToHexString(this.FillBackground)).Append("\n");
			stringBuilder.Append("[/EXTENDEDFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0004F894 File Offset: 0x0004DA94
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.FontIndex);
			out1.WriteShort((int)this.FormatIndex);
			out1.WriteShort((int)this.CellOptions);
			out1.WriteShort((int)this.AlignmentOptions);
			out1.WriteShort((int)this.IndentionOptions);
			out1.WriteShort((int)this.BorderOptions);
			out1.WriteShort((int)this.PaletteOptions);
			out1.WriteInt(this.AdtlPaletteOptions);
			out1.WriteShort((int)this.FillPaletteOptions);
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x0004F90D File Offset: 0x0004DB0D
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0004F911 File Offset: 0x0004DB11
		public override short Sid
		{
			get
			{
				return 224;
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x0004F918 File Offset: 0x0004DB18
		public override int GetHashCode()
		{
			int num = 31;
			int num2 = 1;
			num2 = num * num2 + (int)this.field_1_font_index;
			num2 = num * num2 + (int)this.field_2_format_index;
			num2 = num * num2 + (int)this.field_3_cell_options;
			num2 = num * num2 + (int)this.field_4_alignment_options;
			num2 = num * num2 + (int)this.field_5_indention_options;
			num2 = num * num2 + (int)this.field_6_border_options;
			num2 = num * num2 + (int)this.field_7_palette_options;
			num2 = num * num2 + this.field_8_adtl_palette_options;
			return num * num2 + (int)this.field_9_fill_palette_options;
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0004F990 File Offset: 0x0004DB90
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			if (obj == null)
			{
				return false;
			}
			if (obj is ExtendedFormatRecord)
			{
				ExtendedFormatRecord extendedFormatRecord = (ExtendedFormatRecord)obj;
				return this.field_1_font_index == extendedFormatRecord.field_1_font_index && this.field_2_format_index == extendedFormatRecord.field_2_format_index && this.field_3_cell_options == extendedFormatRecord.field_3_cell_options && this.field_4_alignment_options == extendedFormatRecord.field_4_alignment_options && this.field_5_indention_options == extendedFormatRecord.field_5_indention_options && this.field_6_border_options == extendedFormatRecord.field_6_border_options && this.field_7_palette_options == extendedFormatRecord.field_7_palette_options && this.field_8_adtl_palette_options == extendedFormatRecord.field_8_adtl_palette_options && this.field_9_fill_palette_options == extendedFormatRecord.field_9_fill_palette_options;
			}
			return false;
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x0004FA50 File Offset: 0x0004DC50
		public int[] StateSummary
		{
			get
			{
				return new int[]
				{
					(int)this.field_1_font_index,
					(int)this.field_2_format_index,
					(int)this.field_3_cell_options,
					(int)this.field_4_alignment_options,
					(int)this.field_5_indention_options,
					(int)this.field_6_border_options,
					(int)this.field_7_palette_options,
					this.field_8_adtl_palette_options,
					(int)this.field_9_fill_palette_options
				};
			}
		}

		// Token: 0x04000CD1 RID: 3281
		public const short sid = 224;

		// Token: 0x04000CD2 RID: 3282
		public const short NULL = -16;

		// Token: 0x04000CD3 RID: 3283
		public const short XF_STYLE = 1;

		// Token: 0x04000CD4 RID: 3284
		public const short XF_CELL = 0;

		// Token: 0x04000CD5 RID: 3285
		public const short NONE = 0;

		// Token: 0x04000CD6 RID: 3286
		public const short THIN = 1;

		// Token: 0x04000CD7 RID: 3287
		public const short MEDIUM = 2;

		// Token: 0x04000CD8 RID: 3288
		public const short DASHED = 3;

		// Token: 0x04000CD9 RID: 3289
		public const short DOTTED = 4;

		// Token: 0x04000CDA RID: 3290
		public const short THICK = 5;

		// Token: 0x04000CDB RID: 3291
		public const short DOUBLE = 6;

		// Token: 0x04000CDC RID: 3292
		public const short HAIR = 7;

		// Token: 0x04000CDD RID: 3293
		public const short MEDIUM_DASHED = 8;

		// Token: 0x04000CDE RID: 3294
		public const short DASH_DOT = 9;

		// Token: 0x04000CDF RID: 3295
		public const short MEDIUM_DASH_DOT = 10;

		// Token: 0x04000CE0 RID: 3296
		public const short DASH_DOT_DOT = 11;

		// Token: 0x04000CE1 RID: 3297
		public const short MEDIUM_DASH_DOT_DOT = 12;

		// Token: 0x04000CE2 RID: 3298
		public const short SLANTED_DASH_DOT = 13;

		// Token: 0x04000CE3 RID: 3299
		public const short GENERAL = 0;

		// Token: 0x04000CE4 RID: 3300
		public const short LEFT = 1;

		// Token: 0x04000CE5 RID: 3301
		public const short CENTER = 2;

		// Token: 0x04000CE6 RID: 3302
		public const short RIGHT = 3;

		// Token: 0x04000CE7 RID: 3303
		public const short FILL = 4;

		// Token: 0x04000CE8 RID: 3304
		public const short JUSTIFY = 5;

		// Token: 0x04000CE9 RID: 3305
		public const short CENTER_SELECTION = 6;

		// Token: 0x04000CEA RID: 3306
		public const short VERTICAL_TOP = 0;

		// Token: 0x04000CEB RID: 3307
		public const short VERTICAL_CENTER = 1;

		// Token: 0x04000CEC RID: 3308
		public const short VERTICAL_BOTTOM = 2;

		// Token: 0x04000CED RID: 3309
		public const short VERTICAL_JUSTIFY = 3;

		// Token: 0x04000CEE RID: 3310
		public const short NO_FILL = 0;

		// Token: 0x04000CEF RID: 3311
		public const short SOLID_FILL = 1;

		// Token: 0x04000CF0 RID: 3312
		public const short FINE_DOTS = 2;

		// Token: 0x04000CF1 RID: 3313
		public const short ALT_BARS = 3;

		// Token: 0x04000CF2 RID: 3314
		public const short SPARSE_DOTS = 4;

		// Token: 0x04000CF3 RID: 3315
		public const short THICK_HORZ_BANDS = 5;

		// Token: 0x04000CF4 RID: 3316
		public const short THICK_VERT_BANDS = 6;

		// Token: 0x04000CF5 RID: 3317
		public const short THICK_BACKWARD_DIAG = 7;

		// Token: 0x04000CF6 RID: 3318
		public const short THICK_FORWARD_DIAG = 8;

		// Token: 0x04000CF7 RID: 3319
		public const short BIG_SPOTS = 9;

		// Token: 0x04000CF8 RID: 3320
		public const short BRICKS = 10;

		// Token: 0x04000CF9 RID: 3321
		public const short THIN_HORZ_BANDS = 11;

		// Token: 0x04000CFA RID: 3322
		public const short THIN_VERT_BANDS = 12;

		// Token: 0x04000CFB RID: 3323
		public const short THIN_BACKWARD_DIAG = 13;

		// Token: 0x04000CFC RID: 3324
		public const short THIN_FORWARD_DIAG = 14;

		// Token: 0x04000CFD RID: 3325
		public const short SQUARES = 15;

		// Token: 0x04000CFE RID: 3326
		public const short DIAMONDS = 16;

		// Token: 0x04000CFF RID: 3327
		private short field_1_font_index;

		// Token: 0x04000D00 RID: 3328
		private short field_2_format_index;

		// Token: 0x04000D01 RID: 3329
		private static BitField _locked = BitFieldFactory.GetInstance(1);

		// Token: 0x04000D02 RID: 3330
		private static BitField _hidden = BitFieldFactory.GetInstance(2);

		// Token: 0x04000D03 RID: 3331
		private static BitField _xf_type = BitFieldFactory.GetInstance(4);

		// Token: 0x04000D04 RID: 3332
		private static BitField _123_prefix = BitFieldFactory.GetInstance(8);

		// Token: 0x04000D05 RID: 3333
		private static BitField _parent_index = BitFieldFactory.GetInstance(65520);

		// Token: 0x04000D06 RID: 3334
		private short field_3_cell_options;

		// Token: 0x04000D07 RID: 3335
		private static BitField _alignment = BitFieldFactory.GetInstance(7);

		// Token: 0x04000D08 RID: 3336
		private static BitField _wrap_text = BitFieldFactory.GetInstance(8);

		// Token: 0x04000D09 RID: 3337
		private static BitField _vertical_alignment = BitFieldFactory.GetInstance(112);

		// Token: 0x04000D0A RID: 3338
		private static BitField _justify_last = BitFieldFactory.GetInstance(128);

		// Token: 0x04000D0B RID: 3339
		private static BitField _rotation = BitFieldFactory.GetInstance(65280);

		// Token: 0x04000D0C RID: 3340
		private short field_4_alignment_options;

		// Token: 0x04000D0D RID: 3341
		private static BitField _indent = BitFieldFactory.GetInstance(15);

		// Token: 0x04000D0E RID: 3342
		private static BitField _shrink_to_fit = BitFieldFactory.GetInstance(16);

		// Token: 0x04000D0F RID: 3343
		private static BitField _merge_cells = BitFieldFactory.GetInstance(32);

		// Token: 0x04000D10 RID: 3344
		private static BitField _Reading_order = BitFieldFactory.GetInstance(192);

		// Token: 0x04000D11 RID: 3345
		private static BitField _indent_not_parent_format = BitFieldFactory.GetInstance(1024);

		// Token: 0x04000D12 RID: 3346
		private static BitField _indent_not_parent_font = BitFieldFactory.GetInstance(2048);

		// Token: 0x04000D13 RID: 3347
		private static BitField _indent_not_parent_alignment = BitFieldFactory.GetInstance(4096);

		// Token: 0x04000D14 RID: 3348
		private static BitField _indent_not_parent_border = BitFieldFactory.GetInstance(8192);

		// Token: 0x04000D15 RID: 3349
		private static BitField _indent_not_parent_pattern = BitFieldFactory.GetInstance(16384);

		// Token: 0x04000D16 RID: 3350
		private static BitField _indent_not_parent_cell_options = BitFieldFactory.GetInstance(32768);

		// Token: 0x04000D17 RID: 3351
		private short field_5_indention_options;

		// Token: 0x04000D18 RID: 3352
		private static BitField _border_left = BitFieldFactory.GetInstance(15);

		// Token: 0x04000D19 RID: 3353
		private static BitField _border_right = BitFieldFactory.GetInstance(240);

		// Token: 0x04000D1A RID: 3354
		private static BitField _border_top = BitFieldFactory.GetInstance(3840);

		// Token: 0x04000D1B RID: 3355
		private static BitField _border_bottom = BitFieldFactory.GetInstance(61440);

		// Token: 0x04000D1C RID: 3356
		private short field_6_border_options;

		// Token: 0x04000D1D RID: 3357
		private static BitField _left_border_palette_idx = BitFieldFactory.GetInstance(127);

		// Token: 0x04000D1E RID: 3358
		private static BitField _right_border_palette_idx = BitFieldFactory.GetInstance(16256);

		// Token: 0x04000D1F RID: 3359
		private static BitField _diag = BitFieldFactory.GetInstance(49152);

		// Token: 0x04000D20 RID: 3360
		private short field_7_palette_options;

		// Token: 0x04000D21 RID: 3361
		private static BitField _top_border_palette_idx = BitFieldFactory.GetInstance(127);

		// Token: 0x04000D22 RID: 3362
		private static BitField _bottom_border_palette_idx = BitFieldFactory.GetInstance(16256);

		// Token: 0x04000D23 RID: 3363
		private static BitField _adtl_diag_border_palette_idx = BitFieldFactory.GetInstance(2080768);

		// Token: 0x04000D24 RID: 3364
		private static BitField _adtl_diag_line_style = BitFieldFactory.GetInstance(31457280);

		// Token: 0x04000D25 RID: 3365
		private static BitField _adtl_fill_pattern = BitFieldFactory.GetInstance(-67108864);

		// Token: 0x04000D26 RID: 3366
		private int field_8_adtl_palette_options;

		// Token: 0x04000D27 RID: 3367
		private static BitField _fill_foreground = BitFieldFactory.GetInstance(127);

		// Token: 0x04000D28 RID: 3368
		private static BitField _fill_background = BitFieldFactory.GetInstance(16256);

		// Token: 0x04000D29 RID: 3369
		private short field_9_fill_palette_options;
	}
}
