using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200081C RID: 2076
	internal class BuildResultNoCompileUserControl : BuildResultNoCompileTemplateControl
	{
		// Token: 0x06006366 RID: 25446 RVA: 0x0015C124 File Offset: 0x0015A324
		internal BuildResultNoCompileUserControl(Type baseType, TemplateParser parser) : base(baseType, parser)
		{
			UserControlParser userControlParser = (UserControlParser)parser;
			OutputCacheParameters outputCacheParameters = userControlParser.OutputCacheParameters;
			if (outputCacheParameters != null && outputCacheParameters.Duration > 0)
			{
				this._cachingAttribute = new PartialCachingAttribute(outputCacheParameters.Duration, outputCacheParameters.VaryByParam, outputCacheParameters.VaryByControl, outputCacheParameters.VaryByCustom, outputCacheParameters.SqlDependency, userControlParser.FSharedPartialCaching);
				this._cachingAttribute.ProviderName = userControlParser.Provider;
			}
		}

		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x06006367 RID: 25447 RVA: 0x0015C193 File Offset: 0x0015A393
		internal PartialCachingAttribute CachingAttribute
		{
			get
			{
				return this._cachingAttribute;
			}
		}

		// Token: 0x0400337F RID: 13183
		private PartialCachingAttribute _cachingAttribute;
	}
}
