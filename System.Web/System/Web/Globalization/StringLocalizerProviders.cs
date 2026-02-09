using System;

namespace System.Web.Globalization
{
	// Token: 0x02000693 RID: 1683
	public static class StringLocalizerProviders
	{
		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x0600512E RID: 20782 RVA: 0x001176BD File Offset: 0x001158BD
		// (set) Token: 0x0600512F RID: 20783 RVA: 0x001176DC File Offset: 0x001158DC
		public static IStringLocalizerProvider DataAnnotationStringLocalizerProvider
		{
			get
			{
				if (StringLocalizerProviders._dataAnnotationStringLocalizerProvider == null && !StringLocalizerProviders._setStringLocalizerProvider)
				{
					StringLocalizerProviders._dataAnnotationStringLocalizerProvider = new ResourceFileStringLocalizerProvider();
				}
				return StringLocalizerProviders._dataAnnotationStringLocalizerProvider;
			}
			set
			{
				StringLocalizerProviders._dataAnnotationStringLocalizerProvider = value;
				StringLocalizerProviders._setStringLocalizerProvider = true;
			}
		}

		// Token: 0x04002AE1 RID: 10977
		private static IStringLocalizerProvider _dataAnnotationStringLocalizerProvider;

		// Token: 0x04002AE2 RID: 10978
		private static bool _setStringLocalizerProvider;
	}
}
