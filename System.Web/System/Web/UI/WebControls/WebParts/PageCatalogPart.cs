using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200054E RID: 1358
	[Designer("System.Web.UI.Design.WebControls.WebParts.PageCatalogPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class PageCatalogPart : CatalogPart
	{
		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06004504 RID: 17668 RVA: 0x000E4638 File Offset: 0x000E2838
		// (set) Token: 0x06004505 RID: 17669 RVA: 0x000D9D7E File Offset: 0x000D7F7E
		[WebSysDefaultValue("PageCatalogPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("PageCatalogPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x000E466C File Offset: 0x000E286C
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (base.DesignMode)
			{
				return PageCatalogPart.DesignModeAvailableWebParts;
			}
			if (this._availableWebPartDescriptions == null)
			{
				WebPartCollection webPartCollection;
				if (base.WebPartManager != null)
				{
					WebPartCollection closedWebParts = this.GetClosedWebParts();
					if (closedWebParts != null)
					{
						webPartCollection = closedWebParts;
					}
					else
					{
						webPartCollection = new WebPartCollection();
					}
				}
				else
				{
					webPartCollection = new WebPartCollection();
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in webPartCollection)
				{
					WebPart webPart = (WebPart)obj;
					if (!(webPart is UnauthorizedWebPart))
					{
						WebPartDescription value = new WebPartDescription(webPart);
						arrayList.Add(value);
					}
				}
				this._availableWebPartDescriptions = new WebPartDescriptionCollection(arrayList);
			}
			return this._availableWebPartDescriptions;
		}

		// Token: 0x06004507 RID: 17671 RVA: 0x000E4730 File Offset: 0x000E2930
		private WebPartCollection GetClosedWebParts()
		{
			ArrayList arrayList = new ArrayList();
			WebPartCollection webParts = base.WebPartManager.WebParts;
			if (webParts != null)
			{
				foreach (object obj in webParts)
				{
					WebPart webPart = (WebPart)obj;
					if (webPart.IsClosed)
					{
						arrayList.Add(webPart);
					}
				}
			}
			return new WebPartCollection(arrayList);
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x000E47AC File Offset: 0x000E29AC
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

		// Token: 0x06004509 RID: 17673 RVA: 0x000E47F4 File Offset: 0x000E29F4
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (base.WebPartManager != null)
			{
				base.WebPartManager.WebPartAdded += this.OnWebPartsChanged;
				base.WebPartManager.WebPartClosed += this.OnWebPartsChanged;
				base.WebPartManager.WebPartDeleted += this.OnWebPartsChanged;
			}
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x000E4855 File Offset: 0x000E2A55
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._availableWebPartDescriptions = null;
		}

		// Token: 0x0600450B RID: 17675 RVA: 0x000E4865 File Offset: 0x000E2A65
		private void OnWebPartsChanged(object sender, WebPartEventArgs e)
		{
			this._availableWebPartDescriptions = null;
		}

		// Token: 0x0600450C RID: 17676 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal override void Render(HtmlTextWriter writer)
		{
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x0600450D RID: 17677 RVA: 0x000E1C34 File Offset: 0x000DFE34
		// (set) Token: 0x0600450E RID: 17678 RVA: 0x000E1C3C File Offset: 0x000DFE3C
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

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x0600450F RID: 17679 RVA: 0x000E1C45 File Offset: 0x000DFE45
		// (set) Token: 0x06004510 RID: 17680 RVA: 0x000E1C4D File Offset: 0x000DFE4D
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

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06004511 RID: 17681 RVA: 0x000E1C56 File Offset: 0x000DFE56
		// (set) Token: 0x06004512 RID: 17682 RVA: 0x000E1C5E File Offset: 0x000DFE5E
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

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x06004513 RID: 17683 RVA: 0x0009E608 File Offset: 0x0009C808
		// (set) Token: 0x06004514 RID: 17684 RVA: 0x0009E610 File Offset: 0x0009C810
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

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06004515 RID: 17685 RVA: 0x0009E619 File Offset: 0x0009C819
		// (set) Token: 0x06004516 RID: 17686 RVA: 0x0009E621 File Offset: 0x0009C821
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

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06004517 RID: 17687 RVA: 0x0009E62A File Offset: 0x0009C82A
		// (set) Token: 0x06004518 RID: 17688 RVA: 0x0009E632 File Offset: 0x0009C832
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

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06004519 RID: 17689 RVA: 0x000E1C67 File Offset: 0x000DFE67
		// (set) Token: 0x0600451A RID: 17690 RVA: 0x000E1C6F File Offset: 0x000DFE6F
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

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x0600451B RID: 17691 RVA: 0x000D9D06 File Offset: 0x000D7F06
		// (set) Token: 0x0600451C RID: 17692 RVA: 0x000D9D0E File Offset: 0x000D7F0E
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

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x0600451D RID: 17693 RVA: 0x000E1C78 File Offset: 0x000DFE78
		// (set) Token: 0x0600451E RID: 17694 RVA: 0x000E1C80 File Offset: 0x000DFE80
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

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x0600451F RID: 17695 RVA: 0x00085D8D File Offset: 0x00083F8D
		// (set) Token: 0x06004520 RID: 17696 RVA: 0x000AAD88 File Offset: 0x000A8F88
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

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06004522 RID: 17698 RVA: 0x00060F57 File Offset: 0x0005F157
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

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06004523 RID: 17699 RVA: 0x00083295 File Offset: 0x00081495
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

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x00085CB4 File Offset: 0x00083EB4
		// (set) Token: 0x06004525 RID: 17701 RVA: 0x000E1C89 File Offset: 0x000DFE89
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

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06004526 RID: 17702 RVA: 0x000E1C92 File Offset: 0x000DFE92
		// (set) Token: 0x06004527 RID: 17703 RVA: 0x000E1C9A File Offset: 0x000DFE9A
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

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06004528 RID: 17704 RVA: 0x000E1CA3 File Offset: 0x000DFEA3
		// (set) Token: 0x06004529 RID: 17705 RVA: 0x000E1CAB File Offset: 0x000DFEAB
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

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x0600452A RID: 17706 RVA: 0x000E1CB4 File Offset: 0x000DFEB4
		// (set) Token: 0x0600452B RID: 17707 RVA: 0x000E1CBC File Offset: 0x000DFEBC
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

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x0600452C RID: 17708 RVA: 0x000E1CC5 File Offset: 0x000DFEC5
		// (set) Token: 0x0600452D RID: 17709 RVA: 0x000E1CCD File Offset: 0x000DFECD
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

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x0600452E RID: 17710 RVA: 0x00028862 File Offset: 0x00026A62
		// (set) Token: 0x0600452F RID: 17711 RVA: 0x00060F57 File Offset: 0x0005F157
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

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06004530 RID: 17712 RVA: 0x000E1CD6 File Offset: 0x000DFED6
		// (set) Token: 0x06004531 RID: 17713 RVA: 0x000E1CDE File Offset: 0x000DFEDE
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

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06004532 RID: 17714 RVA: 0x000E1CE7 File Offset: 0x000DFEE7
		// (set) Token: 0x06004533 RID: 17715 RVA: 0x000E1CEF File Offset: 0x000DFEEF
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

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06004534 RID: 17716 RVA: 0x00069729 File Offset: 0x00067929
		// (set) Token: 0x06004535 RID: 17717 RVA: 0x00069731 File Offset: 0x00067931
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

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06004536 RID: 17718 RVA: 0x000E1CF8 File Offset: 0x000DFEF8
		// (set) Token: 0x06004537 RID: 17719 RVA: 0x000E1D00 File Offset: 0x000DFF00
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

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06004538 RID: 17720 RVA: 0x000E1D09 File Offset: 0x000DFF09
		// (set) Token: 0x06004539 RID: 17721 RVA: 0x000E1D11 File Offset: 0x000DFF11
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

		// Token: 0x0400264D RID: 9805
		private WebPartDescriptionCollection _availableWebPartDescriptions;

		// Token: 0x0400264E RID: 9806
		private static readonly WebPartDescriptionCollection DesignModeAvailableWebParts = new WebPartDescriptionCollection(new WebPartDescription[]
		{
			new WebPartDescription("webpart1", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[]
			{
				"1"
			}), null, null),
			new WebPartDescription("webpart2", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[]
			{
				"2"
			}), null, null),
			new WebPartDescription("webpart3", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[]
			{
				"3"
			}), null, null)
		});
	}
}
