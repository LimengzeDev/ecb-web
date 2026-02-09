using System;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000068 RID: 104
	public abstract class ModelBinderProvider
	{
		// Token: 0x0600023D RID: 573
		public abstract IModelBinder GetBinder(HttpConfiguration configuration, Type modelType);
	}
}
