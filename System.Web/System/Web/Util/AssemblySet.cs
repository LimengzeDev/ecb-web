using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x0200020F RID: 527
	internal class AssemblySet : ObjectSet
	{
		// Token: 0x060019AD RID: 6573 RVA: 0x000500DF File Offset: 0x0004E2DF
		internal AssemblySet()
		{
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x000500F0 File Offset: 0x0004E2F0
		internal static AssemblySet Create(ICollection c)
		{
			AssemblySet assemblySet = new AssemblySet();
			assemblySet.AddCollection(c);
			return assemblySet;
		}
	}
}
