using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065F RID: 1631
	public abstract class ModelValidator
	{
		// Token: 0x06005029 RID: 20521 RVA: 0x00114FDF File Offset: 0x001131DF
		protected ModelValidator(ModelMetadata metadata, ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			this.Metadata = metadata;
			this.ModelBindingExecutionContext = modelBindingExecutionContext;
		}

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x0600502A RID: 20522 RVA: 0x00115011 File Offset: 0x00113211
		// (set) Token: 0x0600502B RID: 20523 RVA: 0x00115019 File Offset: 0x00113219
		protected internal ModelBindingExecutionContext ModelBindingExecutionContext { get; private set; }

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x0600502C RID: 20524 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool IsRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x0600502D RID: 20525 RVA: 0x00115022 File Offset: 0x00113222
		// (set) Token: 0x0600502E RID: 20526 RVA: 0x0011502A File Offset: 0x0011322A
		protected internal ModelMetadata Metadata { get; private set; }

		// Token: 0x0600502F RID: 20527 RVA: 0x00115033 File Offset: 0x00113233
		public static ModelValidator GetModelValidator(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return new ModelValidator.CompositeModelValidator(metadata, context);
		}

		// Token: 0x06005030 RID: 20528
		public abstract IEnumerable<ModelValidationResult> Validate(object container);

		// Token: 0x02000A2D RID: 2605
		private class CompositeModelValidator : ModelValidator
		{
			// Token: 0x06006E4A RID: 28234 RVA: 0x00115384 File Offset: 0x00113584
			public CompositeModelValidator(ModelMetadata metadata, ModelBindingExecutionContext modelBindingExecutionContext) : base(metadata, modelBindingExecutionContext)
			{
			}

			// Token: 0x06006E4B RID: 28235 RVA: 0x001894F1 File Offset: 0x001876F1
			public override IEnumerable<ModelValidationResult> Validate(object container)
			{
				bool propertiesValid = true;
				foreach (ModelMetadata propertyMetadata in base.Metadata.Properties)
				{
					foreach (ModelValidator modelValidator in propertyMetadata.GetValidators(base.ModelBindingExecutionContext))
					{
						foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(base.Metadata.Model))
						{
							propertiesValid = false;
							yield return new ModelValidationResult
							{
								MemberName = ValueProviderUtil.CreateSubPropertyName(propertyMetadata.PropertyName, modelValidationResult.MemberName),
								Message = modelValidationResult.Message
							};
						}
						IEnumerator<ModelValidationResult> enumerator3 = null;
					}
					IEnumerator<ModelValidator> enumerator2 = null;
					propertyMetadata = null;
				}
				IEnumerator<ModelMetadata> enumerator = null;
				if (propertiesValid)
				{
					foreach (ModelValidator modelValidator2 in base.Metadata.GetValidators(base.ModelBindingExecutionContext))
					{
						foreach (ModelValidationResult modelValidationResult2 in modelValidator2.Validate(container))
						{
							yield return modelValidationResult2;
						}
						IEnumerator<ModelValidationResult> enumerator3 = null;
					}
					IEnumerator<ModelValidator> enumerator2 = null;
				}
				yield break;
				yield break;
			}
		}
	}
}
