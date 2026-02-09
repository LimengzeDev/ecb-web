using System;
using System.Collections;
using System.Globalization;

namespace System.Web.Compilation
{
	// Token: 0x02000842 RID: 2114
	public interface IImplicitResourceProvider
	{
		// Token: 0x0600649B RID: 25755
		object GetObject(ImplicitResourceKey key, CultureInfo culture);

		// Token: 0x0600649C RID: 25756
		ICollection GetImplicitResourceKeys(string keyPrefix);
	}
}
