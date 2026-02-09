using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200036E RID: 878
	public class WindowsFormsDesignerOptionService : DesignerOptionService
	{
		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x000E0458 File Offset: 0x000DE658
		public virtual DesignerOptions CompatibilityOptions
		{
			get
			{
				if (this._options == null)
				{
					this._options = new DesignerOptions();
				}
				return this._options;
			}
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x000E0474 File Offset: 0x000DE674
		protected override void PopulateOptionCollection(DesignerOptionService.DesignerOptionCollection options)
		{
			if (options.Parent == null)
			{
				DesignerOptions compatibilityOptions = this.CompatibilityOptions;
				if (compatibilityOptions != null)
				{
					base.CreateOptionCollection(options, "DesignerOptions", compatibilityOptions);
				}
			}
		}

		// Token: 0x04001A45 RID: 6725
		private DesignerOptions _options;
	}
}
