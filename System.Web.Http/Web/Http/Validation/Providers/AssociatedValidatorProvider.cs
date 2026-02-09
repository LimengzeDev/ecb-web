using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;

namespace System.Web.Http.Validation.Providers
{
	// Token: 0x02000100 RID: 256
	public abstract class AssociatedValidatorProvider : ModelValidatorProvider
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x0001765F File Offset: 0x0001585F
		protected virtual ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			return TypeDescriptorHelper.Get(type);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00017668 File Offset: 0x00015868
		public sealed override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			if (metadata == null)
			{
				throw Error.ArgumentNull("metadata");
			}
			if (validatorProviders == null)
			{
				throw Error.ArgumentNull("validatorProviders");
			}
			if (metadata.ContainerType != null && !string.IsNullOrEmpty(metadata.PropertyName))
			{
				return this.GetValidatorsForProperty(metadata, validatorProviders);
			}
			return this.GetValidatorsForType(metadata, validatorProviders);
		}

		// Token: 0x06000671 RID: 1649
		protected abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes);

		// Token: 0x06000672 RID: 1650 RVA: 0x000176C0 File Offset: 0x000158C0
		private IEnumerable<ModelValidator> GetValidatorsForProperty(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			ICustomTypeDescriptor typeDescriptor = this.GetTypeDescriptor(metadata.ContainerType);
			PropertyDescriptor propertyDescriptor = typeDescriptor.GetProperties().Find(metadata.PropertyName, true);
			if (propertyDescriptor == null)
			{
				throw Error.Argument("metadata", SRResources.Common_PropertyNotFound, new object[]
				{
					metadata.ContainerType,
					metadata.PropertyName
				});
			}
			return this.GetValidators(metadata, validatorProviders, propertyDescriptor.Attributes.OfType<Attribute>());
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001772D File Offset: 0x0001592D
		private IEnumerable<ModelValidator> GetValidatorsForType(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			return this.GetValidators(metadata, validatorProviders, this.GetTypeDescriptor(metadata.ModelType).GetAttributes().Cast<Attribute>());
		}
	}
}
