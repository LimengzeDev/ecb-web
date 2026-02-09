using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security;
using System.Web;
using System.Web.Util;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x0200001C RID: 28
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class ValidationUtility
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00003D01 File Offset: 0x00001F01
		[SecuritySafeCritical]
		public static void EnableDynamicValidation(HttpContext context)
		{
			if (DynamicValidationShimReflectionUtil.Instance != null)
			{
				DynamicValidationShimReflectionUtil.Instance.EnableDynamicValidation(context);
				return;
			}
			ValidationUtility.CollectionReplacer.MakeCollectionsLazy(context);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003D21 File Offset: 0x00001F21
		[SecuritySafeCritical]
		public static bool? IsValidationEnabled(HttpContext context)
		{
			if (DynamicValidationShimReflectionUtil.Instance != null)
			{
				return new bool?(DynamicValidationShimReflectionUtil.Instance.IsValidationEnabled(context));
			}
			return ValidationUtility.CollectionReplacer.IsValidationEnabled(context);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003D48 File Offset: 0x00001F48
		[SecuritySafeCritical]
		public static void GetUnvalidatedCollections(HttpContext context, out Func<NameValueCollection> formGetter, out Func<NameValueCollection> queryStringGetter)
		{
			if (ValidationUtility.IsValidationEnabled(context) == true)
			{
				ValidationUtility.EnableDynamicValidation(context);
			}
			if (DynamicValidationShimReflectionUtil.Instance != null)
			{
				DynamicValidationShimReflectionUtil.Instance.GetUnvalidatedCollections(context, out formGetter, out queryStringGetter);
				return;
			}
			ValidationUtility.UnvalidatedCollections unvalidatedCollections = ValidationUtility.CollectionReplacer.GetUnvalidatedCollections(context);
			formGetter = new Func<NameValueCollection>(unvalidatedCollections.EnsureForm);
			queryStringGetter = new Func<NameValueCollection>(unvalidatedCollections.EnsureQueryString);
		}

		// Token: 0x0200001D RID: 29
		[SecurityCritical]
		private static class CollectionReplacer
		{
			// Token: 0x0600008E RID: 142 RVA: 0x00003DB4 File Offset: 0x00001FB4
			public static void MakeCollectionsLazy(HttpContext context)
			{
				if (context == null || context.Items[ValidationUtility.CollectionReplacer._unvalidatedCollectionsKey] != null)
				{
					return;
				}
				if (ValidationUtility.CollectionReplacer._reflectionUtil == null)
				{
					return;
				}
				HttpRequest request = context.Request;
				request.ValidateInput();
				ValidationUtility.UnvalidatedCollections unvalidatedCollections = new ValidationUtility.UnvalidatedCollections(request);
				context.Items[ValidationUtility.CollectionReplacer._unvalidatedCollectionsKey] = unvalidatedCollections;
				Func<NameValueCollection> getter = () => ValidationUtility.CollectionReplacer._reflectionUtil.GetHttpRequestFormField(request);
				Action<NameValueCollection> setter = delegate(NameValueCollection val)
				{
					ValidationUtility.CollectionReplacer._reflectionUtil.SetHttpRequestFormField(request, val);
				};
				FieldAccessor<NameValueCollection> fieldAccessor = new FieldAccessor<NameValueCollection>(getter, setter);
				Func<NameValueCollection> propertyAccessor = () => request.Form;
				Action<NameValueCollection> storeInUnvalidatedCollection = delegate(NameValueCollection col)
				{
					unvalidatedCollections.Form = col;
				};
				RequestValidationSource validationSource = RequestValidationSource.Form;
				ValidationSourceFlag validationSourceFlag = ValidationSourceFlag.needToValidateForm;
				ValidationUtility.CollectionReplacer.ReplaceCollection(context, fieldAccessor, propertyAccessor, storeInUnvalidatedCollection, validationSource, validationSourceFlag);
				Func<NameValueCollection> getter2 = () => ValidationUtility.CollectionReplacer._reflectionUtil.GetHttpRequestQueryStringField(request);
				Action<NameValueCollection> setter2 = delegate(NameValueCollection val)
				{
					ValidationUtility.CollectionReplacer._reflectionUtil.SetHttpRequestQueryStringField(request, val);
				};
				FieldAccessor<NameValueCollection> fieldAccessor2 = new FieldAccessor<NameValueCollection>(getter2, setter2);
				Func<NameValueCollection> propertyAccessor2 = () => request.QueryString;
				Action<NameValueCollection> storeInUnvalidatedCollection2 = delegate(NameValueCollection col)
				{
					unvalidatedCollections.QueryString = col;
				};
				RequestValidationSource validationSource2 = RequestValidationSource.QueryString;
				ValidationSourceFlag validationSourceFlag2 = ValidationSourceFlag.needToValidateQueryString;
				ValidationUtility.CollectionReplacer.ReplaceCollection(context, fieldAccessor2, propertyAccessor2, storeInUnvalidatedCollection2, validationSource2, validationSourceFlag2);
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00003ED8 File Offset: 0x000020D8
			private static void ReplaceCollection(HttpContext context, FieldAccessor<NameValueCollection> fieldAccessor, Func<NameValueCollection> propertyAccessor, Action<NameValueCollection> storeInUnvalidatedCollection, RequestValidationSource validationSource, ValidationSourceFlag validationSourceFlag)
			{
				HttpRequest request = context.Request;
				Func<bool> getValidationFlag = () => ValidationUtility.CollectionReplacer._reflectionUtil.GetRequestValidationFlag(request, validationSourceFlag);
				Func<bool> func = () => !getValidationFlag();
				Action<bool> setValidationFlag = delegate(bool value)
				{
					ValidationUtility.CollectionReplacer._reflectionUtil.SetRequestValidationFlag(request, validationSourceFlag, value);
				};
				if (fieldAccessor.Value != null && func())
				{
					storeInUnvalidatedCollection(fieldAccessor.Value);
					return;
				}
				NameValueCollection originalBackingCollection = fieldAccessor.Value;
				ValidateStringCallback validateString = ValidationUtility.CollectionReplacer._reflectionUtil.MakeValidateStringCallback(context.Request);
				SimpleValidateStringCallback simpleValidateString = delegate(string value, string key)
				{
					if ((key == null || !key.StartsWith("__", StringComparison.Ordinal)) && !string.IsNullOrEmpty(value))
					{
						validateString(value, key, validationSource);
					}
				};
				Func<NameValueCollection> getActualCollection = delegate()
				{
					fieldAccessor.Value = originalBackingCollection;
					bool obj = getValidationFlag();
					setValidationFlag(false);
					NameValueCollection nameValueCollection2 = propertyAccessor();
					setValidationFlag(obj);
					storeInUnvalidatedCollection(new NameValueCollection(nameValueCollection2));
					return nameValueCollection2;
				};
				Action<NameValueCollection> makeCollectionLazy = delegate(NameValueCollection col)
				{
					simpleValidateString(col[null], null);
					ArrayList nameObjectCollectionEntriesArray = ValidationUtility.CollectionReplacer._reflectionUtil.GetNameObjectCollectionEntriesArray(col);
					LazilyValidatingArrayList array2 = new LazilyValidatingArrayList(nameObjectCollectionEntriesArray, simpleValidateString);
					ValidationUtility.CollectionReplacer._reflectionUtil.SetNameObjectCollectionEntriesArray(col, array2);
					Hashtable nameObjectCollectionEntriesTable = ValidationUtility.CollectionReplacer._reflectionUtil.GetNameObjectCollectionEntriesTable(col);
					LazilyValidatingHashtable table = new LazilyValidatingHashtable(nameObjectCollectionEntriesTable, simpleValidateString);
					ValidationUtility.CollectionReplacer._reflectionUtil.SetNameObjectCollectionEntriesTable(col, table);
				};
				Func<bool> hasValidationFired = func;
				Action disableValidation = delegate()
				{
					setValidationFlag(false);
				};
				Func<int> fillInActualFormContents = delegate()
				{
					NameValueCollection nameValueCollection2 = getActualCollection();
					makeCollectionLazy(nameValueCollection2);
					return nameValueCollection2.Count;
				};
				DeferredCountArrayList array = new DeferredCountArrayList(hasValidationFired, disableValidation, fillInActualFormContents);
				NameValueCollection nameValueCollection = ValidationUtility.CollectionReplacer._reflectionUtil.NewHttpValueCollection();
				ValidationUtility.CollectionReplacer._reflectionUtil.SetNameObjectCollectionEntriesArray(nameValueCollection, array);
				fieldAccessor.Value = nameValueCollection;
			}

			// Token: 0x06000090 RID: 144 RVA: 0x00004024 File Offset: 0x00002224
			public static bool? IsValidationEnabled(HttpContext context)
			{
				if (context == null || context.Request == null || ValidationUtility.CollectionReplacer._reflectionUtil == null)
				{
					return null;
				}
				return new bool?(ValidationUtility.CollectionReplacer._reflectionUtil.GetRequestValidationFlag(context.Request, ValidationSourceFlag.hasValidateInputBeenCalled));
			}

			// Token: 0x06000091 RID: 145 RVA: 0x00004067 File Offset: 0x00002267
			public static ValidationUtility.UnvalidatedCollections GetUnvalidatedCollections(HttpContext context)
			{
				return ((ValidationUtility.UnvalidatedCollections)context.Items[ValidationUtility.CollectionReplacer._unvalidatedCollectionsKey]) ?? new ValidationUtility.UnvalidatedCollections(context.Request);
			}

			// Token: 0x04000051 RID: 81
			private static readonly GranularValidationReflectionUtil _reflectionUtil = GranularValidationReflectionUtil.Instance;

			// Token: 0x04000052 RID: 82
			private static readonly object _unvalidatedCollectionsKey = new object();
		}

		// Token: 0x0200001E RID: 30
		[SecurityCritical]
		private sealed class UnvalidatedCollections
		{
			// Token: 0x06000093 RID: 147 RVA: 0x000040A3 File Offset: 0x000022A3
			public UnvalidatedCollections(HttpRequest request)
			{
				this._request = request;
			}

			// Token: 0x06000094 RID: 148 RVA: 0x000040B4 File Offset: 0x000022B4
			public NameValueCollection EnsureForm()
			{
				NameValueCollection nameValueCollection = null;
				if (this.Form == null)
				{
					nameValueCollection = this._request.Form;
				}
				return this.Form ?? nameValueCollection;
			}

			// Token: 0x06000095 RID: 149 RVA: 0x000040E4 File Offset: 0x000022E4
			public NameValueCollection EnsureQueryString()
			{
				NameValueCollection nameValueCollection = null;
				if (this.QueryString == null)
				{
					nameValueCollection = this._request.QueryString;
				}
				return this.QueryString ?? nameValueCollection;
			}

			// Token: 0x04000053 RID: 83
			private readonly HttpRequest _request;

			// Token: 0x04000054 RID: 84
			public NameValueCollection Form;

			// Token: 0x04000055 RID: 85
			public NameValueCollection QueryString;
		}
	}
}
