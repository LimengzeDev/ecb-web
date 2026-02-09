using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200052D RID: 1325
	[Designer("System.Web.UI.Design.WebControls.WebParts.CatalogZoneDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class CatalogZone : CatalogZoneBase
	{
		// Token: 0x0600432B RID: 17195 RVA: 0x000DCF3C File Offset: 0x000DB13C
		protected override CatalogPartCollection CreateCatalogParts()
		{
			CatalogPartCollection catalogPartCollection = new CatalogPartCollection();
			if (this._zoneTemplate != null)
			{
				Control control = new NonParentingControl();
				this._zoneTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						CatalogPart catalogPart = control2 as CatalogPart;
						if (catalogPart != null)
						{
							catalogPartCollection.Add(catalogPart);
						}
						else
						{
							LiteralControl literalControl = control2 as LiteralControl;
							if ((literalControl == null || literalControl.Text.Trim().Length != 0) && !base.DesignMode)
							{
								throw new InvalidOperationException(SR.GetString("CatalogZone_OnlyCatalogParts", new object[]
								{
									this.ID
								}));
							}
						}
					}
				}
			}
			return catalogPartCollection;
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x000DD020 File Offset: 0x000DB220
		// (set) Token: 0x0600432D RID: 17197 RVA: 0x000DD028 File Offset: 0x000DB228
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(CatalogZone))]
		[TemplateInstance(TemplateInstance.Single)]
		public virtual ITemplate ZoneTemplate
		{
			get
			{
				return this._zoneTemplate;
			}
			set
			{
				base.InvalidateCatalogParts();
				this._zoneTemplate = value;
			}
		}

		// Token: 0x040025C2 RID: 9666
		private ITemplate _zoneTemplate;
	}
}
