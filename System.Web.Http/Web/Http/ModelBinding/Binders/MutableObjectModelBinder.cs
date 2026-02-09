using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000F3 RID: 243
	public class MutableObjectModelBinder : IModelBinder
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x000162F0 File Offset: 0x000144F0
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x000162F8 File Offset: 0x000144F8
		internal ModelMetadataProvider MetadataProvider { private get; set; }

		// Token: 0x06000633 RID: 1587 RVA: 0x00016304 File Offset: 0x00014504
		internal static bool CanBindType(Type modelType)
		{
			return !TypeHelper.HasStringConverter(modelType) && !(modelType == typeof(ComplexModelDto));
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00016338 File Offset: 0x00014538
		public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext);
			if (!bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return false;
			}
			if (!MutableObjectModelBinder.CanBindType(bindingContext.ModelType))
			{
				return false;
			}
			this.EnsureModel(actionContext, bindingContext);
			IEnumerable<ModelMetadata> metadataForProperties = this.GetMetadataForProperties(actionContext, bindingContext);
			ComplexModelDto dto = this.CreateAndPopulateDto(actionContext, bindingContext, metadataForProperties);
			this.ProcessDto(actionContext, bindingContext, dto);
			bindingContext.ValidationNode.ValidateAllProperties = true;
			return true;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000163A0 File Offset: 0x000145A0
		protected virtual bool CanUpdateProperty(ModelMetadata propertyMetadata)
		{
			return MutableObjectModelBinder.CanUpdatePropertyInternal(propertyMetadata);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000163A8 File Offset: 0x000145A8
		internal static bool CanUpdatePropertyInternal(ModelMetadata propertyMetadata)
		{
			return !propertyMetadata.IsReadOnly || MutableObjectModelBinder.CanUpdateReadOnlyProperty(propertyMetadata.ModelType);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000163BF File Offset: 0x000145BF
		private static bool CanUpdateReadOnlyProperty(Type propertyType)
		{
			return !propertyType.IsValueType && !propertyType.IsArray && !(propertyType == typeof(string));
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000163FC File Offset: 0x000145FC
		private ComplexModelDto CreateAndPopulateDto(HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<ModelMetadata> propertyMetadatas)
		{
			ModelMetadataProvider modelMetadataProvider = this.MetadataProvider ?? actionContext.GetMetadataProvider();
			ComplexModelDto originalDto = new ComplexModelDto(bindingContext.ModelMetadata, propertyMetadatas);
			ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
			{
				ModelMetadata = modelMetadataProvider.GetMetadataForType(() => originalDto, typeof(ComplexModelDto)),
				ModelName = bindingContext.ModelName
			};
			actionContext.Bind(modelBindingContext);
			return (ComplexModelDto)modelBindingContext.Model;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001647C File Offset: 0x0001467C
		protected virtual object CreateModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			return Activator.CreateInstance(bindingContext.ModelType);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000164F0 File Offset: 0x000146F0
		internal static EventHandler<ModelValidatedEventArgs> CreateNullCheckFailedHandler(ModelMetadata modelMetadata, object incomingValue)
		{
			return delegate(object sender, ModelValidatedEventArgs e)
			{
				ModelValidationNode modelValidationNode = (ModelValidationNode)sender;
				ModelStateDictionary modelState = e.ActionContext.ModelState;
				if (modelState.IsValidField(modelValidationNode.ModelStateKey))
				{
					string text = ModelBinderConfig.ValueRequiredErrorMessageProvider(e.ActionContext, modelMetadata, incomingValue);
					if (text != null)
					{
						modelState.AddModelError(modelValidationNode.ModelStateKey, text);
					}
				}
			};
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001651D File Offset: 0x0001471D
		protected virtual void EnsureModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			if (bindingContext.Model == null)
			{
				bindingContext.ModelMetadata.Model = this.CreateModel(actionContext, bindingContext);
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000167DC File Offset: 0x000149DC
		protected virtual IEnumerable<ModelMetadata> GetMetadataForProperties(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			HashSet<string> requiredProperties;
			HashSet<string> skipProperties;
			Dictionary<string, ModelValidator> dictionary;
			MutableObjectModelBinder.GetRequiredPropertiesCollection(actionContext, bindingContext, out requiredProperties, out dictionary, out skipProperties);
			return from propertyMetadata in bindingContext.ModelMetadata.Properties
			let propertyName = propertyMetadata.PropertyName
			let shouldUpdateProperty = requiredProperties.Contains(propertyName) || !skipProperties.Contains(propertyName)
			where shouldUpdateProperty && this.CanUpdateProperty(propertyMetadata)
			select propertyMetadata;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001687C File Offset: 0x00014A7C
		private static object GetPropertyDefaultValue(PropertyDescriptor propertyDescriptor)
		{
			DefaultValueAttribute defaultValueAttribute = propertyDescriptor.Attributes.OfType<DefaultValueAttribute>().FirstOrDefault<DefaultValueAttribute>();
			if (defaultValueAttribute == null)
			{
				return null;
			}
			return defaultValueAttribute.Value;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000168B0 File Offset: 0x00014AB0
		internal static void GetRequiredPropertiesCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, out HashSet<string> requiredProperties, out Dictionary<string, ModelValidator> requiredValidators, out HashSet<string> skipProperties)
		{
			requiredProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			requiredValidators = new Dictionary<string, ModelValidator>(StringComparer.OrdinalIgnoreCase);
			skipProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			ICustomTypeDescriptor customTypeDescriptor = TypeDescriptorHelper.Get(bindingContext.ModelType);
			PropertyDescriptorCollection properties = customTypeDescriptor.GetProperties();
			HttpBindingBehaviorAttribute httpBindingBehaviorAttribute = customTypeDescriptor.GetAttributes().OfType<HttpBindingBehaviorAttribute>().SingleOrDefault<HttpBindingBehaviorAttribute>();
			foreach (object obj in properties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				string name = propertyDescriptor.Name;
				ModelMetadata metadata = bindingContext.PropertyMetadata[name];
				ModelValidator modelValidator = (from v in actionContext.GetValidators(metadata)
				where v.IsRequired
				select v).FirstOrDefault<ModelValidator>();
				requiredValidators[name] = modelValidator;
				HttpBindingBehaviorAttribute httpBindingBehaviorAttribute2 = propertyDescriptor.Attributes.OfType<HttpBindingBehaviorAttribute>().SingleOrDefault<HttpBindingBehaviorAttribute>();
				HttpBindingBehaviorAttribute httpBindingBehaviorAttribute3 = httpBindingBehaviorAttribute2 ?? httpBindingBehaviorAttribute;
				if (httpBindingBehaviorAttribute3 != null)
				{
					switch (httpBindingBehaviorAttribute3.Behavior)
					{
					case HttpBindingBehavior.Never:
						skipProperties.Add(name);
						break;
					case HttpBindingBehavior.Required:
						requiredProperties.Add(name);
						break;
					}
				}
				else if (modelValidator != null)
				{
					requiredProperties.Add(name);
				}
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00016A18 File Offset: 0x00014C18
		internal void ProcessDto(HttpActionContext actionContext, ModelBindingContext bindingContext, ComplexModelDto dto)
		{
			HashSet<string> first;
			Dictionary<string, ModelValidator> dictionary;
			HashSet<string> hashSet;
			MutableObjectModelBinder.GetRequiredPropertiesCollection(actionContext, bindingContext, out first, out dictionary, out hashSet);
			HashSet<string> hashSet2 = new HashSet<string>(first.Except(from r in dto.Results
			select r.Key.PropertyName));
			foreach (string text in hashSet2)
			{
				string key = ModelBindingHelper.CreatePropertyModelName(bindingContext.ValidationNode.ModelStateKey, text);
				bindingContext.ModelState.AddModelError(key, Error.Format(SRResources.MissingRequiredMember, new object[]
				{
					text
				}));
			}
			foreach (KeyValuePair<ModelMetadata, ComplexModelDtoResult> keyValuePair in dto.Results)
			{
				ModelMetadata key2 = keyValuePair.Key;
				ComplexModelDtoResult value = keyValuePair.Value;
				if (value != null)
				{
					this.SetProperty(actionContext, bindingContext, key2, value, dictionary[key2.PropertyName]);
					bindingContext.ValidationNode.ChildNodes.Add(value.ValidationNode);
				}
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00016B60 File Offset: 0x00014D60
		protected virtual void SetProperty(HttpActionContext actionContext, ModelBindingContext bindingContext, ModelMetadata propertyMetadata, ComplexModelDtoResult dtoResult, ModelValidator requiredValidator)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptorHelper.Get(bindingContext.ModelType).GetProperties().Find(propertyMetadata.PropertyName, true);
			if (propertyDescriptor == null || propertyDescriptor.IsReadOnly)
			{
				return;
			}
			object obj = dtoResult.Model ?? MutableObjectModelBinder.GetPropertyDefaultValue(propertyDescriptor);
			propertyMetadata.Model = obj;
			if (obj == null)
			{
				string modelStateKey = dtoResult.ValidationNode.ModelStateKey;
				if (bindingContext.ModelState.IsValidField(modelStateKey) && requiredValidator != null)
				{
					foreach (ModelValidationResult modelValidationResult in requiredValidator.Validate(propertyMetadata, bindingContext.Model))
					{
						bindingContext.ModelState.AddModelError(modelStateKey, modelValidationResult.Message);
					}
				}
			}
			if (obj == null)
			{
				if (!TypeHelper.TypeAllowsNullValue(propertyDescriptor.PropertyType))
				{
					goto IL_FB;
				}
			}
			try
			{
				propertyDescriptor.SetValue(bindingContext.Model, obj);
				return;
			}
			catch (Exception exception)
			{
				string modelStateKey2 = dtoResult.ValidationNode.ModelStateKey;
				if (bindingContext.ModelState.IsValidField(modelStateKey2))
				{
					bindingContext.ModelState.AddModelError(modelStateKey2, exception);
				}
				return;
			}
			IL_FB:
			string modelStateKey3 = dtoResult.ValidationNode.ModelStateKey;
			if (bindingContext.ModelState.IsValidField(modelStateKey3))
			{
				dtoResult.ValidationNode.Validated += MutableObjectModelBinder.CreateNullCheckFailedHandler(propertyMetadata, obj);
			}
		}
	}
}
