using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000590 RID: 1424
	public class WebPartDescription
	{
		// Token: 0x060047EF RID: 18415 RVA: 0x000031C1 File Offset: 0x000013C1
		private WebPartDescription()
		{
		}

		// Token: 0x060047F0 RID: 18416 RVA: 0x000EC8AC File Offset: 0x000EAAAC
		public WebPartDescription(string id, string title, string description, string imageUrl)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			if (string.IsNullOrEmpty(title))
			{
				throw new ArgumentNullException("title");
			}
			this._id = id;
			this._title = title;
			this._description = ((description != null) ? description : string.Empty);
			this._imageUrl = ((imageUrl != null) ? imageUrl : string.Empty);
		}

		// Token: 0x060047F1 RID: 18417 RVA: 0x000EC918 File Offset: 0x000EAB18
		public WebPartDescription(WebPart part)
		{
			string id = part.ID;
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException(SR.GetString("WebPartManager_NoWebPartID"), "part");
			}
			this._id = id;
			string displayTitle = part.DisplayTitle;
			this._title = ((displayTitle != null) ? displayTitle : string.Empty);
			string description = part.Description;
			this._description = ((description != null) ? description : string.Empty);
			string catalogIconImageUrl = part.CatalogIconImageUrl;
			this._imageUrl = ((catalogIconImageUrl != null) ? catalogIconImageUrl : string.Empty);
			this._part = part;
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x060047F2 RID: 18418 RVA: 0x000EC9A5 File Offset: 0x000EABA5
		public string CatalogIconImageUrl
		{
			get
			{
				return this._imageUrl;
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x060047F3 RID: 18419 RVA: 0x000EC9AD File Offset: 0x000EABAD
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x060047F4 RID: 18420 RVA: 0x000EC9B5 File Offset: 0x000EABB5
		public string ID
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x060047F5 RID: 18421 RVA: 0x000EC9BD File Offset: 0x000EABBD
		public string Title
		{
			get
			{
				return this._title;
			}
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x060047F6 RID: 18422 RVA: 0x000EC9C5 File Offset: 0x000EABC5
		internal WebPart WebPart
		{
			get
			{
				return this._part;
			}
		}

		// Token: 0x04002714 RID: 10004
		private string _id;

		// Token: 0x04002715 RID: 10005
		private string _title;

		// Token: 0x04002716 RID: 10006
		private string _description;

		// Token: 0x04002717 RID: 10007
		private string _imageUrl;

		// Token: 0x04002718 RID: 10008
		private WebPart _part;
	}
}
