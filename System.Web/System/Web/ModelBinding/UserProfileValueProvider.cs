using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000690 RID: 1680
	public sealed class UserProfileValueProvider : SimpleValueProvider
	{
		// Token: 0x06005124 RID: 20772 RVA: 0x00116EFF File Offset: 0x001150FF
		public UserProfileValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : base(modelBindingExecutionContext)
		{
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x0011763C File Offset: 0x0011583C
		protected override object FetchValue(string key)
		{
			return base.ModelBindingExecutionContext.HttpContext.Profile;
		}
	}
}
