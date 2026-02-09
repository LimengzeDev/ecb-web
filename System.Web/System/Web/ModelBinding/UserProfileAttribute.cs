using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200068F RID: 1679
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class UserProfileAttribute : Attribute, IValueProviderSource
	{
		// Token: 0x06005122 RID: 20770 RVA: 0x00117626 File Offset: 0x00115826
		public IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new UserProfileValueProvider(modelBindingExecutionContext);
		}
	}
}
