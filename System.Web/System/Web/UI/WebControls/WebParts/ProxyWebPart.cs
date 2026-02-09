using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000564 RID: 1380
	[ToolboxItem(false)]
	public abstract class ProxyWebPart : WebPart
	{
		// Token: 0x06004610 RID: 17936 RVA: 0x000E70B4 File Offset: 0x000E52B4
		protected ProxyWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			GenericWebPart genericWebPart = webPart as GenericWebPart;
			if (genericWebPart != null)
			{
				Control childControl = genericWebPart.ChildControl;
				if (childControl == null)
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[]
					{
						"ChildControl"
					}), "webPart");
				}
				this._originalID = childControl.ID;
				if (string.IsNullOrEmpty(this._originalID))
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNullOrEmptyString", new object[]
					{
						"ChildControl.ID"
					}), "webPart");
				}
				UserControl userControl = childControl as UserControl;
				Type type;
				if (userControl != null)
				{
					type = typeof(UserControl);
					this._originalPath = userControl.AppRelativeVirtualPath;
				}
				else
				{
					type = childControl.GetType();
				}
				this._originalTypeName = WebPartUtil.SerializeType(type);
				this._genericWebPartID = genericWebPart.ID;
				if (string.IsNullOrEmpty(this._genericWebPartID))
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNullOrEmptyString", new object[]
					{
						"ID"
					}), "webPart");
				}
				this.ID = this._genericWebPartID;
				return;
			}
			else
			{
				this._originalID = webPart.ID;
				if (string.IsNullOrEmpty(this._originalID))
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNullOrEmptyString", new object[]
					{
						"ID"
					}), "webPart");
				}
				this._originalTypeName = WebPartUtil.SerializeType(webPart.GetType());
				this.ID = this._originalID;
				return;
			}
		}

		// Token: 0x06004611 RID: 17937 RVA: 0x000E7224 File Offset: 0x000E5424
		protected ProxyWebPart(string originalID, string originalTypeName, string originalPath, string genericWebPartID)
		{
			if (string.IsNullOrEmpty(originalID))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("originalID");
			}
			if (string.IsNullOrEmpty(originalTypeName))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("originalTypeName");
			}
			if (!string.IsNullOrEmpty(originalPath) && string.IsNullOrEmpty(genericWebPartID))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("genericWebPartID");
			}
			this._originalID = originalID;
			this._originalTypeName = originalTypeName;
			this._originalPath = originalPath;
			this._genericWebPartID = genericWebPartID;
			if (!string.IsNullOrEmpty(genericWebPartID))
			{
				this.ID = this._genericWebPartID;
				return;
			}
			this.ID = this._originalID;
		}

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06004612 RID: 17938 RVA: 0x000E72B8 File Offset: 0x000E54B8
		public string GenericWebPartID
		{
			get
			{
				if (this._genericWebPartID == null)
				{
					return string.Empty;
				}
				return this._genericWebPartID;
			}
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06004613 RID: 17939 RVA: 0x000696D8 File Offset: 0x000678D8
		// (set) Token: 0x06004614 RID: 17940 RVA: 0x000696E0 File Offset: 0x000678E0
		public sealed override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				base.ID = value;
			}
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x06004615 RID: 17941 RVA: 0x000E72CE File Offset: 0x000E54CE
		public string OriginalID
		{
			get
			{
				if (this._originalID == null)
				{
					return string.Empty;
				}
				return this._originalID;
			}
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x06004616 RID: 17942 RVA: 0x000E72E4 File Offset: 0x000E54E4
		public string OriginalTypeName
		{
			get
			{
				if (this._originalTypeName == null)
				{
					return string.Empty;
				}
				return this._originalTypeName;
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x000E72FA File Offset: 0x000E54FA
		public string OriginalPath
		{
			get
			{
				if (this._originalPath == null)
				{
					return string.Empty;
				}
				return this._originalPath;
			}
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal override void LoadControlState(object savedState)
		{
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x00003A85 File Offset: 0x00001C85
		protected override void LoadViewState(object savedState)
		{
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x000E7310 File Offset: 0x000E5510
		protected internal override object SaveControlState()
		{
			base.SaveControlState();
			return null;
		}

		// Token: 0x0600461B RID: 17947 RVA: 0x000E731A File Offset: 0x000E551A
		protected override object SaveViewState()
		{
			base.SaveViewState();
			return null;
		}

		// Token: 0x0400268C RID: 9868
		private string _originalID;

		// Token: 0x0400268D RID: 9869
		private string _originalTypeName;

		// Token: 0x0400268E RID: 9870
		private string _originalPath;

		// Token: 0x0400268F RID: 9871
		private string _genericWebPartID;
	}
}
