using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000805 RID: 2053
	internal class AssemblyReferenceInfo
	{
		// Token: 0x06006280 RID: 25216 RVA: 0x001594CB File Offset: 0x001576CB
		internal AssemblyReferenceInfo(int referenceIndex)
		{
			this.ReferenceIndex = referenceIndex;
		}

		// Token: 0x04003323 RID: 13091
		internal Assembly Assembly;

		// Token: 0x04003324 RID: 13092
		internal int ReferenceIndex;
	}
}
