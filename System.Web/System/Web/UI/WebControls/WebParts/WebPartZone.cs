using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B7 RID: 1463
	[Designer("System.Web.UI.Design.WebControls.WebParts.WebPartZoneDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class WebPartZone : WebPartZoneBase
	{
		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x060049F0 RID: 18928 RVA: 0x000F53EF File Offset: 0x000F35EF
		// (set) Token: 0x060049F1 RID: 18929 RVA: 0x000F53F7 File Offset: 0x000F35F7
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public virtual ITemplate ZoneTemplate
		{
			get
			{
				return this._zoneTemplate;
			}
			set
			{
				if (!base.DesignMode && this._registrationComplete)
				{
					throw new InvalidOperationException(SR.GetString("WebPart_SetZoneTemplateTooLate"));
				}
				this._zoneTemplate = value;
			}
		}

		// Token: 0x060049F2 RID: 18930 RVA: 0x000F5420 File Offset: 0x000F3620
		private void AddWebPartToList(WebPartCollection webParts, Control control)
		{
			WebPart webPart = control as WebPart;
			if (webPart == null && !(control is LiteralControl))
			{
				WebPartManager webPartManager = base.WebPartManager;
				if (webPartManager != null)
				{
					webPart = webPartManager.CreateWebPart(control);
				}
				else
				{
					webPart = WebPartManager.CreateWebPartStatic(control);
				}
			}
			if (webPart != null)
			{
				webParts.Add(webPart);
			}
		}

		// Token: 0x060049F3 RID: 18931 RVA: 0x000F5468 File Offset: 0x000F3668
		protected internal override WebPartCollection GetInitialWebParts()
		{
			WebPartCollection webPartCollection = new WebPartCollection();
			if (this.ZoneTemplate != null)
			{
				Control control = new NonParentingControl();
				this.ZoneTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					ControlCollection controls = control.Controls;
					foreach (object obj in controls)
					{
						Control control2 = (Control)obj;
						if (control2 is ContentPlaceHolder)
						{
							if (control2.HasControls())
							{
								Control[] array = new Control[control2.Controls.Count];
								control2.Controls.CopyTo(array, 0);
								foreach (Control control3 in array)
								{
									this.AddWebPartToList(webPartCollection, control3);
								}
							}
						}
						else
						{
							this.AddWebPartToList(webPartCollection, control2);
						}
					}
				}
			}
			return webPartCollection;
		}

		// Token: 0x060049F4 RID: 18932 RVA: 0x000F5558 File Offset: 0x000F3758
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this._registrationComplete = true;
		}

		// Token: 0x040027C1 RID: 10177
		private ITemplate _zoneTemplate;

		// Token: 0x040027C2 RID: 10178
		private bool _registrationComplete;
	}
}
