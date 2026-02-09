using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000052 RID: 82
	public class JTokenEqualityComparer : IEqualityComparer<JToken>
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0000CB0C File Offset: 0x0000AD0C
		public bool Equals(JToken x, JToken y)
		{
			return JToken.DeepEquals(x, y);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000CB15 File Offset: 0x0000AD15
		public int GetHashCode(JToken obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetDeepHashCode();
		}
	}
}
