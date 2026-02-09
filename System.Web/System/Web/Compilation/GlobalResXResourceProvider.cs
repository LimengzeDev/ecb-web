using System;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000847 RID: 2119
	internal class GlobalResXResourceProvider : BaseResXResourceProvider
	{
		// Token: 0x060064B2 RID: 25778 RVA: 0x0016094D File Offset: 0x0015EB4D
		internal GlobalResXResourceProvider(string classKey)
		{
			this._classKey = classKey;
		}

		// Token: 0x060064B3 RID: 25779 RVA: 0x0016095C File Offset: 0x0015EB5C
		protected override ResourceManager CreateResourceManager()
		{
			string baseName = "Resources." + this._classKey;
			if (BuildManager.AppResourcesAssembly == null)
			{
				return null;
			}
			return new ResourceManager(baseName, BuildManager.AppResourcesAssembly)
			{
				IgnoreCase = true
			};
		}

		// Token: 0x17001C59 RID: 7257
		// (get) Token: 0x060064B4 RID: 25780 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		public override IResourceReader ResourceReader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x040033F2 RID: 13298
		private string _classKey;
	}
}
