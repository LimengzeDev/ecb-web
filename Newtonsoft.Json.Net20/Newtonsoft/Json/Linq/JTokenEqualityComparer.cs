using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000025 RID: 37
	public class JTokenEqualityComparer : IEqualityComparer<JToken>
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x00008678 File Offset: 0x00006878
		public bool Equals(JToken x, JToken y)
		{
			return JToken.DeepEquals(x, y);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00008684 File Offset: 0x00006884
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
