using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000220 RID: 544
	public class ExtendedFormatRecord : Record
	{
		// Token: 0x0600134A RID: 4938 RVA: 0x00032788 File Offset: 0x00030988
		public ExtendedFormatRecord()
		{
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00032790 File Offset: 0x00030990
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

		// Token: 0x0600134C RID: 4940 RVA: 0x00032810 File Offset: 0x00030A10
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

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x00032889 File Offset: 0x00030A89
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x00032891 File Offset: 0x00030A91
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

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x0003289A File Offset: 0x00030A9A
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x000328A2 File Offset: 0x00030AA2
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

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x000328AB File Offset: 0x00030AAB
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x000328B3 File Offset: 0x00030AB3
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

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x000328BC File Offset: 0x00030ABC
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x000328CE File Offset: 0x00030ACE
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

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x000328E7 File Offset: 0x00030AE7
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x000328F9 File Offset: 0x00030AF9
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

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x00032912 File Offset: 0x00030B12
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x00032924 File Offset: 0x00030B24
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

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0003293D File Offset: 0x00030B3D
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0003294F File Offset: 0x00030B4F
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

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x00032968 File Offset: 0x00030B68
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x0003297A File Offset: 0x00030B7A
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

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x00032993 File Offset: 0x00030B93
		// (set) Token: 0x0600135E RID: 4958 RVA: 0x0003299B File Offset: 0x00030B9B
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

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x000329A4 File Offset: 0x00030BA4
		// (set) Token: 0x06001360 RID: 4960 RVA: 0x000329B6 File Offset: 0x00030BB6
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

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x000329CF File Offset: 0x00030BCF
		// (set) Token: 0x06001362 RID: 4962 RVA: 0x000329E1 File Offset: 0x00030BE1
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

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x000329FA File Offset: 0x00030BFA
		// (set) Token: 0x06001364 RID: 4964 RVA: 0x00032A0C File Offset: 0x00030C0C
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

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001365 RID: 4965 RVA: 0x00032A25 File Offset: 0x00030C25
		// (set) Token: 0x06001366 RID: 4966 RVA: 0x00032A37 File Offset: 0x00030C37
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

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001367 RID: 4967 RVA: 0x00032A50 File Offset: 0x00030C50
		// (set) Token: 0x06001368 RID: 4968 RVA: 0x00032A62 File Offset: 0x00030C62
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

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001369 RID: 4969 RVA: 0x00032A7B File Offset: 0x00030C7B
		// (set) Token: 0x0600136A RID: 4970 RVA: 0x00032A83 File Offset: 0x00030C83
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

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x00032A8C File Offset: 0x00030C8C
		// (set) Token: 0x0600136C RID: 4972 RVA: 0x00032A9E File Offset: 0x00030C9E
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

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x00032AB7 File Offset: 0x00030CB7
		// (set) Token: 0x0600136E RID: 4974 RVA: 0x00032AC9 File Offset: 0x00030CC9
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

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x0600136F RID: 4975 RVA: 0x00032AE2 File Offset: 0x00030CE2
		// (set) Token: 0x06001370 RID: 4976 RVA: 0x00032AF4 File Offset: 0x00030CF4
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

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001371 RID: 4977 RVA: 0x00032B0D File Offset: 0x00030D0D
		// (set) Token: 0x06001372 RID: 4978 RVA: 0x00032B1F File Offset: 0x00030D1F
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

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001373 RID: 4979 RVA: 0x00032B38 File Offset: 0x00030D38
		// (set) Token: 0x06001374 RID: 4980 RVA: 0x00032B4A File Offset: 0x00030D4A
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

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x00032B63 File Offset: 0x00030D63
		// (set) Token: 0x06001376 RID: 4982 RVA: 0x00032B75 File Offset: 0x00030D75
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

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x00032B8E File Offset: 0x00030D8E
		// (set) Token: 0x06001378 RID: 4984 RVA: 0x00032BA0 File Offset: 0x00030DA0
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

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x00032BB9 File Offset: 0x00030DB9
		// (set) Token: 0x0600137A RID: 4986 RVA: 0x00032BCB File Offset: 0x00030DCB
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

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00032BE4 File Offset: 0x00030DE4
		// (set) Token: 0x0600137C RID: 4988 RVA: 0x00032BF6 File Offset: 0x00030DF6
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

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x00032C0F File Offset: 0x00030E0F
		// (set) Token: 0x0600137E RID: 4990 RVA: 0x00032C21 File Offset: 0x00030E21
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

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x00032C3A File Offset: 0x00030E3A
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x00032C42 File Offset: 0x00030E42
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

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00032C4B File Offset: 0x00030E4B
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x00032C5D File Offset: 0x00030E5D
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

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00032C76 File Offset: 0x00030E76
		// (set) Token: 0x06001384 RID: 4996 RVA: 0x00032C88 File Offset: 0x00030E88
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

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x00032CA1 File Offset: 0x00030EA1
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x00032CB3 File Offset: 0x00030EB3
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

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00032CCC File Offset: 0x00030ECC
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x00032CDE File Offset: 0x00030EDE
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

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x00032CF7 File Offset: 0x00030EF7
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x00032CFF File Offset: 0x00030EFF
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

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x00032D08 File Offset: 0x00030F08
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x00032D1A File Offset: 0x00030F1A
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

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00032D33 File Offset: 0x00030F33
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x00032D45 File Offset: 0x00030F45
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

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x00032D5E File Offset: 0x00030F5E
		// (set) Token: 0x06001390 RID: 5008 RVA: 0x00032D70 File Offset: 0x00030F70
		public short Diag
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

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x00032D89 File Offset: 0x00030F89
		// (set) Token: 0x06001392 RID: 5010 RVA: 0x00032D91 File Offset: 0x00030F91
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

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00032D9A File Offset: 0x00030F9A
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x00032DAD File Offset: 0x00030FAD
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

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x00032DC6 File Offset: 0x00030FC6
		// (set) Token: 0x06001396 RID: 5014 RVA: 0x00032DD9 File Offset: 0x00030FD9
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

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x00032DF2 File Offset: 0x00030FF2
		// (set) Token: 0x06001398 RID: 5016 RVA: 0x00032E05 File Offset: 0x00031005
		public short AdtlDiag
		{
			get
			{
				return (short)ExtendedFormatRecord._adtl_diag.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._adtl_diag.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x00032E1E File Offset: 0x0003101E
		// (set) Token: 0x0600139A RID: 5018 RVA: 0x00032E31 File Offset: 0x00031031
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

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x00032E4A File Offset: 0x0003104A
		// (set) Token: 0x0600139C RID: 5020 RVA: 0x00032E5D File Offset: 0x0003105D
		public short AdtlFillPattern
		{
			get
			{
				return (short)ExtendedFormatRecord._adtl_Fill_pattern.GetValue(this.field_8_adtl_palette_options);
			}
			set
			{
				this.field_8_adtl_palette_options = ExtendedFormatRecord._adtl_Fill_pattern.SetValue(this.field_8_adtl_palette_options, (int)value);
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x00032E76 File Offset: 0x00031076
		// (set) Token: 0x0600139E RID: 5022 RVA: 0x00032E7E File Offset: 0x0003107E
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

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x00032E87 File Offset: 0x00031087
		// (set) Token: 0x060013A0 RID: 5024 RVA: 0x00032E99 File Offset: 0x00031099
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

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00032EB2 File Offset: 0x000310B2
		// (set) Token: 0x060013A2 RID: 5026 RVA: 0x00032EC4 File Offset: 0x000310C4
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

		// Token: 0x060013A3 RID: 5027 RVA: 0x00032EE0 File Offset: 0x000310E0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EXTENDEDFORMAT]\n");
			if (this.XFType == ExtendedFormatRecord.XF_STYLE)
			{
				stringBuilder.Append(" STYLE_RECORD_TYPE\n");
			}
			else if (this.XFType == ExtendedFormatRecord.XF_CELL)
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
			stringBuilder.Append("          .diag      = ").Append(StringUtil.ToHexString(this.Diag)).Append("\n");
			stringBuilder.Append("    .paleteoptn2     = ").Append(StringUtil.ToHexString(this.AdtlPaletteOptions)).Append("\n");
			stringBuilder.Append("          .topborder = ").Append(StringUtil.ToHexString(this.TopBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .botmborder= ").Append(StringUtil.ToHexString(this.BottomBorderPaletteIdx)).Append("\n");
			stringBuilder.Append("          .adtldiag  = ").Append(StringUtil.ToHexString(this.AdtlDiag)).Append("\n");
			stringBuilder.Append("          .diaglnstyl= ").Append(StringUtil.ToHexString(this.AdtlDiagLineStyle)).Append("\n");
			stringBuilder.Append("          .Fillpattrn= ").Append(StringUtil.ToHexString(this.AdtlFillPattern)).Append("\n");
			stringBuilder.Append("    .Fillpaloptn     = ").Append(StringUtil.ToHexString(this.FillPaletteOptions)).Append("\n");
			stringBuilder.Append("          .foreground= ").Append(StringUtil.ToHexString(this.FillForeground)).Append("\n");
			stringBuilder.Append("          .background= ").Append(StringUtil.ToHexString(this.FillBackground)).Append("\n");
			stringBuilder.Append("[/EXTENDEDFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x00033548 File Offset: 0x00031748
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 224);
			LittleEndian.PutShort(data, 2 + offset, 20);
			LittleEndian.PutShort(data, 4 + offset, this.FontIndex);
			LittleEndian.PutShort(data, 6 + offset, this.FormatIndex);
			LittleEndian.PutShort(data, 8 + offset, this.CellOptions);
			LittleEndian.PutShort(data, 10 + offset, this.AlignmentOptions);
			LittleEndian.PutShort(data, 12 + offset, this.IndentionOptions);
			LittleEndian.PutShort(data, 14 + offset, this.BorderOptions);
			LittleEndian.PutShort(data, 16 + offset, this.PaletteOptions);
			LittleEndian.PutInt(data, 18 + offset, this.AdtlPaletteOptions);
			LittleEndian.PutShort(data, 22 + offset, this.FillPaletteOptions);
			return this.RecordSize;
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x000335FF File Offset: 0x000317FF
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x00033603 File Offset: 0x00031803
		public override short Sid
		{
			get
			{
				return 224;
			}
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0003360C File Offset: 0x0003180C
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

		// Token: 0x060013A8 RID: 5032 RVA: 0x00033684 File Offset: 0x00031884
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

		// Token: 0x0400088F RID: 2191
		public const short sid = 224;

		// Token: 0x04000890 RID: 2192
		public static short NULL = -16;

		// Token: 0x04000891 RID: 2193
		public static short XF_STYLE = 1;

		// Token: 0x04000892 RID: 2194
		public static short XF_CELL = 0;

		// Token: 0x04000893 RID: 2195
		public static short NONE = 0;

		// Token: 0x04000894 RID: 2196
		public static short THIN = 1;

		// Token: 0x04000895 RID: 2197
		public static short MEDIUM = 2;

		// Token: 0x04000896 RID: 2198
		public static short DASHED = 3;

		// Token: 0x04000897 RID: 2199
		public static short DOTTED = 4;

		// Token: 0x04000898 RID: 2200
		public static short THICK = 5;

		// Token: 0x04000899 RID: 2201
		public static short DOUBLE = 6;

		// Token: 0x0400089A RID: 2202
		public static short HAIR = 7;

		// Token: 0x0400089B RID: 2203
		public static short MEDIUM_DASHED = 8;

		// Token: 0x0400089C RID: 2204
		public static short DASH_DOT = 9;

		// Token: 0x0400089D RID: 2205
		public static short MEDIUM_DASH_DOT = 10;

		// Token: 0x0400089E RID: 2206
		public static short DASH_DOT_DOT = 11;

		// Token: 0x0400089F RID: 2207
		public static short MEDIUM_DASH_DOT_DOT = 12;

		// Token: 0x040008A0 RID: 2208
		public static short SLANTED_DASH_DOT = 13;

		// Token: 0x040008A1 RID: 2209
		public static short GENERAL = 0;

		// Token: 0x040008A2 RID: 2210
		public static short LEFT = 1;

		// Token: 0x040008A3 RID: 2211
		public static short CENTER = 2;

		// Token: 0x040008A4 RID: 2212
		public static short RIGHT = 3;

		// Token: 0x040008A5 RID: 2213
		public static short Fill = 4;

		// Token: 0x040008A6 RID: 2214
		public static short JUSTIFY = 5;

		// Token: 0x040008A7 RID: 2215
		public static short CENTER_SELECTION = 6;

		// Token: 0x040008A8 RID: 2216
		public static short VERTICAL_TOP = 0;

		// Token: 0x040008A9 RID: 2217
		public static short VERTICAL_CENTER = 1;

		// Token: 0x040008AA RID: 2218
		public static short VERTICAL_BOTTOM = 2;

		// Token: 0x040008AB RID: 2219
		public static short VERTICAL_JUSTIFY = 3;

		// Token: 0x040008AC RID: 2220
		public static short NO_Fill = 0;

		// Token: 0x040008AD RID: 2221
		public static short SOLID_Fill = 1;

		// Token: 0x040008AE RID: 2222
		public static short FINE_DOTS = 2;

		// Token: 0x040008AF RID: 2223
		public static short ALT_BARS = 3;

		// Token: 0x040008B0 RID: 2224
		public static short SPARSE_DOTS = 4;

		// Token: 0x040008B1 RID: 2225
		public static short THICK_HORZ_BANDS = 5;

		// Token: 0x040008B2 RID: 2226
		public static short THICK_VERT_BANDS = 6;

		// Token: 0x040008B3 RID: 2227
		public static short THICK_BACKWARD_DIAG = 7;

		// Token: 0x040008B4 RID: 2228
		public static short THICK_FORWARD_DIAG = 8;

		// Token: 0x040008B5 RID: 2229
		public static short BIG_SPOTS = 9;

		// Token: 0x040008B6 RID: 2230
		public static short BRICKS = 10;

		// Token: 0x040008B7 RID: 2231
		public static short THIN_HORZ_BANDS = 11;

		// Token: 0x040008B8 RID: 2232
		public static short THIN_VERT_BANDS = 12;

		// Token: 0x040008B9 RID: 2233
		public static short THIN_BACKWARD_DIAG = 13;

		// Token: 0x040008BA RID: 2234
		public static short THIN_FORWARD_DIAG = 14;

		// Token: 0x040008BB RID: 2235
		public static short SQUARES = 15;

		// Token: 0x040008BC RID: 2236
		public static short DIAMONDS = 16;

		// Token: 0x040008BD RID: 2237
		private short field_1_font_index;

		// Token: 0x040008BE RID: 2238
		private short field_2_format_index;

		// Token: 0x040008BF RID: 2239
		private static BitField _locked = BitFieldFactory.GetInstance(1);

		// Token: 0x040008C0 RID: 2240
		private static BitField _hidden = BitFieldFactory.GetInstance(2);

		// Token: 0x040008C1 RID: 2241
		private static BitField _xf_type = BitFieldFactory.GetInstance(4);

		// Token: 0x040008C2 RID: 2242
		private static BitField _123_prefix = BitFieldFactory.GetInstance(8);

		// Token: 0x040008C3 RID: 2243
		private static BitField _parent_index = BitFieldFactory.GetInstance(65520);

		// Token: 0x040008C4 RID: 2244
		private short field_3_cell_options;

		// Token: 0x040008C5 RID: 2245
		private static BitField _alignment = BitFieldFactory.GetInstance(7);

		// Token: 0x040008C6 RID: 2246
		private static BitField _wrap_text = BitFieldFactory.GetInstance(8);

		// Token: 0x040008C7 RID: 2247
		private static BitField _vertical_alignment = BitFieldFactory.GetInstance(112);

		// Token: 0x040008C8 RID: 2248
		private static BitField _justify_last = BitFieldFactory.GetInstance(128);

		// Token: 0x040008C9 RID: 2249
		private static BitField _rotation = BitFieldFactory.GetInstance(65280);

		// Token: 0x040008CA RID: 2250
		private short field_4_alignment_options;

		// Token: 0x040008CB RID: 2251
		private static BitField _indent = BitFieldFactory.GetInstance(15);

		// Token: 0x040008CC RID: 2252
		private static BitField _shrink_to_fit = BitFieldFactory.GetInstance(16);

		// Token: 0x040008CD RID: 2253
		private static BitField _merge_cells = BitFieldFactory.GetInstance(32);

		// Token: 0x040008CE RID: 2254
		private static BitField _Reading_order = BitFieldFactory.GetInstance(192);

		// Token: 0x040008CF RID: 2255
		private static BitField _indent_not_parent_format = BitFieldFactory.GetInstance(1024);

		// Token: 0x040008D0 RID: 2256
		private static BitField _indent_not_parent_font = BitFieldFactory.GetInstance(2048);

		// Token: 0x040008D1 RID: 2257
		private static BitField _indent_not_parent_alignment = BitFieldFactory.GetInstance(4096);

		// Token: 0x040008D2 RID: 2258
		private static BitField _indent_not_parent_border = BitFieldFactory.GetInstance(8192);

		// Token: 0x040008D3 RID: 2259
		private static BitField _indent_not_parent_pattern = BitFieldFactory.GetInstance(16384);

		// Token: 0x040008D4 RID: 2260
		private static BitField _indent_not_parent_cell_options = BitFieldFactory.GetInstance(32768);

		// Token: 0x040008D5 RID: 2261
		private short field_5_indention_options;

		// Token: 0x040008D6 RID: 2262
		private static BitField _border_left = BitFieldFactory.GetInstance(15);

		// Token: 0x040008D7 RID: 2263
		private static BitField _border_right = BitFieldFactory.GetInstance(240);

		// Token: 0x040008D8 RID: 2264
		private static BitField _border_top = BitFieldFactory.GetInstance(3840);

		// Token: 0x040008D9 RID: 2265
		private static BitField _border_bottom = BitFieldFactory.GetInstance(61440);

		// Token: 0x040008DA RID: 2266
		private short field_6_border_options;

		// Token: 0x040008DB RID: 2267
		private static BitField _left_border_palette_idx = BitFieldFactory.GetInstance(127);

		// Token: 0x040008DC RID: 2268
		private static BitField _right_border_palette_idx = BitFieldFactory.GetInstance(16256);

		// Token: 0x040008DD RID: 2269
		private static BitField _diag = BitFieldFactory.GetInstance(49152);

		// Token: 0x040008DE RID: 2270
		private short field_7_palette_options;

		// Token: 0x040008DF RID: 2271
		private static BitField _top_border_palette_idx = BitFieldFactory.GetInstance(127);

		// Token: 0x040008E0 RID: 2272
		private static BitField _bottom_border_palette_idx = BitFieldFactory.GetInstance(16256);

		// Token: 0x040008E1 RID: 2273
		private static BitField _adtl_diag = BitFieldFactory.GetInstance(2080768);

		// Token: 0x040008E2 RID: 2274
		private static BitField _adtl_diag_line_style = BitFieldFactory.GetInstance(31457280);

		// Token: 0x040008E3 RID: 2275
		private static BitField _adtl_Fill_pattern = BitFieldFactory.GetInstance(-67108864);

		// Token: 0x040008E4 RID: 2276
		private int field_8_adtl_palette_options;

		// Token: 0x040008E5 RID: 2277
		private static BitField _fill_foreground = BitFieldFactory.GetInstance(127);

		// Token: 0x040008E6 RID: 2278
		private static BitField _fill_background = BitFieldFactory.GetInstance(16256);

		// Token: 0x040008E7 RID: 2279
		private short field_9_fill_palette_options;
	}
}
