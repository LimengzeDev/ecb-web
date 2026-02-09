using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000440 RID: 1088
	[DefaultProperty("ImageUrl")]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Image : WebControl
	{
		// Token: 0x06003496 RID: 13462 RVA: 0x000AACFC File Offset: 0x000A8EFC
		public Image() : base(HtmlTextWriterTag.Img)
		{
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x000AAD08 File Offset: 0x000A8F08
		// (set) Token: 0x06003498 RID: 13464 RVA: 0x000AAD35 File Offset: 0x000A8F35
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Image_AlternateText")]
		public virtual string AlternateText
		{
			get
			{
				string text = (string)this.ViewState["AlternateText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AlternateText"] = value;
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x000AAD48 File Offset: 0x000A8F48
		// (set) Token: 0x0600349A RID: 13466 RVA: 0x000AAD75 File Offset: 0x000A8F75
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Accessibility")]
		[WebSysDescription("Image_DescriptionUrl")]
		public virtual string DescriptionUrl
		{
			get
			{
				string text = (string)this.ViewState["DescriptionUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DescriptionUrl"] = value;
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x00083295 File Offset: 0x00081495
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x00085D8D File Offset: 0x00083F8D
		// (set) Token: 0x0600349D RID: 13469 RVA: 0x000AAD88 File Offset: 0x000A8F88
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x0600349E RID: 13470 RVA: 0x000AAD94 File Offset: 0x000A8F94
		// (set) Token: 0x0600349F RID: 13471 RVA: 0x000AADBD File Offset: 0x000A8FBD
		[DefaultValue(false)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Image_GenerateEmptyAlternateText")]
		public virtual bool GenerateEmptyAlternateText
		{
			get
			{
				object obj = this.ViewState["GenerateEmptyAlternateText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["GenerateEmptyAlternateText"] = value;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x000AADD8 File Offset: 0x000A8FD8
		// (set) Token: 0x060034A1 RID: 13473 RVA: 0x000AAE01 File Offset: 0x000A9001
		[WebCategory("Layout")]
		[DefaultValue(ImageAlign.NotSet)]
		[WebSysDescription("Image_ImageAlign")]
		public virtual ImageAlign ImageAlign
		{
			get
			{
				object obj = this.ViewState["ImageAlign"];
				if (obj != null)
				{
					return (ImageAlign)obj;
				}
				return ImageAlign.NotSet;
			}
			set
			{
				if (value < ImageAlign.NotSet || value > ImageAlign.TextTop)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ImageAlign"] = value;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x060034A2 RID: 13474 RVA: 0x000AAE30 File Offset: 0x000A9030
		// (set) Token: 0x060034A3 RID: 13475 RVA: 0x000A9B4D File Offset: 0x000A7D4D
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("Image_ImageUrl")]
		public virtual string ImageUrl
		{
			get
			{
				string text = (string)this.ViewState["ImageUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x060034A4 RID: 13476 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x060034A5 RID: 13477 RVA: 0x000AAE5D File Offset: 0x000A905D
		// (set) Token: 0x060034A6 RID: 13478 RVA: 0x000AAE65 File Offset: 0x000A9065
		internal bool UrlResolved
		{
			get
			{
				return this._urlResolved;
			}
			set
			{
				this._urlResolved = value;
			}
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x000AAE70 File Offset: 0x000A9070
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string text = this.ImageUrl;
			if (!this.UrlResolved)
			{
				text = base.ResolveClientUrl(text);
			}
			if (this.RenderingCompatibility >= VersionUtil.Framework45)
			{
				if (!string.IsNullOrEmpty(text) || base.DesignMode)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, text);
				}
			}
			else if (text.Length > 0 || !base.EnableLegacyRendering)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Src, text);
			}
			text = this.DescriptionUrl;
			if (text.Length != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Longdesc, base.ResolveClientUrl(text));
			}
			text = this.AlternateText;
			if (text.Length > 0 || this.GenerateEmptyAlternateText)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, text);
			}
			ImageAlign imageAlign = this.ImageAlign;
			if (imageAlign != ImageAlign.NotSet)
			{
				string value;
				switch (imageAlign)
				{
				case ImageAlign.Left:
					value = "left";
					break;
				case ImageAlign.Right:
					value = "right";
					break;
				case ImageAlign.Baseline:
					value = "baseline";
					break;
				case ImageAlign.Top:
					value = "top";
					break;
				case ImageAlign.Middle:
					value = "middle";
					break;
				case ImageAlign.Bottom:
					value = "bottom";
					break;
				case ImageAlign.AbsBottom:
					value = "absbottom";
					break;
				case ImageAlign.AbsMiddle:
					value = "absmiddle";
					break;
				default:
					value = "texttop";
					break;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Align, value);
			}
			if (this.BorderWidth.IsEmpty && this.RenderingCompatibility < VersionUtil.Framework40)
			{
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
					return;
				}
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			}
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
		}

		// Token: 0x0400219B RID: 8603
		private bool _urlResolved;
	}
}
