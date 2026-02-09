using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063A RID: 1594
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class CookieAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06004F13 RID: 20243 RVA: 0x00112D33 File Offset: 0x00110F33
		// (set) Token: 0x06004F14 RID: 20244 RVA: 0x00112D3B File Offset: 0x00110F3B
		public string Name { get; private set; }

		// Token: 0x06004F15 RID: 20245 RVA: 0x00112D44 File Offset: 0x00110F44
		public CookieAttribute() : this(null)
		{
		}

		// Token: 0x06004F16 RID: 20246 RVA: 0x00112D4D File Offset: 0x00110F4D
		public CookieAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x06004F17 RID: 20247 RVA: 0x00112D63 File Offset: 0x00110F63
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new CookieValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x06004F18 RID: 20248 RVA: 0x00112D79 File Offset: 0x00110F79
		public override string GetModelName()
		{
			return this.Name;
		}

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06004F19 RID: 20249 RVA: 0x00112D81 File Offset: 0x00110F81
		// (set) Token: 0x06004F1A RID: 20250 RVA: 0x00112D89 File Offset: 0x00110F89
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

		// Token: 0x04002A5F RID: 10847
		private bool _validateInput = true;
	}
}
