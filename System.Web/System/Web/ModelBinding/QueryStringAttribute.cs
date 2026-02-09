using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000665 RID: 1637
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class QueryStringAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06005041 RID: 20545 RVA: 0x00115237 File Offset: 0x00113437
		// (set) Token: 0x06005042 RID: 20546 RVA: 0x0011523F File Offset: 0x0011343F
		public string Key { get; private set; }

		// Token: 0x06005043 RID: 20547 RVA: 0x00115248 File Offset: 0x00113448
		public QueryStringAttribute() : this(null)
		{
		}

		// Token: 0x06005044 RID: 20548 RVA: 0x00115251 File Offset: 0x00113451
		public QueryStringAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x06005045 RID: 20549 RVA: 0x00115267 File Offset: 0x00113467
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new QueryStringValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x06005046 RID: 20550 RVA: 0x0011527D File Offset: 0x0011347D
		public override string GetModelName()
		{
			return this.Key;
		}

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06005047 RID: 20551 RVA: 0x00115285 File Offset: 0x00113485
		// (set) Token: 0x06005048 RID: 20552 RVA: 0x0011528D File Offset: 0x0011348D
		public bool ValidateInput
		{
			get
			{
				return this._validateInput;
			}
			set
			{
				this._validateInput = value;
			}
		}

		// Token: 0x04002ABA RID: 10938
		private bool _validateInput = true;
	}
}
