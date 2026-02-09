using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000683 RID: 1667
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class RouteDataAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x060050EE RID: 20718 RVA: 0x00116F44 File Offset: 0x00115144
		// (set) Token: 0x060050EF RID: 20719 RVA: 0x00116F4C File Offset: 0x0011514C
		public string Key { get; private set; }

		// Token: 0x060050F0 RID: 20720 RVA: 0x00116F55 File Offset: 0x00115155
		public RouteDataAttribute() : this(null)
		{
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x00116F5E File Offset: 0x0011515E
		public RouteDataAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x00116F6D File Offset: 0x0011516D
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new RouteDataValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x00116F83 File Offset: 0x00115183
		public override string GetModelName()
		{
			return this.Key;
		}
	}
}
