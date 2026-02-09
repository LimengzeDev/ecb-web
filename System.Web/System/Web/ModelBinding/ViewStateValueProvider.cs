using System;
using System.Web.UI;

namespace System.Web.ModelBinding
{
	// Token: 0x02000692 RID: 1682
	public sealed class ViewStateValueProvider : SimpleValueProvider
	{
		// Token: 0x0600512C RID: 20780 RVA: 0x00116EFF File Offset: 0x001150FF
		public ViewStateValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : base(modelBindingExecutionContext)
		{
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x00117698 File Offset: 0x00115898
		protected override object FetchValue(string key)
		{
			StateBag service = base.ModelBindingExecutionContext.GetService<StateBag>();
			if (service != null)
			{
				return service[key];
			}
			return null;
		}
	}
}
