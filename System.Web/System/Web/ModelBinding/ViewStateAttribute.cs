using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000691 RID: 1681
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ViewStateAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x06005126 RID: 20774 RVA: 0x0011764E File Offset: 0x0011584E
		// (set) Token: 0x06005127 RID: 20775 RVA: 0x00117656 File Offset: 0x00115856
		public string Key { get; private set; }

		// Token: 0x06005128 RID: 20776 RVA: 0x0011765F File Offset: 0x0011585F
		public ViewStateAttribute() : this(null)
		{
		}

		// Token: 0x06005129 RID: 20777 RVA: 0x00117668 File Offset: 0x00115868
		public ViewStateAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x0600512A RID: 20778 RVA: 0x00117677 File Offset: 0x00115877
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ViewStateValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x0011768D File Offset: 0x0011588D
		public override string GetModelName()
		{
			return this.Key;
		}
	}
}
