using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Validation
{
	// Token: 0x020000EA RID: 234
	public class DefaultBodyModelValidator : IBodyModelValidator
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x000156C4 File Offset: 0x000138C4
		public bool Validate(object model, Type type, ModelMetadataProvider metadataProvider, HttpActionContext actionContext, string keyPrefix)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (metadataProvider == null)
			{
				throw Error.ArgumentNull("metadataProvider");
			}
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (model != null && MediaTypeFormatterCollection.IsTypeExcludedFromValidation(model.GetType()))
			{
				return true;
			}
			ModelValidatorProvider[] array = actionContext.GetValidatorProviders().ToArray<ModelValidatorProvider>();
			if (array == null || array.Length == 0)
			{
				return true;
			}
			ModelMetadata metadataForType = metadataProvider.GetMetadataForType(() => model, type);
			DefaultBodyModelValidator.ValidationContext validationContext = new DefaultBodyModelValidator.ValidationContext
			{
				MetadataProvider = metadataProvider,
				ActionContext = actionContext,
				ValidatorCache = actionContext.GetValidatorCache(),
				ModelState = actionContext.ModelState,
				Visited = new HashSet<object>(),
				KeyBuilders = new Stack<DefaultBodyModelValidator.IKeyBuilder>(),
				RootPrefix = keyPrefix
			};
			object container = null;
			return this.ValidateNodeAndChildren(metadataForType, validationContext, container);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000157B8 File Offset: 0x000139B8
		private bool ValidateNodeAndChildren(ModelMetadata metadata, DefaultBodyModelValidator.ValidationContext validationContext, object container)
		{
			object model = metadata.Model;
			if (model == null || TypeHelper.IsSimpleType(model.GetType()))
			{
				return DefaultBodyModelValidator.ShallowValidate(metadata, validationContext, container);
			}
			if (validationContext.Visited.Contains(model))
			{
				return true;
			}
			validationContext.Visited.Add(model);
			IEnumerable enumerable = model as IEnumerable;
			bool flag;
			if (enumerable == null)
			{
				flag = this.ValidateProperties(metadata, validationContext);
			}
			else
			{
				flag = this.ValidateElements(enumerable, validationContext);
			}
			if (flag)
			{
				flag = DefaultBodyModelValidator.ShallowValidate(metadata, validationContext, container);
			}
			validationContext.Visited.Remove(model);
			return flag;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001583C File Offset: 0x00013A3C
		private bool ValidateProperties(ModelMetadata metadata, DefaultBodyModelValidator.ValidationContext validationContext)
		{
			bool result = true;
			DefaultBodyModelValidator.PropertyScope propertyScope = new DefaultBodyModelValidator.PropertyScope();
			validationContext.KeyBuilders.Push(propertyScope);
			foreach (ModelMetadata modelMetadata in validationContext.MetadataProvider.GetMetadataForProperties(metadata.Model, metadata.RealModelType))
			{
				propertyScope.PropertyName = modelMetadata.PropertyName;
				if (!this.ValidateNodeAndChildren(modelMetadata, validationContext, metadata.Model))
				{
					result = false;
				}
			}
			validationContext.KeyBuilders.Pop();
			return result;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000158D4 File Offset: 0x00013AD4
		private bool ValidateElements(IEnumerable model, DefaultBodyModelValidator.ValidationContext validationContext)
		{
			bool result = true;
			Type elementType = DefaultBodyModelValidator.GetElementType(model.GetType());
			ModelMetadata metadataForType = validationContext.MetadataProvider.GetMetadataForType(null, elementType);
			DefaultBodyModelValidator.ElementScope elementScope = new DefaultBodyModelValidator.ElementScope
			{
				Index = 0
			};
			validationContext.KeyBuilders.Push(elementScope);
			foreach (object model2 in model)
			{
				metadataForType.Model = model2;
				if (!this.ValidateNodeAndChildren(metadataForType, validationContext, model))
				{
					result = false;
				}
				elementScope.Index++;
			}
			validationContext.KeyBuilders.Pop();
			return result;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00015990 File Offset: 0x00013B90
		private static bool ShallowValidate(ModelMetadata metadata, DefaultBodyModelValidator.ValidationContext validationContext, object container)
		{
			bool result = true;
			string text = null;
			foreach (ModelValidator modelValidator in validationContext.ActionContext.GetValidators(metadata, validationContext.ValidatorCache))
			{
				foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(metadata, container))
				{
					if (text == null)
					{
						text = validationContext.RootPrefix;
						foreach (DefaultBodyModelValidator.IKeyBuilder keyBuilder in validationContext.KeyBuilders.Reverse<DefaultBodyModelValidator.IKeyBuilder>())
						{
							text = keyBuilder.AppendTo(text);
						}
						if (!validationContext.ModelState.IsValidField(text))
						{
							return false;
						}
					}
					validationContext.ModelState.AddModelError(text, modelValidationResult.Message);
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00015AAC File Offset: 0x00013CAC
		private static Type GetElementType(Type type)
		{
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(IEnumerable<>))
				{
					return type2.GetGenericArguments()[0];
				}
			}
			return typeof(object);
		}

		// Token: 0x020000EB RID: 235
		private interface IKeyBuilder
		{
			// Token: 0x060005F3 RID: 1523
			string AppendTo(string prefix);
		}

		// Token: 0x020000EC RID: 236
		private class PropertyScope : DefaultBodyModelValidator.IKeyBuilder
		{
			// Token: 0x1700016B RID: 363
			// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00015B1F File Offset: 0x00013D1F
			// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00015B27 File Offset: 0x00013D27
			public string PropertyName { get; set; }

			// Token: 0x060005F6 RID: 1526 RVA: 0x00015B30 File Offset: 0x00013D30
			public string AppendTo(string prefix)
			{
				return ModelBindingHelper.CreatePropertyModelName(prefix, this.PropertyName);
			}
		}

		// Token: 0x020000ED RID: 237
		private class ElementScope : DefaultBodyModelValidator.IKeyBuilder
		{
			// Token: 0x1700016C RID: 364
			// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00015B46 File Offset: 0x00013D46
			// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00015B4E File Offset: 0x00013D4E
			public int Index { get; set; }

			// Token: 0x060005FA RID: 1530 RVA: 0x00015B57 File Offset: 0x00013D57
			public string AppendTo(string prefix)
			{
				return ModelBindingHelper.CreateIndexModelName(prefix, this.Index);
			}
		}

		// Token: 0x020000EE RID: 238
		private class ValidationContext
		{
			// Token: 0x1700016D RID: 365
			// (get) Token: 0x060005FC RID: 1532 RVA: 0x00015B6D File Offset: 0x00013D6D
			// (set) Token: 0x060005FD RID: 1533 RVA: 0x00015B75 File Offset: 0x00013D75
			public ModelMetadataProvider MetadataProvider { get; set; }

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x060005FE RID: 1534 RVA: 0x00015B7E File Offset: 0x00013D7E
			// (set) Token: 0x060005FF RID: 1535 RVA: 0x00015B86 File Offset: 0x00013D86
			public HttpActionContext ActionContext { get; set; }

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000600 RID: 1536 RVA: 0x00015B8F File Offset: 0x00013D8F
			// (set) Token: 0x06000601 RID: 1537 RVA: 0x00015B97 File Offset: 0x00013D97
			public IModelValidatorCache ValidatorCache { get; set; }

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000602 RID: 1538 RVA: 0x00015BA0 File Offset: 0x00013DA0
			// (set) Token: 0x06000603 RID: 1539 RVA: 0x00015BA8 File Offset: 0x00013DA8
			public ModelStateDictionary ModelState { get; set; }

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000604 RID: 1540 RVA: 0x00015BB1 File Offset: 0x00013DB1
			// (set) Token: 0x06000605 RID: 1541 RVA: 0x00015BB9 File Offset: 0x00013DB9
			public HashSet<object> Visited { get; set; }

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000606 RID: 1542 RVA: 0x00015BC2 File Offset: 0x00013DC2
			// (set) Token: 0x06000607 RID: 1543 RVA: 0x00015BCA File Offset: 0x00013DCA
			public Stack<DefaultBodyModelValidator.IKeyBuilder> KeyBuilders { get; set; }

			// Token: 0x17000173 RID: 371
			// (get) Token: 0x06000608 RID: 1544 RVA: 0x00015BD3 File Offset: 0x00013DD3
			// (set) Token: 0x06000609 RID: 1545 RVA: 0x00015BDB File Offset: 0x00013DDB
			public string RootPrefix { get; set; }
		}
	}
}
