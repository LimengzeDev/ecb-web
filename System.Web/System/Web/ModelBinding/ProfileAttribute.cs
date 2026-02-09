using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000681 RID: 1665
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ProfileAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x060050E6 RID: 20710 RVA: 0x00116EB8 File Offset: 0x001150B8
		// (set) Token: 0x060050E7 RID: 20711 RVA: 0x00116EC0 File Offset: 0x001150C0
		public string Key { get; private set; }

		// Token: 0x060050E8 RID: 20712 RVA: 0x00116EC9 File Offset: 0x001150C9
		public ProfileAttribute() : this(null)
		{
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x00116ED2 File Offset: 0x001150D2
		public ProfileAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x00116EE1 File Offset: 0x001150E1
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ProfileValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x00116EF7 File Offset: 0x001150F7
		public override string GetModelName()
		{
			return this.Key;
		}
	}
}
