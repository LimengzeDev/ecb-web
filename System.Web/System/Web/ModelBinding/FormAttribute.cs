using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064F RID: 1615
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class FormAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06004F9A RID: 20378 RVA: 0x00114611 File Offset: 0x00112811
		// (set) Token: 0x06004F9B RID: 20379 RVA: 0x00114619 File Offset: 0x00112819
		public string FieldName { get; private set; }

		// Token: 0x06004F9C RID: 20380 RVA: 0x00114622 File Offset: 0x00112822
		public FormAttribute() : this(null)
		{
		}

		// Token: 0x06004F9D RID: 20381 RVA: 0x0011462B File Offset: 0x0011282B
		public FormAttribute(string fieldName)
		{
			this.FieldName = fieldName;
		}

		// Token: 0x06004F9E RID: 20382 RVA: 0x00114641 File Offset: 0x00112841
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new FormValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x06004F9F RID: 20383 RVA: 0x00114657 File Offset: 0x00112857
		public override string GetModelName()
		{
			return this.FieldName;
		}

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06004FA0 RID: 20384 RVA: 0x0011465F File Offset: 0x0011285F
		// (set) Token: 0x06004FA1 RID: 20385 RVA: 0x00114667 File Offset: 0x00112867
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

		// Token: 0x04002A88 RID: 10888
		private bool _validateInput = true;
	}
}
