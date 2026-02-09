using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers
{
	// Token: 0x02000103 RID: 259
	[SecuritySafeCritical]
	public class DataAnnotationsModelValidatorProvider : AssociatedValidatorProvider
	{
		// Token: 0x0600067D RID: 1661 RVA: 0x00017758 File Offset: 0x00015958
		[SecuritySafeCritical]
		protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes)
		{
			List<ModelValidator> list = new List<ModelValidator>();
			foreach (ValidationAttribute validationAttribute in attributes.OfType<ValidationAttribute>())
			{
				DataAnnotationsModelValidationFactory defaultAttributeFactory;
				if (!this.AttributeFactories.TryGetValue(validationAttribute.GetType(), out defaultAttributeFactory))
				{
					defaultAttributeFactory = this.DefaultAttributeFactory;
				}
				list.Add(defaultAttributeFactory(validatorProviders, validationAttribute));
			}
			if (typeof(IValidatableObject).IsAssignableFrom(metadata.ModelType))
			{
				DataAnnotationsValidatableObjectAdapterFactory defaultValidatableFactory;
				if (!this.ValidatableFactories.TryGetValue(metadata.ModelType, out defaultValidatableFactory))
				{
					defaultValidatableFactory = this.DefaultValidatableFactory;
				}
				list.Add(defaultValidatableFactory(validatorProviders));
			}
			return list;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001784C File Offset: 0x00015A4C
		public void RegisterAdapter(Type attributeType, Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeType(attributeType);
			DataAnnotationsModelValidatorProvider.ValidateAttributeAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetAttributeAdapterConstructor(attributeType, adapterType);
			this.AttributeFactories[attributeType] = ((IEnumerable<ModelValidatorProvider> context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[]
			{
				context,
				attribute
			}));
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00017890 File Offset: 0x00015A90
		public void RegisterAdapterFactory(Type attributeType, DataAnnotationsModelValidationFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeType(attributeType);
			DataAnnotationsModelValidatorProvider.ValidateAttributeFactory(factory);
			this.AttributeFactories[attributeType] = factory;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000178E4 File Offset: 0x00015AE4
		public void RegisterDefaultAdapter(Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetAttributeAdapterConstructor(typeof(ValidationAttribute), adapterType);
			this.DefaultAttributeFactory = ((IEnumerable<ModelValidatorProvider> context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[]
			{
				context,
				attribute
			}));
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00017925 File Offset: 0x00015B25
		public void RegisterDefaultAdapterFactory(DataAnnotationsModelValidationFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeFactory(factory);
			this.DefaultAttributeFactory = factory;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00017934 File Offset: 0x00015B34
		private static ConstructorInfo GetAttributeAdapterConstructor(Type attributeType, Type adapterType)
		{
			ConstructorInfo constructor = adapterType.GetConstructor(new Type[]
			{
				typeof(IEnumerable<ModelValidatorProvider>),
				attributeType
			});
			if (constructor == null)
			{
				throw Error.Argument("adapterType", SRResources.DataAnnotationsModelValidatorProvider_ConstructorRequirements, new object[]
				{
					adapterType.Name,
					typeof(ModelMetadata).Name,
					"IEnumerable<" + typeof(ModelValidatorProvider).Name + ">",
					attributeType.Name
				});
			}
			return constructor;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000179C8 File Offset: 0x00015BC8
		private static void ValidateAttributeAdapterType(Type adapterType)
		{
			if (adapterType == null)
			{
				throw Error.ArgumentNull("adapterType");
			}
			if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
			{
				throw Error.Argument("adapterType", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					adapterType.Name,
					typeof(ModelValidator).Name
				});
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00017A30 File Offset: 0x00015C30
		private static void ValidateAttributeType(Type attributeType)
		{
			if (attributeType == null)
			{
				throw Error.ArgumentNull("attributeType");
			}
			if (!typeof(ValidationAttribute).IsAssignableFrom(attributeType))
			{
				throw Error.Argument("attributeType", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					attributeType.Name,
					typeof(ValidationAttribute).Name
				});
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00017A96 File Offset: 0x00015C96
		private static void ValidateAttributeFactory(DataAnnotationsModelValidationFactory factory)
		{
			if (factory == null)
			{
				throw Error.ArgumentNull("factory");
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00017ADC File Offset: 0x00015CDC
		public void RegisterValidatableObjectAdapter(Type modelType, Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableModelType(modelType);
			DataAnnotationsModelValidatorProvider.ValidateValidatableAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetValidatableAdapterConstructor(adapterType);
			this.ValidatableFactories[modelType] = ((IEnumerable<ModelValidatorProvider> context) => (ModelValidator)constructor.Invoke(new object[]
			{
				context
			}));
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00017B1F File Offset: 0x00015D1F
		public void RegisterValidatableObjectAdapterFactory(Type modelType, DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableModelType(modelType);
			DataAnnotationsModelValidatorProvider.ValidateValidatableFactory(factory);
			this.ValidatableFactories[modelType] = factory;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00017B70 File Offset: 0x00015D70
		public void RegisterDefaultValidatableObjectAdapter(Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetValidatableAdapterConstructor(adapterType);
			this.DefaultValidatableFactory = ((IEnumerable<ModelValidatorProvider> context) => (ModelValidator)constructor.Invoke(new object[]
			{
				context
			}));
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00017BA7 File Offset: 0x00015DA7
		public void RegisterDefaultValidatableObjectAdapterFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableFactory(factory);
			this.DefaultValidatableFactory = factory;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00017BB8 File Offset: 0x00015DB8
		private static ConstructorInfo GetValidatableAdapterConstructor(Type adapterType)
		{
			ConstructorInfo constructor = adapterType.GetConstructor(new Type[]
			{
				typeof(IEnumerable<ModelValidatorProvider>)
			});
			if (constructor == null)
			{
				throw Error.Argument("adapterType", SRResources.DataAnnotationsModelValidatorProvider_ValidatableConstructorRequirements, new object[]
				{
					adapterType.Name,
					typeof(ModelMetadata).Name,
					"IEnumerable<" + typeof(ModelValidatorProvider).Name + ">"
				});
			}
			return constructor;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00017C40 File Offset: 0x00015E40
		private static void ValidateValidatableAdapterType(Type adapterType)
		{
			if (adapterType == null)
			{
				throw Error.ArgumentNull("adapterType");
			}
			if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
			{
				throw Error.Argument("adapterType", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					adapterType.Name,
					typeof(ModelValidator).Name
				});
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00017CA8 File Offset: 0x00015EA8
		private static void ValidateValidatableModelType(Type modelType)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (!typeof(IValidatableObject).IsAssignableFrom(modelType))
			{
				throw Error.Argument("modelType", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					modelType.Name,
					typeof(IValidatableObject).Name
				});
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00017D0E File Offset: 0x00015F0E
		private static void ValidateValidatableFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			if (factory == null)
			{
				throw Error.ArgumentNull("factory");
			}
		}

		// Token: 0x040001FA RID: 506
		internal DataAnnotationsModelValidationFactory DefaultAttributeFactory = (IEnumerable<ModelValidatorProvider> validationProviders, ValidationAttribute attribute) => new DataAnnotationsModelValidator(validationProviders, attribute);

		// Token: 0x040001FB RID: 507
		internal Dictionary<Type, DataAnnotationsModelValidationFactory> AttributeFactories = new Dictionary<Type, DataAnnotationsModelValidationFactory>();

		// Token: 0x040001FC RID: 508
		internal DataAnnotationsValidatableObjectAdapterFactory DefaultValidatableFactory = (IEnumerable<ModelValidatorProvider> validationProviders) => new ValidatableObjectAdapter(validationProviders);

		// Token: 0x040001FD RID: 509
		internal Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory> ValidatableFactories = new Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory>();
	}
}
