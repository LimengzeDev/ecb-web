using System;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000845 RID: 2117
	public interface IResourceProvider
	{
		// Token: 0x060064AB RID: 25771
		object GetObject(string resourceKey, CultureInfo culture);

		// Token: 0x17001C57 RID: 7255
		// (get) Token: 0x060064AC RID: 25772
		IResourceReader ResourceReader { get; }
	}
}
