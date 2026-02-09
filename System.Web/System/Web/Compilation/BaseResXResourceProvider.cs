using System;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000846 RID: 2118
	internal abstract class BaseResXResourceProvider : IResourceProvider
	{
		// Token: 0x060064AD RID: 25773 RVA: 0x0016090D File Offset: 0x0015EB0D
		public virtual object GetObject(string resourceKey, CultureInfo culture)
		{
			this.EnsureResourceManager();
			if (this._resourceManager == null)
			{
				return null;
			}
			if (culture == null)
			{
				culture = CultureInfo.CurrentUICulture;
			}
			return this._resourceManager.GetObject(resourceKey, culture);
		}

		// Token: 0x17001C58 RID: 7256
		// (get) Token: 0x060064AE RID: 25774 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual IResourceReader ResourceReader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060064AF RID: 25775
		protected abstract ResourceManager CreateResourceManager();

		// Token: 0x060064B0 RID: 25776 RVA: 0x00160936 File Offset: 0x0015EB36
		private void EnsureResourceManager()
		{
			if (this._resourceManager != null)
			{
				return;
			}
			this._resourceManager = this.CreateResourceManager();
		}

		// Token: 0x040033F1 RID: 13297
		private ResourceManager _resourceManager;
	}
}
