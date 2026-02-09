using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200052A RID: 1322
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.WebParts.CatalogPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class CatalogPart : Part
	{
		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06004309 RID: 17161 RVA: 0x000DC7C4 File Offset: 0x000DA9C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DisplayTitle
		{
			get
			{
				string text = this.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = SR.GetString("Part_Untitled");
				}
				return text;
			}
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x0600430A RID: 17162 RVA: 0x000DC7EC File Offset: 0x000DA9EC
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x0600430B RID: 17163 RVA: 0x000DC7F4 File Offset: 0x000DA9F4
		protected CatalogZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		// Token: 0x0600430C RID: 17164
		public abstract WebPartDescriptionCollection GetAvailableWebPartDescriptions();

		// Token: 0x0600430D RID: 17165 RVA: 0x000DC7FC File Offset: 0x000DA9FC
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary dictionary = new HybridDictionary(1);
			dictionary["Zone"] = this.Zone;
			return dictionary;
		}

		// Token: 0x0600430E RID: 17166
		public abstract WebPart GetWebPart(WebPartDescription description);

		// Token: 0x0600430F RID: 17167 RVA: 0x000DC822 File Offset: 0x000DAA22
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Zone == null)
			{
				throw new InvalidOperationException(SR.GetString("CatalogPart_MustBeInZone", new object[]
				{
					this.ID
				}));
			}
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x000DC854 File Offset: 0x000DAA54
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["Zone"];
				if (obj != null)
				{
					this.SetZone((CatalogZoneBase)obj);
				}
			}
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x000DC87F File Offset: 0x000DAA7F
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x06004312 RID: 17170 RVA: 0x000DC888 File Offset: 0x000DAA88
		internal void SetZone(CatalogZoneBase zone)
		{
			this._zone = zone;
		}

		// Token: 0x040025BB RID: 9659
		private WebPartManager _webPartManager;

		// Token: 0x040025BC RID: 9660
		private CatalogZoneBase _zone;
	}
}
