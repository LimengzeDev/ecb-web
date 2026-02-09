using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000592 RID: 1426
	public abstract class WebPartDisplayMode
	{
		// Token: 0x060047FE RID: 18430 RVA: 0x000ECB14 File Offset: 0x000EAD14
		protected WebPartDisplayMode(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this._name = name;
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x060047FF RID: 18431 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool AllowPageDesign
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x06004800 RID: 18432 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool AssociatedWithToolZone
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x06004801 RID: 18433 RVA: 0x000ECB36 File Offset: 0x000EAD36
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06004802 RID: 18434 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool RequiresPersonalization
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06004803 RID: 18435 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool ShowHiddenWebParts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004804 RID: 18436 RVA: 0x000ECB3E File Offset: 0x000EAD3E
		public virtual bool IsEnabled(WebPartManager webPartManager)
		{
			return !this.RequiresPersonalization || webPartManager.Personalization.IsModifiable;
		}

		// Token: 0x0400271A RID: 10010
		private string _name;
	}
}
