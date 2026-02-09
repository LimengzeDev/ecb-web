using System;
using System.Collections.Generic;

namespace System.Web.Http.ValueProviders
{
	// Token: 0x0200010F RID: 271
	public interface IEnumerableValueProvider : IValueProvider
	{
		// Token: 0x060006AE RID: 1710
		IDictionary<string, string> GetKeysFromPrefix(string prefix);
	}
}
