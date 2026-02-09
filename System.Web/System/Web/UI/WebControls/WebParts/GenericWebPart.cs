using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200053E RID: 1342
	[ToolboxItem(false)]
	public class GenericWebPart : WebPart
	{
		// Token: 0x0600448A RID: 17546 RVA: 0x000E2FB0 File Offset: 0x000E11B0
		protected internal GenericWebPart(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (control is WebPart)
			{
				throw new ArgumentException(SR.GetString("GenericWebPart_CannotWrapWebPart"), "control");
			}
			if (control is BasePartialCachingControl)
			{
				throw new ArgumentException(SR.GetString("GenericWebPart_CannotWrapOutputCachedControl"), "control");
			}
			if (string.IsNullOrEmpty(control.ID))
			{
				throw new ArgumentException(SR.GetString("GenericWebPart_NoID", new object[]
				{
					control.GetType().FullName
				}));
			}
			this.ID = "gwp" + control.ID;
			this._childControl = control;
			this._childIWebPart = (this._childControl as IWebPart);
			this.CopyChildAttributes();
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x0600448B RID: 17547 RVA: 0x000E3070 File Offset: 0x000E1270
		// (set) Token: 0x0600448C RID: 17548 RVA: 0x000E308C File Offset: 0x000E128C
		public override string CatalogIconImageUrl
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.CatalogIconImageUrl;
				}
				return base.CatalogIconImageUrl;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.CatalogIconImageUrl = value;
					return;
				}
				base.CatalogIconImageUrl = value;
			}
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x0600448D RID: 17549 RVA: 0x000E30AA File Offset: 0x000E12AA
		public Control ChildControl
		{
			get
			{
				return this._childControl;
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x0600448E RID: 17550 RVA: 0x000E30B2 File Offset: 0x000E12B2
		// (set) Token: 0x0600448F RID: 17551 RVA: 0x000E30CE File Offset: 0x000E12CE
		public override string Description
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.Description;
				}
				return base.Description;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.Description = value;
					return;
				}
				base.Description = value;
			}
		}

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06004490 RID: 17552 RVA: 0x000E30EC File Offset: 0x000E12EC
		// (set) Token: 0x06004491 RID: 17553 RVA: 0x000E3118 File Offset: 0x000E1318
		public override Unit Height
		{
			get
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					return webControl.Height;
				}
				return base.Height;
			}
			set
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					webControl.Height = value;
					return;
				}
				base.Height = value;
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06004492 RID: 17554 RVA: 0x000696D8 File Offset: 0x000678D8
		// (set) Token: 0x06004493 RID: 17555 RVA: 0x000696E0 File Offset: 0x000678E0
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

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06004494 RID: 17556 RVA: 0x000E3143 File Offset: 0x000E1343
		public override string Subtitle
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.Subtitle;
				}
				if (this._subtitle == null)
				{
					return string.Empty;
				}
				return this._subtitle;
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x06004495 RID: 17557 RVA: 0x000E316D File Offset: 0x000E136D
		// (set) Token: 0x06004496 RID: 17558 RVA: 0x000E3189 File Offset: 0x000E1389
		public override string Title
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.Title;
				}
				return base.Title;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.Title = value;
					return;
				}
				base.Title = value;
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x06004497 RID: 17559 RVA: 0x000E31A7 File Offset: 0x000E13A7
		// (set) Token: 0x06004498 RID: 17560 RVA: 0x000E31C3 File Offset: 0x000E13C3
		public override string TitleIconImageUrl
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.TitleIconImageUrl;
				}
				return base.TitleIconImageUrl;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.TitleIconImageUrl = value;
					return;
				}
				base.TitleIconImageUrl = value;
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x06004499 RID: 17561 RVA: 0x000E31E1 File Offset: 0x000E13E1
		// (set) Token: 0x0600449A RID: 17562 RVA: 0x000E31FD File Offset: 0x000E13FD
		public override string TitleUrl
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.TitleUrl;
				}
				return base.TitleUrl;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.TitleUrl = value;
					return;
				}
				base.TitleUrl = value;
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x0600449B RID: 17563 RVA: 0x000E321C File Offset: 0x000E141C
		public override WebPartVerbCollection Verbs
		{
			get
			{
				if (this.ChildControl != null)
				{
					IWebActionable webActionable = this.ChildControl as IWebActionable;
					if (webActionable != null)
					{
						return new WebPartVerbCollection(base.Verbs, webActionable.Verbs);
					}
				}
				return base.Verbs;
			}
		}

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x0600449C RID: 17564 RVA: 0x000E3258 File Offset: 0x000E1458
		public override object WebBrowsableObject
		{
			get
			{
				IWebEditable webEditable = this.ChildControl as IWebEditable;
				if (webEditable != null)
				{
					return webEditable.WebBrowsableObject;
				}
				return this.ChildControl;
			}
		}

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x0600449D RID: 17565 RVA: 0x000E3284 File Offset: 0x000E1484
		// (set) Token: 0x0600449E RID: 17566 RVA: 0x000E32B0 File Offset: 0x000E14B0
		public override Unit Width
		{
			get
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					return webControl.Width;
				}
				return base.Width;
			}
			set
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					webControl.Width = value;
					return;
				}
				base.Width = value;
			}
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x000E32DC File Offset: 0x000E14DC
		private void CopyChildAttributes()
		{
			IAttributeAccessor attributeAccessor = this.ChildControl as IAttributeAccessor;
			if (attributeAccessor != null)
			{
				base.AuthorizationFilter = attributeAccessor.GetAttribute("AuthorizationFilter");
				base.CatalogIconImageUrl = attributeAccessor.GetAttribute("CatalogIconImageUrl");
				base.Description = attributeAccessor.GetAttribute("Description");
				string attribute = attributeAccessor.GetAttribute("ExportMode");
				if (attribute != null)
				{
					base.ExportMode = (WebPartExportMode)Util.GetEnumAttribute("ExportMode", attribute, typeof(WebPartExportMode));
				}
				this._subtitle = attributeAccessor.GetAttribute("Subtitle");
				base.Title = attributeAccessor.GetAttribute("Title");
				base.TitleIconImageUrl = attributeAccessor.GetAttribute("TitleIconImageUrl");
				base.TitleUrl = attributeAccessor.GetAttribute("TitleUrl");
			}
			WebControl webControl = this.ChildControl as WebControl;
			if (webControl != null)
			{
				webControl.Attributes.Remove("AuthorizationFilter");
				webControl.Attributes.Remove("CatalogIconImageUrl");
				webControl.Attributes.Remove("Description");
				webControl.Attributes.Remove("ExportMode");
				webControl.Attributes.Remove("Subtitle");
				webControl.Attributes.Remove("Title");
				webControl.Attributes.Remove("TitleIconImageUrl");
				webControl.Attributes.Remove("TitleUrl");
				return;
			}
			if (attributeAccessor != null)
			{
				attributeAccessor.SetAttribute("AuthorizationFilter", null);
				attributeAccessor.SetAttribute("CatalogIconImageUrl", null);
				attributeAccessor.SetAttribute("Description", null);
				attributeAccessor.SetAttribute("ExportMode", null);
				attributeAccessor.SetAttribute("Subtitle", null);
				attributeAccessor.SetAttribute("Title", null);
				attributeAccessor.SetAttribute("TitleIconImageUrl", null);
				attributeAccessor.SetAttribute("TitleUrl", null);
			}
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x000E3497 File Offset: 0x000E1697
		protected internal override void CreateChildControls()
		{
			((GenericWebPart.GenericWebPartControlCollection)this.Controls).AddGenericControl(this.ChildControl);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x000E34AF File Offset: 0x000E16AF
		protected override ControlCollection CreateControlCollection()
		{
			return new GenericWebPart.GenericWebPartControlCollection(this);
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x000E34B8 File Offset: 0x000E16B8
		public override EditorPartCollection CreateEditorParts()
		{
			IWebEditable webEditable = this.ChildControl as IWebEditable;
			if (webEditable != null)
			{
				return new EditorPartCollection(base.CreateEditorParts(), webEditable.CreateEditorParts());
			}
			return base.CreateEditorParts();
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x000E34EC File Offset: 0x000E16EC
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				this.EnsureChildControls();
			}
			this.RenderContents(writer);
		}

		// Token: 0x04002634 RID: 9780
		internal const string IDPrefix = "gwp";

		// Token: 0x04002635 RID: 9781
		private Control _childControl;

		// Token: 0x04002636 RID: 9782
		private IWebPart _childIWebPart;

		// Token: 0x04002637 RID: 9783
		private string _subtitle;

		// Token: 0x020009ED RID: 2541
		private sealed class GenericWebPartControlCollection : ControlCollection
		{
			// Token: 0x06006D16 RID: 27926 RVA: 0x001864F2 File Offset: 0x001846F2
			public GenericWebPartControlCollection(GenericWebPart owner) : base(owner)
			{
				base.SetCollectionReadOnly("GenericWebPart_CannotModify");
			}

			// Token: 0x06006D17 RID: 27927 RVA: 0x00186508 File Offset: 0x00184708
			public void AddGenericControl(Control control)
			{
				string collectionReadOnly = base.SetCollectionReadOnly(null);
				try
				{
					try
					{
						this.Clear();
						this.Add(control);
					}
					finally
					{
						base.SetCollectionReadOnly(collectionReadOnly);
					}
				}
				catch
				{
					throw;
				}
			}
		}
	}
}
