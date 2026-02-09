using System;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x0200024C RID: 588
	public sealed class CompiledBindableTemplateBuilder : IBindableTemplate, ITemplate
	{
		// Token: 0x06001B16 RID: 6934 RVA: 0x000550D7 File Offset: 0x000532D7
		public CompiledBindableTemplateBuilder(BuildTemplateMethod buildTemplateMethod, ExtractTemplateValuesMethod extractTemplateValuesMethod)
		{
			this._buildTemplateMethod = buildTemplateMethod;
			this._extractTemplateValuesMethod = extractTemplateValuesMethod;
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x000550ED File Offset: 0x000532ED
		public IOrderedDictionary ExtractValues(Control container)
		{
			if (this._extractTemplateValuesMethod != null)
			{
				return this._extractTemplateValuesMethod(container);
			}
			return new OrderedDictionary();
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x00055109 File Offset: 0x00053309
		public void InstantiateIn(Control container)
		{
			this._buildTemplateMethod(container);
		}

		// Token: 0x0400187D RID: 6269
		private BuildTemplateMethod _buildTemplateMethod;

		// Token: 0x0400187E RID: 6270
		private ExtractTemplateValuesMethod _extractTemplateValuesMethod;
	}
}
