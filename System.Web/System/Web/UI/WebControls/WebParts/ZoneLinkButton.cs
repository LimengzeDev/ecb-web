using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005BC RID: 1468
	[SupportsEventValidation]
	internal sealed class ZoneLinkButton : LinkButton
	{
		// Token: 0x06004A93 RID: 19091 RVA: 0x000F7D54 File Offset: 0x000F5F54
		public ZoneLinkButton(WebZone owner, string eventArgument)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._eventArgument = eventArgument;
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06004A94 RID: 19092 RVA: 0x000F7D78 File Offset: 0x000F5F78
		// (set) Token: 0x06004A95 RID: 19093 RVA: 0x000F7D8E File Offset: 0x000F5F8E
		public string ImageUrl
		{
			get
			{
				if (this._imageUrl == null)
				{
					return string.Empty;
				}
				return this._imageUrl;
			}
			set
			{
				this._imageUrl = value;
			}
		}

		// Token: 0x06004A96 RID: 19094 RVA: 0x000F7D98 File Offset: 0x000F5F98
		protected override PostBackOptions GetPostBackOptions()
		{
			if (!string.IsNullOrEmpty(this._eventArgument) && this._owner.Page != null)
			{
				return new PostBackOptions(this._owner, this._eventArgument)
				{
					RequiresJavaScriptProtocol = true
				};
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x06004A97 RID: 19095 RVA: 0x000F7DE0 File Offset: 0x000F5FE0
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string imageUrl = this.ImageUrl;
			if (!string.IsNullOrEmpty(imageUrl))
			{
				Image image = new Image();
				image.ImageUrl = base.ResolveClientUrl(imageUrl);
				string toolTip = this.ToolTip;
				if (!string.IsNullOrEmpty(toolTip))
				{
					image.ToolTip = toolTip;
				}
				string text = this.Text;
				if (!string.IsNullOrEmpty(text))
				{
					image.AlternateText = text;
				}
				image.Page = this.Page;
				image.RenderControl(writer);
				return;
			}
			base.RenderContents(writer);
		}

		// Token: 0x04002815 RID: 10261
		private WebZone _owner;

		// Token: 0x04002816 RID: 10262
		private string _eventArgument;

		// Token: 0x04002817 RID: 10263
		private string _imageUrl;
	}
}
