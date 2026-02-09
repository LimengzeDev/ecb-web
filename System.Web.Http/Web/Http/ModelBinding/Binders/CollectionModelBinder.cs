using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000AE RID: 174
	public class CollectionModelBinder<TElement> : IModelBinder
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x0000FB80 File Offset: 0x0000DD80
		private static List<TElement> BindComplexCollection(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			string key = ModelBindingHelper.CreatePropertyModelName(bindingContext.ModelName, "index");
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(key);
			IEnumerable<string> indexNamesFromValueProviderResult = CollectionModelBinderUtil.GetIndexNamesFromValueProviderResult(value);
			return CollectionModelBinder<TElement>.BindComplexCollectionFromIndexes(actionContext, bindingContext, indexNamesFromValueProviderResult);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000FBBC File Offset: 0x0000DDBC
		internal static List<TElement> BindComplexCollectionFromIndexes(HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<string> indexNames)
		{
			bool flag;
			if (indexNames != null)
			{
				flag = true;
			}
			else
			{
				flag = false;
				indexNames = CollectionModelBinderUtil.GetZeroBasedIndexes();
			}
			List<TElement> list = new List<TElement>();
			foreach (string index in indexNames)
			{
				string modelName = ModelBindingHelper.CreateIndexModelName(bindingContext.ModelName, index);
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = actionContext.GetMetadataProvider().GetMetadataForType(null, typeof(TElement)),
					ModelName = modelName
				};
				bool flag2 = false;
				object model = null;
				if (actionContext.Bind(modelBindingContext))
				{
					flag2 = true;
					model = modelBindingContext.Model;
					bindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				}
				if (!flag2 && !flag)
				{
					break;
				}
				list.Add(ModelBindingHelper.CastOrDefault<TElement>(model));
			}
			return list;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000FCA4 File Offset: 0x0000DEA4
		public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext);
			if (!bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return false;
			}
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
			List<TElement> newCollection = (value != null) ? CollectionModelBinder<TElement>.BindSimpleCollection(actionContext, bindingContext, value.RawValue, value.Culture) : CollectionModelBinder<TElement>.BindComplexCollection(actionContext, bindingContext);
			return this.CreateOrReplaceCollection(actionContext, bindingContext, newCollection);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000FD0C File Offset: 0x0000DF0C
		internal static List<TElement> BindSimpleCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, object rawValue, CultureInfo culture)
		{
			if (rawValue == null)
			{
				return null;
			}
			List<TElement> list = new List<TElement>();
			object[] array = ModelBindingHelper.RawValueToObjectArray(rawValue);
			foreach (object rawValue2 in array)
			{
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = actionContext.GetMetadataProvider().GetMetadataForType(null, typeof(TElement)),
					ModelName = bindingContext.ModelName,
					ValueProvider = new CompositeValueProvider
					{
						new ElementalValueProvider(bindingContext.ModelName, rawValue2, culture),
						bindingContext.ValueProvider
					}
				};
				object model = null;
				if (actionContext.Bind(modelBindingContext))
				{
					model = modelBindingContext.Model;
					bindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				}
				list.Add(ModelBindingHelper.CastOrDefault<TElement>(model));
			}
			return list;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000FDF2 File Offset: 0x0000DFF2
		protected virtual bool CreateOrReplaceCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
		{
			CollectionModelBinderUtil.CreateOrReplaceCollection<TElement>(bindingContext, newCollection, () => new List<TElement>());
			return true;
		}
	}
}
