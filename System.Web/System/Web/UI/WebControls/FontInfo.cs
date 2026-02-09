using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F7 RID: 1015
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public sealed class FontInfo
	{
		// Token: 0x060030E5 RID: 12517 RVA: 0x0009F10E File Offset: 0x0009D30E
		internal FontInfo(Style owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x0009F11D File Offset: 0x0009D31D
		// (set) Token: 0x060030E7 RID: 12519 RVA: 0x0009F14D File Offset: 0x0009D34D
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Bold")]
		[NotifyParentProperty(true)]
		public bool Bold
		{
			get
			{
				return this.owner.IsSet(2048) && (bool)this.owner.ViewState["Font_Bold"];
			}
			set
			{
				this.owner.ViewState["Font_Bold"] = value;
				this.owner.SetBit(2048);
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x0009F17A File Offset: 0x0009D37A
		// (set) Token: 0x060030E9 RID: 12521 RVA: 0x0009F1AA File Offset: 0x0009D3AA
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Italic")]
		[NotifyParentProperty(true)]
		public bool Italic
		{
			get
			{
				return this.owner.IsSet(4096) && (bool)this.owner.ViewState["Font_Italic"];
			}
			set
			{
				this.owner.ViewState["Font_Italic"] = value;
				this.owner.SetBit(4096);
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x0009F1D8 File Offset: 0x0009D3D8
		// (set) Token: 0x060030EB RID: 12523 RVA: 0x0009F1F9 File Offset: 0x0009D3F9
		[Editor("System.Drawing.Design.FontNameEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(FontConverter.FontNameConverter))]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("FontInfo_Name")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Name
		{
			get
			{
				string[] names = this.Names;
				if (names.Length != 0)
				{
					return names[0];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					this.Names = null;
					return;
				}
				this.Names = new string[]
				{
					value
				};
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x0009F22C File Offset: 0x0009D42C
		// (set) Token: 0x060030ED RID: 12525 RVA: 0x0009F271 File Offset: 0x0009D471
		[TypeConverter(typeof(FontNamesConverter))]
		[WebCategory("Appearance")]
		[Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("FontInfo_Names")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[NotifyParentProperty(true)]
		public string[] Names
		{
			get
			{
				if (this.owner.IsSet(512))
				{
					string[] array = (string[])this.owner.ViewState["Font_Names"];
					if (array != null)
					{
						return array;
					}
				}
				return new string[0];
			}
			set
			{
				this.owner.ViewState["Font_Names"] = value;
				this.owner.SetBit(512);
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x0009F299 File Offset: 0x0009D499
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x0009F2C9 File Offset: 0x0009D4C9
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Overline")]
		[NotifyParentProperty(true)]
		public bool Overline
		{
			get
			{
				return this.owner.IsSet(16384) && (bool)this.owner.ViewState["Font_Overline"];
			}
			set
			{
				this.owner.ViewState["Font_Overline"] = value;
				this.owner.SetBit(16384);
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x0009F2F6 File Offset: 0x0009D4F6
		internal Style Owner
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x0009F2FE File Offset: 0x0009D4FE
		// (set) Token: 0x060030F2 RID: 12530 RVA: 0x0009F334 File Offset: 0x0009D534
		[WebCategory("Appearance")]
		[DefaultValue(typeof(FontUnit), "")]
		[WebSysDescription("FontInfo_Size")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		public FontUnit Size
		{
			get
			{
				if (this.owner.IsSet(1024))
				{
					return (FontUnit)this.owner.ViewState["Font_Size"];
				}
				return FontUnit.Empty;
			}
			set
			{
				if (value.Type == FontSize.AsUnit && value.Unit.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.owner.ViewState["Font_Size"] = value;
				this.owner.SetBit(1024);
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060030F3 RID: 12531 RVA: 0x0009F39B File Offset: 0x0009D59B
		// (set) Token: 0x060030F4 RID: 12532 RVA: 0x0009F3CB File Offset: 0x0009D5CB
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Strikeout")]
		[NotifyParentProperty(true)]
		public bool Strikeout
		{
			get
			{
				return this.owner.IsSet(32768) && (bool)this.owner.ViewState["Font_Strikeout"];
			}
			set
			{
				this.owner.ViewState["Font_Strikeout"] = value;
				this.owner.SetBit(32768);
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060030F5 RID: 12533 RVA: 0x0009F3F8 File Offset: 0x0009D5F8
		// (set) Token: 0x060030F6 RID: 12534 RVA: 0x0009F428 File Offset: 0x0009D628
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Underline")]
		[NotifyParentProperty(true)]
		public bool Underline
		{
			get
			{
				return this.owner.IsSet(8192) && (bool)this.owner.ViewState["Font_Underline"];
			}
			set
			{
				this.owner.ViewState["Font_Underline"] = value;
				this.owner.SetBit(8192);
			}
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0009F458 File Offset: 0x0009D658
		public void ClearDefaults()
		{
			if (this.Names.Length == 0)
			{
				this.owner.ViewState.Remove("Font_Names");
				this.owner.ClearBit(512);
			}
			if (this.Size == FontUnit.Empty)
			{
				this.owner.ViewState.Remove("Font_Size");
				this.owner.ClearBit(1024);
			}
			if (!this.Bold)
			{
				this.ResetBold();
			}
			if (!this.Italic)
			{
				this.ResetItalic();
			}
			if (!this.Underline)
			{
				this.ResetUnderline();
			}
			if (!this.Overline)
			{
				this.ResetOverline();
			}
			if (!this.Strikeout)
			{
				this.ResetStrikeout();
			}
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x0009F510 File Offset: 0x0009D710
		public void CopyFrom(FontInfo f)
		{
			if (f != null)
			{
				Style style = f.Owner;
				if (style.RegisteredCssClass.Length != 0)
				{
					if (style.IsSet(512))
					{
						this.ResetNames();
					}
					if (style.IsSet(1024) && f.Size != FontUnit.Empty)
					{
						this.ResetFontSize();
					}
					if (style.IsSet(2048))
					{
						this.ResetBold();
					}
					if (style.IsSet(4096))
					{
						this.ResetItalic();
					}
					if (style.IsSet(16384))
					{
						this.ResetOverline();
					}
					if (style.IsSet(32768))
					{
						this.ResetStrikeout();
					}
					if (style.IsSet(8192))
					{
						this.ResetUnderline();
						return;
					}
				}
				else
				{
					if (style.IsSet(512))
					{
						this.Names = f.Names;
					}
					if (style.IsSet(1024) && f.Size != FontUnit.Empty)
					{
						this.Size = f.Size;
					}
					if (style.IsSet(2048))
					{
						this.Bold = f.Bold;
					}
					if (style.IsSet(4096))
					{
						this.Italic = f.Italic;
					}
					if (style.IsSet(16384))
					{
						this.Overline = f.Overline;
					}
					if (style.IsSet(32768))
					{
						this.Strikeout = f.Strikeout;
					}
					if (style.IsSet(8192))
					{
						this.Underline = f.Underline;
					}
				}
			}
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x0009F698 File Offset: 0x0009D898
		public void MergeWith(FontInfo f)
		{
			if (f != null)
			{
				Style style = f.Owner;
				if (style.RegisteredCssClass.Length == 0)
				{
					if (style.IsSet(512) && !this.owner.IsSet(512))
					{
						this.Names = f.Names;
					}
					if (style.IsSet(1024) && (!this.owner.IsSet(1024) || this.Size == FontUnit.Empty))
					{
						this.Size = f.Size;
					}
					if (style.IsSet(2048) && !this.owner.IsSet(2048))
					{
						this.Bold = f.Bold;
					}
					if (style.IsSet(4096) && !this.owner.IsSet(4096))
					{
						this.Italic = f.Italic;
					}
					if (style.IsSet(16384) && !this.owner.IsSet(16384))
					{
						this.Overline = f.Overline;
					}
					if (style.IsSet(32768) && !this.owner.IsSet(32768))
					{
						this.Strikeout = f.Strikeout;
					}
					if (style.IsSet(8192) && !this.owner.IsSet(8192))
					{
						this.Underline = f.Underline;
					}
				}
			}
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x0009F804 File Offset: 0x0009DA04
		internal void Reset()
		{
			if (this.owner.IsSet(512))
			{
				this.ResetNames();
			}
			if (this.owner.IsSet(1024))
			{
				this.ResetFontSize();
			}
			if (this.owner.IsSet(2048))
			{
				this.ResetBold();
			}
			if (this.owner.IsSet(4096))
			{
				this.ResetItalic();
			}
			if (this.owner.IsSet(8192))
			{
				this.ResetUnderline();
			}
			if (this.owner.IsSet(16384))
			{
				this.ResetOverline();
			}
			if (this.owner.IsSet(32768))
			{
				this.ResetStrikeout();
			}
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x0009F8B9 File Offset: 0x0009DAB9
		private void ResetBold()
		{
			this.owner.ViewState.Remove("Font_Bold");
			this.owner.ClearBit(2048);
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x0009F8E0 File Offset: 0x0009DAE0
		private void ResetNames()
		{
			this.owner.ViewState.Remove("Font_Names");
			this.owner.ClearBit(512);
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x0009F907 File Offset: 0x0009DB07
		private void ResetFontSize()
		{
			this.owner.ViewState.Remove("Font_Size");
			this.owner.ClearBit(1024);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0009F92E File Offset: 0x0009DB2E
		private void ResetItalic()
		{
			this.owner.ViewState.Remove("Font_Italic");
			this.owner.ClearBit(4096);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x0009F955 File Offset: 0x0009DB55
		private void ResetOverline()
		{
			this.owner.ViewState.Remove("Font_Overline");
			this.owner.ClearBit(16384);
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x0009F97C File Offset: 0x0009DB7C
		private void ResetStrikeout()
		{
			this.owner.ViewState.Remove("Font_Strikeout");
			this.owner.ClearBit(32768);
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x0009F9A3 File Offset: 0x0009DBA3
		private void ResetUnderline()
		{
			this.owner.ViewState.Remove("Font_Underline");
			this.owner.ClearBit(8192);
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x0009F9CA File Offset: 0x0009DBCA
		private bool ShouldSerializeBold()
		{
			return this.owner.IsSet(2048);
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x0009F9DC File Offset: 0x0009DBDC
		private bool ShouldSerializeItalic()
		{
			return this.owner.IsSet(4096);
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0009F9EE File Offset: 0x0009DBEE
		private bool ShouldSerializeOverline()
		{
			return this.owner.IsSet(16384);
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x0009FA00 File Offset: 0x0009DC00
		private bool ShouldSerializeStrikeout()
		{
			return this.owner.IsSet(32768);
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x0009FA12 File Offset: 0x0009DC12
		private bool ShouldSerializeUnderline()
		{
			return this.owner.IsSet(8192);
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x0009FA24 File Offset: 0x0009DC24
		public bool ShouldSerializeNames()
		{
			string[] names = this.Names;
			return names.Length != 0;
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x0009FA40 File Offset: 0x0009DC40
		public override string ToString()
		{
			string text = this.Size.ToString(CultureInfo.InvariantCulture);
			string text2 = this.Name;
			if (text.Length != 0)
			{
				if (text2.Length != 0)
				{
					text2 = text2 + ", " + text;
				}
				else
				{
					text2 = text;
				}
			}
			return text2;
		}

		// Token: 0x0400209F RID: 8351
		private Style owner;
	}
}
