using System;

namespace System.Web.Configuration
{
	// Token: 0x020006F5 RID: 1781
	public class HttpConfigurationContext
	{
		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x06005604 RID: 22020 RVA: 0x0012DA1C File Offset: 0x0012BC1C
		public string VirtualPath
		{
			get
			{
				return this.vpath;
			}
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x0012DA24 File Offset: 0x0012BC24
		internal HttpConfigurationContext(string vpath)
		{
			this.vpath = vpath;
		}

		// Token: 0x04002DA9 RID: 11689
		private string vpath;
	}
}
