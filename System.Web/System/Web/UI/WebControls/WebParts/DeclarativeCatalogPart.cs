using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000536 RID: 1334
	[Designer("System.Web.UI.Design.WebControls.WebParts.DeclarativeCatalogPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class DeclarativeCatalogPart : CatalogPart
	{
		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x060043F9 RID: 17401 RVA: 0x000E1A00 File Offset: 0x000DFC00
		// (set) Token: 0x060043FA RID: 17402 RVA: 0x000D9D7E File Offset: 0x000D7F7E
		[WebSysDefaultValue("DeclarativeCatalogPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("DeclarativeCatalogPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x060043FB RID: 17403 RVA: 0x000E1A32 File Offset: 0x000DFC32
		// (set) Token: 0x060043FC RID: 17404 RVA: 0x000E1A48 File Offset: 0x000DFC48
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UserControlFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty]
		[WebCategory("Behavior")]
		[WebSysDescription("DeclarativeCatlaogPart_WebPartsListUserControlPath")]
		public string WebPartsListUserControlPath
		{
			get
			{
				if (this._webPartsListUserControlPath == null)
				{
					return string.Empty;
				}
				return this._webPartsListUserControlPath;
			}
			set
			{
				this._webPartsListUserControlPath = value;
				this._descriptions = null;
			}
		}

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x060043FD RID: 17405 RVA: 0x000E1A58 File Offset: 0x000DFC58
		// (set) Token: 0x060043FE RID: 17406 RVA: 0x000E1A60 File Offset: 0x000DFC60
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DeclarativeCatalogPart))]
		public ITemplate WebPartsTemplate
		{
			get
			{
				return this._webPartsTemplate;
			}
			set
			{
				this._webPartsTemplate = value;
				this._descriptions = null;
			}
		}

		// Token: 0x060043FF RID: 17407 RVA: 0x000E1A70 File Offset: 0x000DFC70
		private void AddControlToDescriptions(Control control, ArrayList descriptions)
		{
			WebPart webPart = control as WebPart;
			if (webPart == null && !(control is LiteralControl))
			{
				if (base.WebPartManager != null)
				{
					webPart = base.WebPartManager.CreateWebPart(control);
				}
				else
				{
					webPart = WebPartManager.CreateWebPartStatic(control);
				}
			}
			if (webPart != null && (base.WebPartManager == null || base.WebPartManager.IsAuthorized(webPart)))
			{
				WebPartDescription value = new WebPartDescription(webPart);
				descriptions.Add(value);
			}
		}

		// Token: 0x06004400 RID: 17408 RVA: 0x000E1AD5 File Offset: 0x000DFCD5
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (this._descriptions == null)
			{
				this.LoadAvailableWebParts();
			}
			return this._descriptions;
		}

		// Token: 0x06004401 RID: 17409 RVA: 0x000E1AEC File Offset: 0x000DFCEC
		public override WebPart GetWebPart(WebPartDescription description)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			WebPartDescriptionCollection availableWebPartDescriptions = this.GetAvailableWebPartDescriptions();
			if (!availableWebPartDescriptions.Contains(description))
			{
				throw new ArgumentException(SR.GetString("CatalogPart_UnknownDescription"), "description");
			}
			return description.WebPart;
		}

		// Token: 0x06004402 RID: 17410 RVA: 0x000E1B34 File Offset: 0x000DFD34
		private void LoadAvailableWebParts()
		{
			ArrayList arrayList = new ArrayList();
			if (this.WebPartsTemplate != null)
			{
				Control control = new NonParentingControl();
				this.WebPartsTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					Control[] array = new Control[control.Controls.Count];
					control.Controls.CopyTo(array, 0);
					foreach (Control control2 in array)
					{
						this.AddControlToDescriptions(control2, arrayList);
					}
				}
			}
			string webPartsListUserControlPath = this.WebPartsListUserControlPath;
			if (!string.IsNullOrEmpty(webPartsListUserControlPath) && !base.DesignMode)
			{
				Control control3 = this.Page.LoadControl(webPartsListUserControlPath);
				if (control3 != null && control3.HasControls())
				{
					Control[] array3 = new Control[control3.Controls.Count];
					control3.Controls.CopyTo(array3, 0);
					foreach (Control control4 in array3)
					{
						this.AddControlToDescriptions(control4, arrayList);
					}
				}
			}
			this._descriptions = new WebPartDescriptionCollection(arrayList);
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal override void Render(HtmlTextWriter writer)
		{
		}

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06004404 RID: 17412 RVA: 0x000E1C34 File Offset: 0x000DFE34
		// (set) Token: 0x06004405 RID: 17413 RVA: 0x000E1C3C File Offset: 0x000DFE3C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string AccessKey
		{
			get
			{
				return base.AccessKey;
			}
			set
			{
				base.AccessKey = value;
			}
		}

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06004406 RID: 17414 RVA: 0x000E1C45 File Offset: 0x000DFE45
		// (set) Token: 0x06004407 RID: 17415 RVA: 0x000E1C4D File Offset: 0x000DFE4D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x06004408 RID: 17416 RVA: 0x000E1C56 File Offset: 0x000DFE56
		// (set) Token: 0x06004409 RID: 17417 RVA: 0x000E1C5E File Offset: 0x000DFE5E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string BackImageUrl
		{
			get
			{
				return base.BackImageUrl;
			}
			set
			{
				base.BackImageUrl = value;
			}
		}

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x0600440A RID: 17418 RVA: 0x0009E608 File Offset: 0x0009C808
		// (set) Token: 0x0600440B RID: 17419 RVA: 0x0009E610 File Offset: 0x0009C810
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x0600440C RID: 17420 RVA: 0x0009E619 File Offset: 0x0009C819
		// (set) Token: 0x0600440D RID: 17421 RVA: 0x0009E621 File Offset: 0x0009C821
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x0600440E RID: 17422 RVA: 0x0009E62A File Offset: 0x0009C82A
		// (set) Token: 0x0600440F RID: 17423 RVA: 0x0009E632 File Offset: 0x0009C832
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06004410 RID: 17424 RVA: 0x000E1C67 File Offset: 0x000DFE67
		// (set) Token: 0x06004411 RID: 17425 RVA: 0x000E1C6F File Offset: 0x000DFE6F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[CssClassProperty]
		public override string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				base.CssClass = value;
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06004412 RID: 17426 RVA: 0x000D9D06 File Offset: 0x000D7F06
		// (set) Token: 0x06004413 RID: 17427 RVA: 0x000D9D0E File Offset: 0x000D7F0E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x000E1C78 File Offset: 0x000DFE78
		// (set) Token: 0x06004415 RID: 17429 RVA: 0x000E1C80 File Offset: 0x000DFE80
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override ContentDirection Direction
		{
			get
			{
				return base.Direction;
			}
			set
			{
				base.Direction = value;
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06004416 RID: 17430 RVA: 0x00085D8D File Offset: 0x00083F8D
		// (set) Token: 0x06004417 RID: 17431 RVA: 0x000AAD88 File Offset: 0x000A8F88
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06004418 RID: 17432 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06004419 RID: 17433 RVA: 0x00060F57 File Offset: 0x0005F157
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x00083295 File Offset: 0x00081495
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x0600441B RID: 17435 RVA: 0x00085CB4 File Offset: 0x00083EB4
		// (set) Token: 0x0600441C RID: 17436 RVA: 0x000E1C89 File Offset: 0x000DFE89
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x0600441D RID: 17437 RVA: 0x000E1C92 File Offset: 0x000DFE92
		// (set) Token: 0x0600441E RID: 17438 RVA: 0x000E1C9A File Offset: 0x000DFE9A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string GroupingText
		{
			get
			{
				return base.GroupingText;
			}
			set
			{
				base.GroupingText = value;
			}
		}

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x0600441F RID: 17439 RVA: 0x000E1CA3 File Offset: 0x000DFEA3
		// (set) Token: 0x06004420 RID: 17440 RVA: 0x000E1CAB File Offset: 0x000DFEAB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Unit Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06004421 RID: 17441 RVA: 0x000E1CB4 File Offset: 0x000DFEB4
		// (set) Token: 0x06004422 RID: 17442 RVA: 0x000E1CBC File Offset: 0x000DFEBC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override HorizontalAlign HorizontalAlign
		{
			get
			{
				return base.HorizontalAlign;
			}
			set
			{
				base.HorizontalAlign = value;
			}
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06004423 RID: 17443 RVA: 0x000E1CC5 File Offset: 0x000DFEC5
		// (set) Token: 0x06004424 RID: 17444 RVA: 0x000E1CCD File Offset: 0x000DFECD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override ScrollBars ScrollBars
		{
			get
			{
				return base.ScrollBars;
			}
			set
			{
				base.ScrollBars = value;
			}
		}

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06004425 RID: 17445 RVA: 0x00028862 File Offset: 0x00026A62
		// (set) Token: 0x06004426 RID: 17446 RVA: 0x00060F57 File Offset: 0x0005F157
		[Browsable(false)]
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string SkinID
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06004427 RID: 17447 RVA: 0x000E1CD6 File Offset: 0x000DFED6
		// (set) Token: 0x06004428 RID: 17448 RVA: 0x000E1CDE File Offset: 0x000DFEDE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override short TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06004429 RID: 17449 RVA: 0x000E1CE7 File Offset: 0x000DFEE7
		// (set) Token: 0x0600442A RID: 17450 RVA: 0x000E1CEF File Offset: 0x000DFEEF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string ToolTip
		{
			get
			{
				return base.ToolTip;
			}
			set
			{
				base.ToolTip = value;
			}
		}

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x0600442B RID: 17451 RVA: 0x00069729 File Offset: 0x00067929
		// (set) Token: 0x0600442C RID: 17452 RVA: 0x00069731 File Offset: 0x00067931
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x0600442D RID: 17453 RVA: 0x000E1CF8 File Offset: 0x000DFEF8
		// (set) Token: 0x0600442E RID: 17454 RVA: 0x000E1D00 File Offset: 0x000DFF00
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Unit Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600442F RID: 17455 RVA: 0x000E1D09 File Offset: 0x000DFF09
		// (set) Token: 0x06004430 RID: 17456 RVA: 0x000E1D11 File Offset: 0x000DFF11
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool Wrap
		{
			get
			{
				return base.Wrap;
			}
			set
			{
				base.Wrap = value;
			}
		}

		// Token: 0x0400261A RID: 9754
		private ITemplate _webPartsTemplate;

		// Token: 0x0400261B RID: 9755
		private WebPartDescriptionCollection _descriptions;

		// Token: 0x0400261C RID: 9756
		private string _webPartsListUserControlPath;
	}
}
