using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms
{
	// Token: 0x02000179 RID: 377
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	public class DataGridTableStyle : Component, IDataGridEditingService
	{
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x0004CE34 File Offset: 0x0004B034
		// (set) Token: 0x06001425 RID: 5157 RVA: 0x0004CE3C File Offset: 0x0004B03C
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("DataGridAllowSortingDescr")]
		public bool AllowSorting
		{
			get
			{
				return this.allowSorting;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"AllowSorting"
					}));
				}
				if (this.allowSorting != value)
				{
					this.allowSorting = value;
					this.OnAllowSortingChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x06001426 RID: 5158 RVA: 0x0004CE8A File Offset: 0x0004B08A
		// (remove) Token: 0x06001427 RID: 5159 RVA: 0x0004CE9D File Offset: 0x0004B09D
		public event EventHandler AllowSortingChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventAllowSorting, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventAllowSorting, value);
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x0004CEB0 File Offset: 0x0004B0B0
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x0004CEC0 File Offset: 0x0004B0C0
		[SRCategory("CatColors")]
		[SRDescription("DataGridAlternatingBackColorDescr")]
		public Color AlternatingBackColor
		{
			get
			{
				return this.alternatingBackBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"AlternatingBackColor"
					}));
				}
				if (DataGrid.IsTransparentColor(value))
				{
					throw new ArgumentException(SR.GetString("DataGridTableStyleTransparentAlternatingBackColorNotAllowed"));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"AlternatingBackColor"
					}));
				}
				if (!this.alternatingBackBrush.Color.Equals(value))
				{
					this.alternatingBackBrush = new SolidBrush(value);
					this.InvalidateInside();
					this.OnAlternatingBackColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D6 RID: 214
		// (add) Token: 0x0600142A RID: 5162 RVA: 0x0004CF70 File Offset: 0x0004B170
		// (remove) Token: 0x0600142B RID: 5163 RVA: 0x0004CF83 File Offset: 0x0004B183
		public event EventHandler AlternatingBackColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventAlternatingBackColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventAlternatingBackColor, value);
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0004CF96 File Offset: 0x0004B196
		public void ResetAlternatingBackColor()
		{
			if (this.ShouldSerializeAlternatingBackColor())
			{
				this.AlternatingBackColor = DataGridTableStyle.DefaultAlternatingBackBrush.Color;
				this.InvalidateInside();
			}
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0004CFB6 File Offset: 0x0004B1B6
		protected virtual bool ShouldSerializeAlternatingBackColor()
		{
			return !this.AlternatingBackBrush.Equals(DataGridTableStyle.DefaultAlternatingBackBrush);
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x0004CFCB File Offset: 0x0004B1CB
		internal SolidBrush AlternatingBackBrush
		{
			get
			{
				return this.alternatingBackBrush;
			}
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0004CFD3 File Offset: 0x0004B1D3
		protected bool ShouldSerializeBackColor()
		{
			return !DataGridTableStyle.DefaultBackBrush.Equals(this.backBrush);
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0004CFE8 File Offset: 0x0004B1E8
		protected bool ShouldSerializeForeColor()
		{
			return !DataGridTableStyle.DefaultForeBrush.Equals(this.foreBrush);
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x0004CFFD File Offset: 0x0004B1FD
		internal SolidBrush BackBrush
		{
			get
			{
				return this.backBrush;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x0004D005 File Offset: 0x0004B205
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x0004D014 File Offset: 0x0004B214
		[SRCategory("CatColors")]
		[SRDescription("ControlBackColorDescr")]
		public Color BackColor
		{
			get
			{
				return this.backBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"BackColor"
					}));
				}
				if (DataGrid.IsTransparentColor(value))
				{
					throw new ArgumentException(SR.GetString("DataGridTableStyleTransparentBackColorNotAllowed"));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"BackColor"
					}));
				}
				if (!this.backBrush.Color.Equals(value))
				{
					this.backBrush = new SolidBrush(value);
					this.InvalidateInside();
					this.OnBackColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D7 RID: 215
		// (add) Token: 0x06001434 RID: 5172 RVA: 0x0004D0C4 File Offset: 0x0004B2C4
		// (remove) Token: 0x06001435 RID: 5173 RVA: 0x0004D0D7 File Offset: 0x0004B2D7
		public event EventHandler BackColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventBackColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventBackColor, value);
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0004D0EA File Offset: 0x0004B2EA
		public void ResetBackColor()
		{
			if (!this.backBrush.Equals(DataGridTableStyle.DefaultBackBrush))
			{
				this.BackColor = DataGridTableStyle.DefaultBackBrush.Color;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x0004D110 File Offset: 0x0004B310
		internal int BorderWidth
		{
			get
			{
				if (this.DataGrid == null)
				{
					return 0;
				}
				DataGridLineStyle dataGridLineStyle;
				int gridLineWidth;
				if (this.IsDefault)
				{
					dataGridLineStyle = this.DataGrid.GridLineStyle;
					gridLineWidth = this.DataGrid.GridLineWidth;
				}
				else
				{
					dataGridLineStyle = this.GridLineStyle;
					gridLineWidth = this.GridLineWidth;
				}
				if (dataGridLineStyle == DataGridLineStyle.None)
				{
					return 0;
				}
				return gridLineWidth;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x0003C6DE File Offset: 0x0003A8DE
		internal static SolidBrush DefaultAlternatingBackBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.Window;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0003C6DE File Offset: 0x0003A8DE
		internal static SolidBrush DefaultBackBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.Window;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0003C6EA File Offset: 0x0003A8EA
		internal static SolidBrush DefaultForeBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.WindowText;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0003C702 File Offset: 0x0003A902
		private static SolidBrush DefaultGridLineBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.Control;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x0003C702 File Offset: 0x0003A902
		private static SolidBrush DefaultHeaderBackBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.Control;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x0003C70E File Offset: 0x0003A90E
		private static SolidBrush DefaultHeaderForeBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.ControlText;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x0003C71A File Offset: 0x0003A91A
		private static Pen DefaultHeaderForePen
		{
			get
			{
				return new Pen(SystemColors.ControlText);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0003C726 File Offset: 0x0003A926
		private static SolidBrush DefaultLinkBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.HotTrack;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x0003C6C6 File Offset: 0x0003A8C6
		private static SolidBrush DefaultSelectionBackBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.ActiveCaption;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x0003C6D2 File Offset: 0x0003A8D2
		private static SolidBrush DefaultSelectionForeBrush
		{
			get
			{
				return (SolidBrush)SystemBrushes.ActiveCaptionText;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x0004D15F File Offset: 0x0004B35F
		// (set) Token: 0x06001443 RID: 5187 RVA: 0x0004D168 File Offset: 0x0004B368
		internal int FocusedRelation
		{
			get
			{
				return this.focusedRelation;
			}
			set
			{
				if (this.focusedRelation != value)
				{
					this.focusedRelation = value;
					if (this.focusedRelation == -1)
					{
						this.focusedTextWidth = 0;
						return;
					}
					Graphics graphics = this.DataGrid.CreateGraphicsInternal();
					this.focusedTextWidth = (int)Math.Ceiling((double)graphics.MeasureString((string)this.RelationsList[this.focusedRelation], this.DataGrid.LinkFont).Width);
					graphics.Dispose();
				}
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0004D1E4 File Offset: 0x0004B3E4
		internal int FocusedTextWidth
		{
			get
			{
				return this.focusedTextWidth;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001445 RID: 5189 RVA: 0x0004D1EC File Offset: 0x0004B3EC
		// (set) Token: 0x06001446 RID: 5190 RVA: 0x0004D1FC File Offset: 0x0004B3FC
		[SRCategory("CatColors")]
		[SRDescription("ControlForeColorDescr")]
		public Color ForeColor
		{
			get
			{
				return this.foreBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"ForeColor"
					}));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"BackColor"
					}));
				}
				if (!this.foreBrush.Color.Equals(value))
				{
					this.foreBrush = new SolidBrush(value);
					this.InvalidateInside();
					this.OnForeColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D8 RID: 216
		// (add) Token: 0x06001447 RID: 5191 RVA: 0x0004D294 File Offset: 0x0004B494
		// (remove) Token: 0x06001448 RID: 5192 RVA: 0x0004D2A7 File Offset: 0x0004B4A7
		public event EventHandler ForeColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventForeColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventForeColor, value);
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x0004D2BA File Offset: 0x0004B4BA
		internal SolidBrush ForeBrush
		{
			get
			{
				return this.foreBrush;
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0004D2C2 File Offset: 0x0004B4C2
		public void ResetForeColor()
		{
			if (!this.foreBrush.Equals(DataGridTableStyle.DefaultForeBrush))
			{
				this.ForeColor = DataGridTableStyle.DefaultForeBrush.Color;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600144B RID: 5195 RVA: 0x0004D2E6 File Offset: 0x0004B4E6
		// (set) Token: 0x0600144C RID: 5196 RVA: 0x0004D2F4 File Offset: 0x0004B4F4
		[SRCategory("CatColors")]
		[SRDescription("DataGridGridLineColorDescr")]
		public Color GridLineColor
		{
			get
			{
				return this.gridLineBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"GridLineColor"
					}));
				}
				if (this.gridLineBrush.Color != value)
				{
					if (value.IsEmpty)
					{
						throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
						{
							"GridLineColor"
						}));
					}
					this.gridLineBrush = new SolidBrush(value);
					this.OnGridLineColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x0600144D RID: 5197 RVA: 0x0004D378 File Offset: 0x0004B578
		// (remove) Token: 0x0600144E RID: 5198 RVA: 0x0004D38B File Offset: 0x0004B58B
		public event EventHandler GridLineColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventGridLineColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventGridLineColor, value);
			}
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0004D39E File Offset: 0x0004B59E
		protected virtual bool ShouldSerializeGridLineColor()
		{
			return !this.GridLineBrush.Equals(DataGridTableStyle.DefaultGridLineBrush);
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0004D3B3 File Offset: 0x0004B5B3
		public void ResetGridLineColor()
		{
			if (this.ShouldSerializeGridLineColor())
			{
				this.GridLineColor = DataGridTableStyle.DefaultGridLineBrush.Color;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x0004D3CD File Offset: 0x0004B5CD
		internal SolidBrush GridLineBrush
		{
			get
			{
				return this.gridLineBrush;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x0004D3D5 File Offset: 0x0004B5D5
		internal int GridLineWidth
		{
			get
			{
				if (this.GridLineStyle != DataGridLineStyle.Solid)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0004D3E3 File Offset: 0x0004B5E3
		// (set) Token: 0x06001454 RID: 5204 RVA: 0x0004D3EC File Offset: 0x0004B5EC
		[SRCategory("CatAppearance")]
		[DefaultValue(DataGridLineStyle.Solid)]
		[SRDescription("DataGridGridLineStyleDescr")]
		public DataGridLineStyle GridLineStyle
		{
			get
			{
				return this.gridLineStyle;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"GridLineStyle"
					}));
				}
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridLineStyle));
				}
				if (this.gridLineStyle != value)
				{
					this.gridLineStyle = value;
					this.OnGridLineStyleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000DA RID: 218
		// (add) Token: 0x06001455 RID: 5205 RVA: 0x0004D460 File Offset: 0x0004B660
		// (remove) Token: 0x06001456 RID: 5206 RVA: 0x0004D473 File Offset: 0x0004B673
		public event EventHandler GridLineStyleChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventGridLineStyle, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventGridLineStyle, value);
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x0004D486 File Offset: 0x0004B686
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x0004D494 File Offset: 0x0004B694
		[SRCategory("CatColors")]
		[SRDescription("DataGridHeaderBackColorDescr")]
		public Color HeaderBackColor
		{
			get
			{
				return this.headerBackBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"HeaderBackColor"
					}));
				}
				if (DataGrid.IsTransparentColor(value))
				{
					throw new ArgumentException(SR.GetString("DataGridTableStyleTransparentHeaderBackColorNotAllowed"));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"HeaderBackColor"
					}));
				}
				if (!value.Equals(this.headerBackBrush.Color))
				{
					this.headerBackBrush = new SolidBrush(value);
					this.OnHeaderBackColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000DB RID: 219
		// (add) Token: 0x06001459 RID: 5209 RVA: 0x0004D53C File Offset: 0x0004B73C
		// (remove) Token: 0x0600145A RID: 5210 RVA: 0x0004D54F File Offset: 0x0004B74F
		public event EventHandler HeaderBackColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventHeaderBackColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventHeaderBackColor, value);
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0004D562 File Offset: 0x0004B762
		internal SolidBrush HeaderBackBrush
		{
			get
			{
				return this.headerBackBrush;
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0004D56A File Offset: 0x0004B76A
		protected virtual bool ShouldSerializeHeaderBackColor()
		{
			return !this.HeaderBackBrush.Equals(DataGridTableStyle.DefaultHeaderBackBrush);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0004D57F File Offset: 0x0004B77F
		public void ResetHeaderBackColor()
		{
			if (this.ShouldSerializeHeaderBackColor())
			{
				this.HeaderBackColor = DataGridTableStyle.DefaultHeaderBackBrush.Color;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x0004D599 File Offset: 0x0004B799
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x0004D5C4 File Offset: 0x0004B7C4
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[AmbientValue(null)]
		[SRDescription("DataGridHeaderFontDescr")]
		public Font HeaderFont
		{
			get
			{
				if (this.headerFont != null)
				{
					return this.headerFont;
				}
				if (this.DataGrid != null)
				{
					return this.DataGrid.Font;
				}
				return Control.DefaultFont;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"HeaderFont"
					}));
				}
				if ((value == null && this.headerFont != null) || (value != null && !value.Equals(this.headerFont)))
				{
					this.headerFont = value;
					this.OnHeaderFontChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000DC RID: 220
		// (add) Token: 0x06001460 RID: 5216 RVA: 0x0004D625 File Offset: 0x0004B825
		// (remove) Token: 0x06001461 RID: 5217 RVA: 0x0004D638 File Offset: 0x0004B838
		public event EventHandler HeaderFontChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventHeaderFont, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventHeaderFont, value);
			}
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0004D64B File Offset: 0x0004B84B
		private bool ShouldSerializeHeaderFont()
		{
			return this.headerFont != null;
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0004D656 File Offset: 0x0004B856
		public void ResetHeaderFont()
		{
			if (this.headerFont != null)
			{
				this.headerFont = null;
				this.OnHeaderFontChanged(EventArgs.Empty);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0004D672 File Offset: 0x0004B872
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x0004D680 File Offset: 0x0004B880
		[SRCategory("CatColors")]
		[SRDescription("DataGridHeaderForeColorDescr")]
		public Color HeaderForeColor
		{
			get
			{
				return this.headerForePen.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"HeaderForeColor"
					}));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"HeaderForeColor"
					}));
				}
				if (!value.Equals(this.headerForePen.Color))
				{
					this.headerForePen = new Pen(value);
					this.headerForeBrush = new SolidBrush(value);
					this.OnHeaderForeColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000DD RID: 221
		// (add) Token: 0x06001466 RID: 5222 RVA: 0x0004D71C File Offset: 0x0004B91C
		// (remove) Token: 0x06001467 RID: 5223 RVA: 0x0004D72F File Offset: 0x0004B92F
		public event EventHandler HeaderForeColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventHeaderForeColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventHeaderForeColor, value);
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0004D742 File Offset: 0x0004B942
		protected virtual bool ShouldSerializeHeaderForeColor()
		{
			return !this.HeaderForePen.Equals(DataGridTableStyle.DefaultHeaderForePen);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0004D757 File Offset: 0x0004B957
		public void ResetHeaderForeColor()
		{
			if (this.ShouldSerializeHeaderForeColor())
			{
				this.HeaderForeColor = DataGridTableStyle.DefaultHeaderForeBrush.Color;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x0004D771 File Offset: 0x0004B971
		internal SolidBrush HeaderForeBrush
		{
			get
			{
				return this.headerForeBrush;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x0004D779 File Offset: 0x0004B979
		internal Pen HeaderForePen
		{
			get
			{
				return this.headerForePen;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x0004D781 File Offset: 0x0004B981
		// (set) Token: 0x0600146D RID: 5229 RVA: 0x0004D790 File Offset: 0x0004B990
		[SRCategory("CatColors")]
		[SRDescription("DataGridLinkColorDescr")]
		public Color LinkColor
		{
			get
			{
				return this.linkBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"LinkColor"
					}));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"LinkColor"
					}));
				}
				if (!this.linkBrush.Color.Equals(value))
				{
					this.linkBrush = new SolidBrush(value);
					this.OnLinkColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000DE RID: 222
		// (add) Token: 0x0600146E RID: 5230 RVA: 0x0004D822 File Offset: 0x0004BA22
		// (remove) Token: 0x0600146F RID: 5231 RVA: 0x0004D835 File Offset: 0x0004BA35
		public event EventHandler LinkColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventLinkColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventLinkColor, value);
			}
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0004D848 File Offset: 0x0004BA48
		protected virtual bool ShouldSerializeLinkColor()
		{
			return !this.LinkBrush.Equals(DataGridTableStyle.DefaultLinkBrush);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0004D85D File Offset: 0x0004BA5D
		public void ResetLinkColor()
		{
			if (this.ShouldSerializeLinkColor())
			{
				this.LinkColor = DataGridTableStyle.DefaultLinkBrush.Color;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x0004D877 File Offset: 0x0004BA77
		internal Brush LinkBrush
		{
			get
			{
				return this.linkBrush;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x0004D87F File Offset: 0x0004BA7F
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x0000704A File Offset: 0x0000524A
		[SRDescription("DataGridLinkHoverColorDescr")]
		[SRCategory("CatColors")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color LinkHoverColor
		{
			get
			{
				return this.LinkColor;
			}
			set
			{
			}
		}

		// Token: 0x140000DF RID: 223
		// (add) Token: 0x06001475 RID: 5237 RVA: 0x0004D887 File Offset: 0x0004BA87
		// (remove) Token: 0x06001476 RID: 5238 RVA: 0x0004D89A File Offset: 0x0004BA9A
		public event EventHandler LinkHoverColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventLinkHoverColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventLinkHoverColor, value);
			}
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		protected virtual bool ShouldSerializeLinkHoverColor()
		{
			return false;
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x0004D8AD File Offset: 0x0004BAAD
		internal Rectangle RelationshipRect
		{
			get
			{
				if (this.relationshipRect.IsEmpty)
				{
					this.ComputeRelationshipRect();
				}
				return this.relationshipRect;
			}
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0004D8CC File Offset: 0x0004BACC
		private Rectangle ComputeRelationshipRect()
		{
			if (this.relationshipRect.IsEmpty && this.DataGrid.AllowNavigation)
			{
				Graphics graphics = this.DataGrid.CreateGraphicsInternal();
				this.relationshipRect = default(Rectangle);
				this.relationshipRect.X = 0;
				int num = 0;
				for (int i = 0; i < this.RelationsList.Count; i++)
				{
					int num2 = (int)Math.Ceiling((double)graphics.MeasureString((string)this.RelationsList[i], this.DataGrid.LinkFont).Width);
					if (num2 > num)
					{
						num = num2;
					}
				}
				graphics.Dispose();
				this.relationshipRect.Width = num + 5;
				this.relationshipRect.Width = this.relationshipRect.Width + 2;
				this.relationshipRect.Height = this.BorderWidth + this.relationshipHeight * this.RelationsList.Count;
				this.relationshipRect.Height = this.relationshipRect.Height + 2;
				if (this.RelationsList.Count > 0)
				{
					this.relationshipRect.Height = this.relationshipRect.Height + 2;
				}
			}
			return this.relationshipRect;
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0004D9F3 File Offset: 0x0004BBF3
		internal void ResetRelationsUI()
		{
			this.relationshipRect = Rectangle.Empty;
			this.focusedRelation = -1;
			this.relationshipHeight = this.dataGrid.LinkFontHeight + 1;
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x0004DA1A File Offset: 0x0004BC1A
		internal int RelationshipHeight
		{
			get
			{
				return this.relationshipHeight;
			}
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0000704A File Offset: 0x0000524A
		public void ResetLinkHoverColor()
		{
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x0004DA22 File Offset: 0x0004BC22
		// (set) Token: 0x0600147E RID: 5246 RVA: 0x0004DA2C File Offset: 0x0004BC2C
		[DefaultValue(75)]
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[SRDescription("DataGridPreferredColumnWidthDescr")]
		[TypeConverter(typeof(DataGridPreferredColumnWidthTypeConverter))]
		public int PreferredColumnWidth
		{
			get
			{
				return this.preferredColumnWidth;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"PreferredColumnWidth"
					}));
				}
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("DataGridColumnWidth"), "PreferredColumnWidth");
				}
				if (this.preferredColumnWidth != value)
				{
					this.preferredColumnWidth = value;
					this.OnPreferredColumnWidthChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E0 RID: 224
		// (add) Token: 0x0600147F RID: 5247 RVA: 0x0004DA93 File Offset: 0x0004BC93
		// (remove) Token: 0x06001480 RID: 5248 RVA: 0x0004DAA6 File Offset: 0x0004BCA6
		public event EventHandler PreferredColumnWidthChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventPreferredColumnWidth, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventPreferredColumnWidth, value);
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x0004DAB9 File Offset: 0x0004BCB9
		// (set) Token: 0x06001482 RID: 5250 RVA: 0x0004DAC4 File Offset: 0x0004BCC4
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[SRDescription("DataGridPreferredRowHeightDescr")]
		public int PreferredRowHeight
		{
			get
			{
				return this.prefferedRowHeight;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"PrefferedRowHeight"
					}));
				}
				if (value < 0)
				{
					throw new ArgumentException(SR.GetString("DataGridRowRowHeight"));
				}
				this.prefferedRowHeight = value;
				this.OnPreferredRowHeightChanged(EventArgs.Empty);
			}
		}

		// Token: 0x140000E1 RID: 225
		// (add) Token: 0x06001483 RID: 5251 RVA: 0x0004DB1D File Offset: 0x0004BD1D
		// (remove) Token: 0x06001484 RID: 5252 RVA: 0x0004DB30 File Offset: 0x0004BD30
		public event EventHandler PreferredRowHeightChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventPreferredRowHeight, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventPreferredRowHeight, value);
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0004DB43 File Offset: 0x0004BD43
		private void ResetPreferredRowHeight()
		{
			this.PreferredRowHeight = DataGridTableStyle.defaultFontHeight + 3;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0004DB52 File Offset: 0x0004BD52
		protected bool ShouldSerializePreferredRowHeight()
		{
			return this.prefferedRowHeight != DataGridTableStyle.defaultFontHeight + 3;
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x0004DB66 File Offset: 0x0004BD66
		// (set) Token: 0x06001488 RID: 5256 RVA: 0x0004DB6E File Offset: 0x0004BD6E
		[SRCategory("CatDisplay")]
		[DefaultValue(true)]
		[SRDescription("DataGridColumnHeadersVisibleDescr")]
		public bool ColumnHeadersVisible
		{
			get
			{
				return this.columnHeadersVisible;
			}
			set
			{
				if (this.columnHeadersVisible != value)
				{
					this.columnHeadersVisible = value;
					this.OnColumnHeadersVisibleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E2 RID: 226
		// (add) Token: 0x06001489 RID: 5257 RVA: 0x0004DB8B File Offset: 0x0004BD8B
		// (remove) Token: 0x0600148A RID: 5258 RVA: 0x0004DB9E File Offset: 0x0004BD9E
		public event EventHandler ColumnHeadersVisibleChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventColumnHeadersVisible, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventColumnHeadersVisible, value);
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x0004DBB1 File Offset: 0x0004BDB1
		// (set) Token: 0x0600148C RID: 5260 RVA: 0x0004DBB9 File Offset: 0x0004BDB9
		[SRCategory("CatDisplay")]
		[DefaultValue(true)]
		[SRDescription("DataGridRowHeadersVisibleDescr")]
		public bool RowHeadersVisible
		{
			get
			{
				return this.rowHeadersVisible;
			}
			set
			{
				if (this.rowHeadersVisible != value)
				{
					this.rowHeadersVisible = value;
					this.OnRowHeadersVisibleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E3 RID: 227
		// (add) Token: 0x0600148D RID: 5261 RVA: 0x0004DBD6 File Offset: 0x0004BDD6
		// (remove) Token: 0x0600148E RID: 5262 RVA: 0x0004DBE9 File Offset: 0x0004BDE9
		public event EventHandler RowHeadersVisibleChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventRowHeadersVisible, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventRowHeadersVisible, value);
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x0004DBFC File Offset: 0x0004BDFC
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x0004DC04 File Offset: 0x0004BE04
		[SRCategory("CatLayout")]
		[DefaultValue(35)]
		[Localizable(true)]
		[SRDescription("DataGridRowHeaderWidthDescr")]
		public int RowHeaderWidth
		{
			get
			{
				return this.rowHeaderWidth;
			}
			set
			{
				if (this.DataGrid != null)
				{
					value = Math.Max(this.DataGrid.MinimumRowHeaderWidth(), value);
				}
				if (this.rowHeaderWidth != value)
				{
					this.rowHeaderWidth = value;
					this.OnRowHeaderWidthChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E4 RID: 228
		// (add) Token: 0x06001491 RID: 5265 RVA: 0x0004DC3C File Offset: 0x0004BE3C
		// (remove) Token: 0x06001492 RID: 5266 RVA: 0x0004DC4F File Offset: 0x0004BE4F
		public event EventHandler RowHeaderWidthChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventRowHeaderWidth, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventRowHeaderWidth, value);
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x0004DC62 File Offset: 0x0004BE62
		// (set) Token: 0x06001494 RID: 5268 RVA: 0x0004DC70 File Offset: 0x0004BE70
		[SRCategory("CatColors")]
		[SRDescription("DataGridSelectionBackColorDescr")]
		public Color SelectionBackColor
		{
			get
			{
				return this.selectionBackBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"SelectionBackColor"
					}));
				}
				if (DataGrid.IsTransparentColor(value))
				{
					throw new ArgumentException(SR.GetString("DataGridTableStyleTransparentSelectionBackColorNotAllowed"));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"SelectionBackColor"
					}));
				}
				if (!value.Equals(this.selectionBackBrush.Color))
				{
					this.selectionBackBrush = new SolidBrush(value);
					this.InvalidateInside();
					this.OnSelectionBackColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E5 RID: 229
		// (add) Token: 0x06001495 RID: 5269 RVA: 0x0004DD1E File Offset: 0x0004BF1E
		// (remove) Token: 0x06001496 RID: 5270 RVA: 0x0004DD31 File Offset: 0x0004BF31
		public event EventHandler SelectionBackColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventSelectionBackColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventSelectionBackColor, value);
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x0004DD44 File Offset: 0x0004BF44
		internal SolidBrush SelectionBackBrush
		{
			get
			{
				return this.selectionBackBrush;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x0004DD4C File Offset: 0x0004BF4C
		internal SolidBrush SelectionForeBrush
		{
			get
			{
				return this.selectionForeBrush;
			}
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x0004DD54 File Offset: 0x0004BF54
		protected bool ShouldSerializeSelectionBackColor()
		{
			return !DataGridTableStyle.DefaultSelectionBackBrush.Equals(this.selectionBackBrush);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0004DD69 File Offset: 0x0004BF69
		public void ResetSelectionBackColor()
		{
			if (this.ShouldSerializeSelectionBackColor())
			{
				this.SelectionBackColor = DataGridTableStyle.DefaultSelectionBackBrush.Color;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x0004DD83 File Offset: 0x0004BF83
		// (set) Token: 0x0600149C RID: 5276 RVA: 0x0004DD90 File Offset: 0x0004BF90
		[Description("The foreground color for the current data grid row")]
		[SRCategory("CatColors")]
		[SRDescription("DataGridSelectionForeColorDescr")]
		public Color SelectionForeColor
		{
			get
			{
				return this.selectionForeBrush.Color;
			}
			set
			{
				if (this.isDefaultTableStyle)
				{
					throw new ArgumentException(SR.GetString("DataGridDefaultTableSet", new object[]
					{
						"SelectionForeColor"
					}));
				}
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("DataGridEmptyColor", new object[]
					{
						"SelectionForeColor"
					}));
				}
				if (!value.Equals(this.selectionForeBrush.Color))
				{
					this.selectionForeBrush = new SolidBrush(value);
					this.InvalidateInside();
					this.OnSelectionForeColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E6 RID: 230
		// (add) Token: 0x0600149D RID: 5277 RVA: 0x0004DE26 File Offset: 0x0004C026
		// (remove) Token: 0x0600149E RID: 5278 RVA: 0x0004DE39 File Offset: 0x0004C039
		public event EventHandler SelectionForeColorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventSelectionForeColor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventSelectionForeColor, value);
			}
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x0004DE4C File Offset: 0x0004C04C
		protected virtual bool ShouldSerializeSelectionForeColor()
		{
			return !this.SelectionForeBrush.Equals(DataGridTableStyle.DefaultSelectionForeBrush);
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0004DE61 File Offset: 0x0004C061
		public void ResetSelectionForeColor()
		{
			if (this.ShouldSerializeSelectionForeColor())
			{
				this.SelectionForeColor = DataGridTableStyle.DefaultSelectionForeBrush.Color;
			}
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0004DE7B File Offset: 0x0004C07B
		private void InvalidateInside()
		{
			if (this.DataGrid != null)
			{
				this.DataGrid.InvalidateInside();
			}
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x0004DE90 File Offset: 0x0004C090
		public DataGridTableStyle(bool isDefaultTableStyle)
		{
			this.gridColumns = new GridColumnStylesCollection(this, isDefaultTableStyle);
			this.gridColumns.CollectionChanged += this.OnColumnCollectionChanged;
			this.isDefaultTableStyle = isDefaultTableStyle;
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0004DF9E File Offset: 0x0004C19E
		public DataGridTableStyle() : this(false)
		{
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x0004DFA7 File Offset: 0x0004C1A7
		public DataGridTableStyle(CurrencyManager listManager) : this()
		{
			this.mappingName = listManager.GetListName();
			this.SetGridColumnStylesCollection(listManager);
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x0004DFC4 File Offset: 0x0004C1C4
		internal void SetRelationsList(CurrencyManager listManager)
		{
			PropertyDescriptorCollection itemProperties = listManager.GetItemProperties();
			int count = itemProperties.Count;
			if (this.relationsList.Count > 0)
			{
				this.relationsList.Clear();
			}
			for (int i = 0; i < count; i++)
			{
				PropertyDescriptor propertyDescriptor = itemProperties[i];
				if (DataGridTableStyle.PropertyDescriptorIsARelation(propertyDescriptor))
				{
					this.relationsList.Add(propertyDescriptor.Name);
				}
			}
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x0004E028 File Offset: 0x0004C228
		internal void SetGridColumnStylesCollection(CurrencyManager listManager)
		{
			this.gridColumns.CollectionChanged -= this.OnColumnCollectionChanged;
			PropertyDescriptorCollection itemProperties = listManager.GetItemProperties();
			if (this.relationsList.Count > 0)
			{
				this.relationsList.Clear();
			}
			int count = itemProperties.Count;
			for (int i = 0; i < count; i++)
			{
				PropertyDescriptor propertyDescriptor = itemProperties[i];
				if (propertyDescriptor.IsBrowsable)
				{
					if (DataGridTableStyle.PropertyDescriptorIsARelation(propertyDescriptor))
					{
						this.relationsList.Add(propertyDescriptor.Name);
					}
					else
					{
						DataGridColumnStyle dataGridColumnStyle = this.CreateGridColumn(propertyDescriptor, this.isDefaultTableStyle);
						if (this.isDefaultTableStyle)
						{
							this.gridColumns.AddDefaultColumn(dataGridColumnStyle);
						}
						else
						{
							dataGridColumnStyle.MappingName = propertyDescriptor.Name;
							dataGridColumnStyle.HeaderText = propertyDescriptor.Name;
							this.gridColumns.Add(dataGridColumnStyle);
						}
					}
				}
			}
			this.gridColumns.CollectionChanged += this.OnColumnCollectionChanged;
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x0004E113 File Offset: 0x0004C313
		private static bool PropertyDescriptorIsARelation(PropertyDescriptor prop)
		{
			return typeof(IList).IsAssignableFrom(prop.PropertyType) && !typeof(Array).IsAssignableFrom(prop.PropertyType);
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0004E146 File Offset: 0x0004C346
		protected internal virtual DataGridColumnStyle CreateGridColumn(PropertyDescriptor prop)
		{
			return this.CreateGridColumn(prop, false);
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0004E150 File Offset: 0x0004C350
		protected internal virtual DataGridColumnStyle CreateGridColumn(PropertyDescriptor prop, bool isDefault)
		{
			Type propertyType = prop.PropertyType;
			DataGridColumnStyle result;
			if (propertyType.Equals(typeof(bool)))
			{
				result = new DataGridBoolColumn(prop, isDefault);
			}
			else if (propertyType.Equals(typeof(string)))
			{
				result = new DataGridTextBoxColumn(prop, isDefault);
			}
			else if (propertyType.Equals(typeof(DateTime)))
			{
				result = new DataGridTextBoxColumn(prop, "d", isDefault);
			}
			else if (propertyType.Equals(typeof(short)) || propertyType.Equals(typeof(int)) || propertyType.Equals(typeof(long)) || propertyType.Equals(typeof(ushort)) || propertyType.Equals(typeof(uint)) || propertyType.Equals(typeof(ulong)) || propertyType.Equals(typeof(decimal)) || propertyType.Equals(typeof(double)) || propertyType.Equals(typeof(float)) || propertyType.Equals(typeof(byte)) || propertyType.Equals(typeof(sbyte)))
			{
				result = new DataGridTextBoxColumn(prop, "G", isDefault);
			}
			else
			{
				result = new DataGridTextBoxColumn(prop, isDefault);
			}
			return result;
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x0004E2AF File Offset: 0x0004C4AF
		internal void ResetRelationsList()
		{
			if (this.isDefaultTableStyle)
			{
				this.relationsList.Clear();
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0004E2C4 File Offset: 0x0004C4C4
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x0004E2CC File Offset: 0x0004C4CC
		[Editor("System.Windows.Forms.Design.DataGridTableStyleMappingNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue("")]
		public string MappingName
		{
			get
			{
				return this.mappingName;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (value.Equals(this.mappingName))
				{
					return;
				}
				string text = this.MappingName;
				this.mappingName = value;
				try
				{
					if (this.DataGrid != null)
					{
						this.DataGrid.TableStyles.CheckForMappingNameDuplicates(this);
					}
				}
				catch
				{
					this.mappingName = text;
					throw;
				}
				this.OnMappingNameChanged(EventArgs.Empty);
			}
		}

		// Token: 0x140000E7 RID: 231
		// (add) Token: 0x060014AD RID: 5293 RVA: 0x0004E340 File Offset: 0x0004C540
		// (remove) Token: 0x060014AE RID: 5294 RVA: 0x0004E353 File Offset: 0x0004C553
		public event EventHandler MappingNameChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventMappingName, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventMappingName, value);
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0004E366 File Offset: 0x0004C566
		internal ArrayList RelationsList
		{
			get
			{
				return this.relationsList;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0004E36E File Offset: 0x0004C56E
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public virtual GridColumnStylesCollection GridColumnStyles
		{
			get
			{
				return this.gridColumns;
			}
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x0004E378 File Offset: 0x0004C578
		internal void SetInternalDataGrid(DataGrid dG, bool force)
		{
			if (this.dataGrid != null && this.dataGrid.Equals(dG) && !force)
			{
				return;
			}
			this.dataGrid = dG;
			if (dG != null && dG.Initializing)
			{
				return;
			}
			int count = this.gridColumns.Count;
			for (int i = 0; i < count; i++)
			{
				this.gridColumns[i].SetDataGridInternalInColumn(dG);
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0004E3DC File Offset: 0x0004C5DC
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x0004E3E4 File Offset: 0x0004C5E4
		[Browsable(false)]
		public virtual DataGrid DataGrid
		{
			get
			{
				return this.dataGrid;
			}
			set
			{
				this.SetInternalDataGrid(value, true);
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x0004E3EE File Offset: 0x0004C5EE
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x0004E3F6 File Offset: 0x0004C5F6
		[DefaultValue(false)]
		public virtual bool ReadOnly
		{
			get
			{
				return this.readOnly;
			}
			set
			{
				if (this.readOnly != value)
				{
					this.readOnly = value;
					this.OnReadOnlyChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000E8 RID: 232
		// (add) Token: 0x060014B6 RID: 5302 RVA: 0x0004E413 File Offset: 0x0004C613
		// (remove) Token: 0x060014B7 RID: 5303 RVA: 0x0004E426 File Offset: 0x0004C626
		public event EventHandler ReadOnlyChanged
		{
			add
			{
				base.Events.AddHandler(DataGridTableStyle.EventReadOnly, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridTableStyle.EventReadOnly, value);
			}
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0004E43C File Offset: 0x0004C63C
		public bool BeginEdit(DataGridColumnStyle gridColumn, int rowNumber)
		{
			DataGrid dataGrid = this.DataGrid;
			return dataGrid != null && dataGrid.BeginEdit(gridColumn, rowNumber);
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x0004E460 File Offset: 0x0004C660
		public bool EndEdit(DataGridColumnStyle gridColumn, int rowNumber, bool shouldAbort)
		{
			DataGrid dataGrid = this.DataGrid;
			return dataGrid != null && dataGrid.EndEdit(gridColumn, rowNumber, shouldAbort);
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0004E484 File Offset: 0x0004C684
		internal void InvalidateColumn(DataGridColumnStyle column)
		{
			int num = this.GridColumnStyles.IndexOf(column);
			if (num >= 0 && this.DataGrid != null)
			{
				this.DataGrid.InvalidateColumn(num);
			}
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0004E4B8 File Offset: 0x0004C6B8
		private void OnColumnCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
			this.gridColumns.CollectionChanged -= this.OnColumnCollectionChanged;
			try
			{
				DataGrid dataGrid = this.DataGrid;
				DataGridColumnStyle dataGridColumnStyle = e.Element as DataGridColumnStyle;
				if (e.Action == CollectionChangeAction.Add)
				{
					if (dataGridColumnStyle != null)
					{
						dataGridColumnStyle.SetDataGridInternalInColumn(dataGrid);
					}
				}
				else if (e.Action == CollectionChangeAction.Remove)
				{
					if (dataGridColumnStyle != null)
					{
						dataGridColumnStyle.SetDataGridInternalInColumn(null);
					}
				}
				else if (e.Element != null)
				{
					for (int i = 0; i < this.gridColumns.Count; i++)
					{
						this.gridColumns[i].SetDataGridInternalInColumn(null);
					}
				}
				if (dataGrid != null)
				{
					dataGrid.OnColumnCollectionChanged(this, e);
				}
			}
			finally
			{
				this.gridColumns.CollectionChanged += this.OnColumnCollectionChanged;
			}
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0004E580 File Offset: 0x0004C780
		protected virtual void OnReadOnlyChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventReadOnly] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0004E5B0 File Offset: 0x0004C7B0
		protected virtual void OnMappingNameChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventMappingName] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0004E5E0 File Offset: 0x0004C7E0
		protected virtual void OnAlternatingBackColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventAlternatingBackColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x0004E610 File Offset: 0x0004C810
		protected virtual void OnForeColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventBackColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0004E640 File Offset: 0x0004C840
		protected virtual void OnBackColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventForeColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x0004E670 File Offset: 0x0004C870
		protected virtual void OnAllowSortingChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventAllowSorting] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x0004E6A0 File Offset: 0x0004C8A0
		protected virtual void OnGridLineColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventGridLineColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0004E6D0 File Offset: 0x0004C8D0
		protected virtual void OnGridLineStyleChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventGridLineStyle] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0004E700 File Offset: 0x0004C900
		protected virtual void OnHeaderBackColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventHeaderBackColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x0004E730 File Offset: 0x0004C930
		protected virtual void OnHeaderFontChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventHeaderFont] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0004E760 File Offset: 0x0004C960
		protected virtual void OnHeaderForeColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventHeaderForeColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x0004E790 File Offset: 0x0004C990
		protected virtual void OnLinkColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventLinkColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0004E7C0 File Offset: 0x0004C9C0
		protected virtual void OnLinkHoverColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventLinkHoverColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
		protected virtual void OnPreferredRowHeightChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventPreferredRowHeight] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0004E820 File Offset: 0x0004CA20
		protected virtual void OnPreferredColumnWidthChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventPreferredColumnWidth] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0004E850 File Offset: 0x0004CA50
		protected virtual void OnColumnHeadersVisibleChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventColumnHeadersVisible] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0004E880 File Offset: 0x0004CA80
		protected virtual void OnRowHeadersVisibleChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventRowHeadersVisible] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x0004E8B0 File Offset: 0x0004CAB0
		protected virtual void OnRowHeaderWidthChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventRowHeaderWidth] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x0004E8E0 File Offset: 0x0004CAE0
		protected virtual void OnSelectionForeColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventSelectionForeColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x0004E910 File Offset: 0x0004CB10
		protected virtual void OnSelectionBackColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridTableStyle.EventSelectionBackColor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x0004E940 File Offset: 0x0004CB40
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				GridColumnStylesCollection gridColumnStyles = this.GridColumnStyles;
				if (gridColumnStyles != null)
				{
					for (int i = 0; i < gridColumnStyles.Count; i++)
					{
						gridColumnStyles[i].Dispose();
					}
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x0004E97E File Offset: 0x0004CB7E
		internal bool IsDefault
		{
			get
			{
				return this.isDefaultTableStyle;
			}
		}

		// Token: 0x040009DD RID: 2525
		internal DataGrid dataGrid;

		// Token: 0x040009DE RID: 2526
		private int relationshipHeight;

		// Token: 0x040009DF RID: 2527
		internal const int relationshipSpacing = 1;

		// Token: 0x040009E0 RID: 2528
		private Rectangle relationshipRect = Rectangle.Empty;

		// Token: 0x040009E1 RID: 2529
		private int focusedRelation = -1;

		// Token: 0x040009E2 RID: 2530
		private int focusedTextWidth;

		// Token: 0x040009E3 RID: 2531
		private ArrayList relationsList = new ArrayList(2);

		// Token: 0x040009E4 RID: 2532
		private string mappingName = "";

		// Token: 0x040009E5 RID: 2533
		private GridColumnStylesCollection gridColumns;

		// Token: 0x040009E6 RID: 2534
		private bool readOnly;

		// Token: 0x040009E7 RID: 2535
		private bool isDefaultTableStyle;

		// Token: 0x040009E8 RID: 2536
		private static readonly object EventAllowSorting = new object();

		// Token: 0x040009E9 RID: 2537
		private static readonly object EventGridLineColor = new object();

		// Token: 0x040009EA RID: 2538
		private static readonly object EventGridLineStyle = new object();

		// Token: 0x040009EB RID: 2539
		private static readonly object EventHeaderBackColor = new object();

		// Token: 0x040009EC RID: 2540
		private static readonly object EventHeaderForeColor = new object();

		// Token: 0x040009ED RID: 2541
		private static readonly object EventHeaderFont = new object();

		// Token: 0x040009EE RID: 2542
		private static readonly object EventLinkColor = new object();

		// Token: 0x040009EF RID: 2543
		private static readonly object EventLinkHoverColor = new object();

		// Token: 0x040009F0 RID: 2544
		private static readonly object EventPreferredColumnWidth = new object();

		// Token: 0x040009F1 RID: 2545
		private static readonly object EventPreferredRowHeight = new object();

		// Token: 0x040009F2 RID: 2546
		private static readonly object EventColumnHeadersVisible = new object();

		// Token: 0x040009F3 RID: 2547
		private static readonly object EventRowHeaderWidth = new object();

		// Token: 0x040009F4 RID: 2548
		private static readonly object EventSelectionBackColor = new object();

		// Token: 0x040009F5 RID: 2549
		private static readonly object EventSelectionForeColor = new object();

		// Token: 0x040009F6 RID: 2550
		private static readonly object EventMappingName = new object();

		// Token: 0x040009F7 RID: 2551
		private static readonly object EventAlternatingBackColor = new object();

		// Token: 0x040009F8 RID: 2552
		private static readonly object EventBackColor = new object();

		// Token: 0x040009F9 RID: 2553
		private static readonly object EventForeColor = new object();

		// Token: 0x040009FA RID: 2554
		private static readonly object EventReadOnly = new object();

		// Token: 0x040009FB RID: 2555
		private static readonly object EventRowHeadersVisible = new object();

		// Token: 0x040009FC RID: 2556
		private const bool defaultAllowSorting = true;

		// Token: 0x040009FD RID: 2557
		private const DataGridLineStyle defaultGridLineStyle = DataGridLineStyle.Solid;

		// Token: 0x040009FE RID: 2558
		private const int defaultPreferredColumnWidth = 75;

		// Token: 0x040009FF RID: 2559
		private const int defaultRowHeaderWidth = 35;

		// Token: 0x04000A00 RID: 2560
		internal static readonly Font defaultFont = Control.DefaultFont;

		// Token: 0x04000A01 RID: 2561
		internal static readonly int defaultFontHeight = DataGridTableStyle.defaultFont.Height;

		// Token: 0x04000A02 RID: 2562
		private bool allowSorting = true;

		// Token: 0x04000A03 RID: 2563
		private SolidBrush alternatingBackBrush = DataGridTableStyle.DefaultAlternatingBackBrush;

		// Token: 0x04000A04 RID: 2564
		private SolidBrush backBrush = DataGridTableStyle.DefaultBackBrush;

		// Token: 0x04000A05 RID: 2565
		private SolidBrush foreBrush = DataGridTableStyle.DefaultForeBrush;

		// Token: 0x04000A06 RID: 2566
		private SolidBrush gridLineBrush = DataGridTableStyle.DefaultGridLineBrush;

		// Token: 0x04000A07 RID: 2567
		private DataGridLineStyle gridLineStyle = DataGridLineStyle.Solid;

		// Token: 0x04000A08 RID: 2568
		internal SolidBrush headerBackBrush = DataGridTableStyle.DefaultHeaderBackBrush;

		// Token: 0x04000A09 RID: 2569
		internal Font headerFont;

		// Token: 0x04000A0A RID: 2570
		internal SolidBrush headerForeBrush = DataGridTableStyle.DefaultHeaderForeBrush;

		// Token: 0x04000A0B RID: 2571
		internal Pen headerForePen = DataGridTableStyle.DefaultHeaderForePen;

		// Token: 0x04000A0C RID: 2572
		private SolidBrush linkBrush = DataGridTableStyle.DefaultLinkBrush;

		// Token: 0x04000A0D RID: 2573
		internal int preferredColumnWidth = 75;

		// Token: 0x04000A0E RID: 2574
		private int prefferedRowHeight = DataGridTableStyle.defaultFontHeight + 3;

		// Token: 0x04000A0F RID: 2575
		private SolidBrush selectionBackBrush = DataGridTableStyle.DefaultSelectionBackBrush;

		// Token: 0x04000A10 RID: 2576
		private SolidBrush selectionForeBrush = DataGridTableStyle.DefaultSelectionForeBrush;

		// Token: 0x04000A11 RID: 2577
		private int rowHeaderWidth = 35;

		// Token: 0x04000A12 RID: 2578
		private bool rowHeadersVisible = true;

		// Token: 0x04000A13 RID: 2579
		private bool columnHeadersVisible = true;

		// Token: 0x04000A14 RID: 2580
		public static readonly DataGridTableStyle DefaultTableStyle = new DataGridTableStyle(true);
	}
}
