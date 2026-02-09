using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace System.Web.ModelBinding
{
	// Token: 0x02000648 RID: 1608
	public class DataAnnotationsModelValidatorProvider : AssociatedValidatorProvider
	{
		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x06004F77 RID: 20343 RVA: 0x00113ACC File Offset: 0x00111CCC
		// (set) Token: 0x06004F78 RID: 20344 RVA: 0x00113AD3 File Offset: 0x00111CD3
		public static bool AddImplicitRequiredAttributeForValueTypes
		{
			get
			{
				return DataAnnotationsModelValidatorProvider._addImplicitRequiredAttributeForValueTypes;
			}
			set
			{
				DataAnnotationsModelValidatorProvider._addImplicitRequiredAttributeForValueTypes = value;
			}
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x00113ADC File Offset: 0x00111CDC
		protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context, IEnumerable<Attribute> attributes)
		{
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterReadLock();
			IEnumerable<ModelValidator> result;
			try
			{
				List<ModelValidator> list = new List<ModelValidator>();
				if (DataAnnotationsModelValidatorProvider.AddImplicitRequiredAttributeForValueTypes && metadata.IsRequired)
				{
					if (!attributes.Any((Attribute a) => a is RequiredAttribute))
					{
						attributes = attributes.Concat(new RequiredAttribute[]
						{
							new RequiredAttribute()
						});
					}
				}
				foreach (ValidationAttribute validationAttribute in attributes.OfType<ValidationAttribute>())
				{
					DataAnnotationsModelValidationFactory defaultAttributeFactory;
					if (!DataAnnotationsModelValidatorProvider.AttributeFactories.TryGetValue(validationAttribute.GetType(), out defaultAttributeFactory))
					{
						defaultAttributeFactory = DataAnnotationsModelValidatorProvider.DefaultAttributeFactory;
					}
					list.Add(defaultAttributeFactory(metadata, context, validationAttribute));
				}
				if (typeof(IValidatableObject).IsAssignableFrom(metadata.ModelType))
				{
					DataAnnotationsValidatableObjectAdapterFactory defaultValidatableFactory;
					if (!DataAnnotationsModelValidatorProvider.ValidatableFactories.TryGetValue(metadata.ModelType, out defaultValidatableFactory))
					{
						defaultValidatableFactory = DataAnnotationsModelValidatorProvider.DefaultValidatableFactory;
					}
					list.Add(defaultValidatableFactory(metadata, context));
				}
				result = list;
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x00113C08 File Offset: 0x00111E08
		public static void RegisterAdapter(Type attributeType, Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeType(attributeType);
			DataAnnotationsModelValidatorProvider.ValidateAttributeAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetAttributeAdapterConstructor(attributeType, adapterType);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.AttributeFactories[attributeType] = ((ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[]
				{
					metadata,
					context,
					attribute
				}));
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x00113C74 File Offset: 0x00111E74
		public static void RegisterAdapterFactory(Type attributeType, DataAnnotationsModelValidationFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeType(attributeType);
			DataAnnotationsModelValidatorProvider.ValidateAttributeFactory(factory);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.AttributeFactories[attributeType] = factory;
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x00113CC0 File Offset: 0x00111EC0
		public static void RegisterDefaultAdapter(Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetAttributeAdapterConstructor(typeof(ValidationAttribute), adapterType);
			DataAnnotationsModelValidatorProvider.DefaultAttributeFactory = ((ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[]
			{
				metadata,
				context,
				attribute
			}));
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00113D00 File Offset: 0x00111F00
		public static void RegisterDefaultAdapterFactory(DataAnnotationsModelValidationFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeFactory(factory);
			DataAnnotationsModelValidatorProvider.DefaultAttributeFactory = factory;
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x00113D10 File Offset: 0x00111F10
		private static ConstructorInfo GetAttributeAdapterConstructor(Type attributeType, Type adapterType)
		{
			ConstructorInfo constructor = adapterType.GetConstructor(new Type[]
			{
				typeof(ModelMetadata),
				typeof(ModelBindingExecutionContext),
				attributeType
			});
			if (constructor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("DataAnnotationsModelValidatorProvider_ConstructorRequirements"), new object[]
				{
					adapterType.FullName,
					typeof(ModelMetadata).FullName,
					typeof(ModelBindingExecutionContext).FullName,
					attributeType.FullName
				}), "adapterType");
			}
			return constructor;
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x00113DB0 File Offset: 0x00111FB0
		private static void ValidateAttributeAdapterType(Type adapterType)
		{
			if (adapterType == null)
			{
				throw new ArgumentNullException("adapterType");
			}
			if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					adapterType.FullName,
					typeof(ModelValidator).FullName
				}), "adapterType");
			}
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x00113E24 File Offset: 0x00112024
		private static void ValidateAttributeType(Type attributeType)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			if (!typeof(ValidationAttribute).IsAssignableFrom(attributeType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					attributeType.FullName,
					typeof(ValidationAttribute).FullName
				}), "attributeType");
			}
		}

		// Token: 0x06004F81 RID: 20353 RVA: 0x00113E97 File Offset: 0x00112097
		private static void ValidateAttributeFactory(DataAnnotationsModelValidationFactory factory)
		{
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x00113EA8 File Offset: 0x001120A8
		public static void RegisterValidatableObjectAdapter(Type modelType, Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableModelType(modelType);
			DataAnnotationsModelValidatorProvider.ValidateValidatableAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetValidatableAdapterConstructor(adapterType);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.ValidatableFactories[modelType] = ((ModelMetadata metadata, ModelBindingExecutionContext context) => (ModelValidator)constructor.Invoke(new object[]
				{
					metadata,
					context
				}));
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x00113F14 File Offset: 0x00112114
		public static void RegisterValidatableObjectAdapterFactory(Type modelType, DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableModelType(modelType);
			DataAnnotationsModelValidatorProvider.ValidateValidatableFactory(factory);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.ValidatableFactories[modelType] = factory;
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x00113F60 File Offset: 0x00112160
		public static void RegisterDefaultValidatableObjectAdapter(Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetValidatableAdapterConstructor(adapterType);
			DataAnnotationsModelValidatorProvider.DefaultValidatableFactory = ((ModelMetadata metadata, ModelBindingExecutionContext context) => (ModelValidator)constructor.Invoke(new object[]
			{
				metadata,
				context
			}));
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x00113F96 File Offset: 0x00112196
		public static void RegisterDefaultValidatableObjectAdapterFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableFactory(factory);
			DataAnnotationsModelValidatorProvider.DefaultValidatableFactory = factory;
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x00113FA4 File Offset: 0x001121A4
		private static ConstructorInfo GetValidatableAdapterConstructor(Type adapterType)
		{
			ConstructorInfo constructor = adapterType.GetConstructor(new Type[]
			{
				typeof(ModelMetadata),
				typeof(ModelBindingExecutionContext)
			});
			if (constructor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("DataAnnotationsModelValidatorProvider_ValidatableConstructorRequirements"), new object[]
				{
					adapterType.FullName,
					typeof(ModelMetadata).FullName,
					typeof(ModelBindingExecutionContext).FullName
				}), "adapterType");
			}
			return constructor;
		}

		// Token: 0x06004F87 RID: 20359 RVA: 0x00114034 File Offset: 0x00112234
		private static void ValidateValidatableAdapterType(Type adapterType)
		{
			if (adapterType == null)
			{
				throw new ArgumentNullException("adapterType");
			}
			if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					adapterType.FullName,
					typeof(ModelValidator).FullName
				}), "adapterType");
			}
		}

		// Token: 0x06004F88 RID: 20360 RVA: 0x001140A8 File Offset: 0x001122A8
		private static void ValidateValidatableModelType(Type modelType)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (!typeof(IValidatableObject).IsAssignableFrom(modelType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					modelType.FullName,
					typeof(IValidatableObject).FullName
				}), "modelType");
			}
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x00113E97 File Offset: 0x00112097
		private static void ValidateValidatableFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
		}

		// Token: 0x04002A70 RID: 10864
		private static bool _addImplicitRequiredAttributeForValueTypes = true;

		// Token: 0x04002A71 RID: 10865
		private static ReaderWriterLockSlim _adaptersLock = new ReaderWriterLockSlim();

		// Token: 0x04002A72 RID: 10866
		internal static DataAnnotationsModelValidationFactory DefaultAttributeFactory = (ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new DataAnnotationsModelValidator(metadata, context, attribute);

		// Token: 0x04002A73 RID: 10867
		internal static Dictionary<Type, DataAnnotationsModelValidationFactory> AttributeFactories = new Dictionary<Type, DataAnnotationsModelValidationFactory>
		{
			{
				typeof(RangeAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new RangeAttributeAdapter(metadata, context, (RangeAttribute)attribute)
			},
			{
				typeof(RegularExpressionAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new RegularExpressionAttributeAdapter(metadata, context, (RegularExpressionAttribute)attribute)
			},
			{
				typeof(RequiredAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new RequiredAttributeAdapter(metadata, context, (RequiredAttribute)attribute)
			},
			{
				typeof(StringLengthAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new StringLengthAttributeAdapter(metadata, context, (StringLengthAttribute)attribute)
			},
			{
				typeof(MinLengthAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new MinLengthAttributeAdapter(metadata, context, (MinLengthAttribute)attribute)
			},
			{
				typeof(MaxLengthAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new MaxLengthAttributeAdapter(metadata, context, (MaxLengthAttribute)attribute)
			}
		};

		// Token: 0x04002A74 RID: 10868
		internal static DataAnnotationsValidatableObjectAdapterFactory DefaultValidatableFactory = (ModelMetadata metadata, ModelBindingExecutionContext context) => new ValidatableObjectAdapter(metadata, context);

		// Token: 0x04002A75 RID: 10869
		internal static Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory> ValidatableFactories = new Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory>();
	}
}
