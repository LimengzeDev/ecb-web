using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066E RID: 1646
	public abstract class ValueProviderSourceAttribute : Attribute, IValueProviderSource, IModelNameProvider
	{
		// Token: 0x06005060 RID: 20576
		public abstract IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext);

		// Token: 0x06005061 RID: 20577 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual string GetModelName()
		{
			return null;
		}
	}
}
