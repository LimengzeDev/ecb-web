using System;

namespace System.Web.Configuration
{
	// Token: 0x0200071D RID: 1821
	internal class NullRuntimeConfig : RuntimeConfig
	{
		// Token: 0x060057B2 RID: 22450 RVA: 0x0013322C File Offset: 0x0013142C
		internal NullRuntimeConfig() : base(null, true)
		{
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected override object GetSectionObject(string sectionName)
		{
			return null;
		}
	}
}
