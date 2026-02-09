using System;
using System.Configuration;

namespace System.Web.ModelBinding
{
	// Token: 0x02000682 RID: 1666
	public sealed class ProfileValueProvider : SimpleValueProvider
	{
		// Token: 0x060050EC RID: 20716 RVA: 0x00116EFF File Offset: 0x001150FF
		public ProfileValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : base(modelBindingExecutionContext)
		{
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x00116F08 File Offset: 0x00115108
		protected override object FetchValue(string key)
		{
			object result = null;
			try
			{
				result = base.ModelBindingExecutionContext.HttpContext.Profile[key];
			}
			catch (SettingsPropertyNotFoundException)
			{
			}
			return result;
		}
	}
}
