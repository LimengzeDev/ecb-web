using System;

namespace System.Web.Util
{
	// Token: 0x0200020D RID: 525
	internal class CaseInsensitiveStringSet : StringSet
	{
		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool CaseInsensitive
		{
			get
			{
				return true;
			}
		}
	}
}
