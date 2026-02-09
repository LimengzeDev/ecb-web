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
	// Token: 0x02000105 RID: 261
	public class InvalidModelValidatorProvider : AssociatedValidatorProvider
	{
		// Token: 0x06000694 RID: 1684 RVA: 0x00018240 File Offset: 0x00016440
		protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes)
		{
			if (metadata.ContainerType == null || string.IsNullOrEmpty(metadata.PropertyName))
			{
				Type type = metadata.ModelType;
				PropertyInfo[] nonPublicProperties = type.GetProperties(BindingFlags.Instance | BindingFlags.NonPublic);
				foreach (PropertyInfo nonPublicProperty in nonPublicProperties)
				{
					MemberInfo memberInfo = nonPublicProperty;
					bool inherit = true;
					if (memberInfo.GetCustomAttributes(typeof(ValidationAttribute), inherit).Length > 0)
					{
						yield return new ErrorModelValidator(validatorProviders, Error.Format(SRResources.ValidationAttributeOnNonPublicProperty, new object[]
						{
							nonPublicProperty.Name,
							type
						}));
					}
				}
				FieldInfo[] allFields = metadata.ModelType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo field in allFields)
				{
					MemberInfo memberInfo2 = field;
					bool inherit2 = true;
					if (memberInfo2.GetCustomAttributes(typeof(ValidationAttribute), inherit2).Length > 0)
					{
						yield return new ErrorModelValidator(validatorProviders, Error.Format(SRResources.ValidationAttributeOnField, new object[]
						{
							field.Name,
							type
						}));
					}
				}
			}
			else if (metadata.ModelType.IsValueType && attributes.Any(new Func<Attribute, bool>(InvalidModelValidatorProvider.IsRequiredAttribute)) && !DataMemberModelValidatorProvider.IsRequiredDataMember(metadata.ContainerType, attributes))
			{
				yield return new ErrorModelValidator(validatorProviders, Error.Format(SRResources.MissingDataMemberIsRequired, new object[]
				{
					metadata.PropertyName,
					metadata.ContainerType
				}));
			}
			yield break;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00018272 File Offset: 0x00016472
		[SecuritySafeCritical]
		private static bool IsRequiredAttribute(Attribute attribute)
		{
			return attribute is RequiredAttribute;
		}
	}
}
