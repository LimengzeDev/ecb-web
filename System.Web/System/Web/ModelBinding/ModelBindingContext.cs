using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000640 RID: 1600
	public class ModelBindingContext
	{
		// Token: 0x06004F37 RID: 20279 RVA: 0x001130E5 File Offset: 0x001112E5
		public ModelBindingContext() : this(null)
		{
			this.ValidateRequest = true;
		}

		// Token: 0x06004F38 RID: 20280 RVA: 0x001130F5 File Offset: 0x001112F5
		public ModelBindingContext(ModelBindingContext bindingContext)
		{
			if (bindingContext != null)
			{
				this.ModelBinderProviders = bindingContext.ModelBinderProviders;
				this.ModelState = bindingContext.ModelState;
				this.ValueProvider = bindingContext.ValueProvider;
				this.ValidateRequest = bindingContext.ValidateRequest;
			}
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06004F39 RID: 20281 RVA: 0x00113130 File Offset: 0x00111330
		// (set) Token: 0x06004F3A RID: 20282 RVA: 0x00113143 File Offset: 0x00111343
		public object Model
		{
			get
			{
				this.EnsureModelMetadata();
				return this.ModelMetadata.Model;
			}
			set
			{
				this.EnsureModelMetadata();
				this.ModelMetadata.Model = value;
			}
		}

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06004F3B RID: 20283 RVA: 0x00113157 File Offset: 0x00111357
		// (set) Token: 0x06004F3C RID: 20284 RVA: 0x00113172 File Offset: 0x00111372
		public ModelBinderProviderCollection ModelBinderProviders
		{
			get
			{
				if (this._modelBinderProviders == null)
				{
					this._modelBinderProviders = System.Web.ModelBinding.ModelBinderProviders.Providers;
				}
				return this._modelBinderProviders;
			}
			set
			{
				this._modelBinderProviders = value;
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06004F3D RID: 20285 RVA: 0x0011317B File Offset: 0x0011137B
		// (set) Token: 0x06004F3E RID: 20286 RVA: 0x00113183 File Offset: 0x00111383
		public ModelMetadata ModelMetadata
		{
			get
			{
				return this._modelMetadata;
			}
			set
			{
				this._modelMetadata = value;
			}
		}

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06004F3F RID: 20287 RVA: 0x0011318C File Offset: 0x0011138C
		// (set) Token: 0x06004F40 RID: 20288 RVA: 0x001131A7 File Offset: 0x001113A7
		public string ModelName
		{
			get
			{
				if (this._modelName == null)
				{
					this._modelName = string.Empty;
				}
				return this._modelName;
			}
			set
			{
				this._modelName = value;
			}
		}

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06004F41 RID: 20289 RVA: 0x001131B0 File Offset: 0x001113B0
		// (set) Token: 0x06004F42 RID: 20290 RVA: 0x001131B8 File Offset: 0x001113B8
		public bool ValidateRequest { get; set; }

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06004F43 RID: 20291 RVA: 0x001131C1 File Offset: 0x001113C1
		// (set) Token: 0x06004F44 RID: 20292 RVA: 0x001131DC File Offset: 0x001113DC
		public ModelStateDictionary ModelState
		{
			get
			{
				if (this._modelState == null)
				{
					this._modelState = new ModelStateDictionary();
				}
				return this._modelState;
			}
			set
			{
				this._modelState = value;
			}
		}

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06004F45 RID: 20293 RVA: 0x001131E5 File Offset: 0x001113E5
		public Type ModelType
		{
			get
			{
				this.EnsureModelMetadata();
				return this.ModelMetadata.ModelType;
			}
		}

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06004F46 RID: 20294 RVA: 0x001131F8 File Offset: 0x001113F8
		public IDictionary<string, ModelMetadata> PropertyMetadata
		{
			get
			{
				if (this._propertyMetadata == null)
				{
					this._propertyMetadata = this.ModelMetadata.Properties.ToDictionary((ModelMetadata m) => m.PropertyName, StringComparer.OrdinalIgnoreCase);
				}
				return this._propertyMetadata;
			}
		}

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06004F47 RID: 20295 RVA: 0x0011324D File Offset: 0x0011144D
		// (set) Token: 0x06004F48 RID: 20296 RVA: 0x00113274 File Offset: 0x00111474
		public ModelValidationNode ValidationNode
		{
			get
			{
				if (this._validationNode == null)
				{
					this._validationNode = new ModelValidationNode(this.ModelMetadata, this.ModelName);
				}
				return this._validationNode;
			}
			set
			{
				this._validationNode = value;
			}
		}

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06004F49 RID: 20297 RVA: 0x0011327D File Offset: 0x0011147D
		// (set) Token: 0x06004F4A RID: 20298 RVA: 0x00113285 File Offset: 0x00111485
		public IValueProvider ValueProvider
		{
			get
			{
				return this._valueProvider;
			}
			set
			{
				this._valueProvider = value;
			}
		}

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06004F4B RID: 20299 RVA: 0x0011328E File Offset: 0x0011148E
		internal IUnvalidatedValueProvider UnvalidatedValueProvider
		{
			get
			{
				return (this.ValueProvider as IUnvalidatedValueProvider) ?? new ModelBindingContext.UnvalidatedValueProviderWrapper(this.ValueProvider);
			}
		}

		// Token: 0x06004F4C RID: 20300 RVA: 0x001132AA File Offset: 0x001114AA
		private void EnsureModelMetadata()
		{
			if (this.ModelMetadata == null)
			{
				throw Error.ModelBindingContext_ModelMetadataMustBeSet();
			}
		}

		// Token: 0x04002A66 RID: 10854
		private ModelBinderProviderCollection _modelBinderProviders;

		// Token: 0x04002A67 RID: 10855
		private ModelMetadata _modelMetadata;

		// Token: 0x04002A68 RID: 10856
		private string _modelName;

		// Token: 0x04002A69 RID: 10857
		private ModelStateDictionary _modelState;

		// Token: 0x04002A6A RID: 10858
		private Dictionary<string, ModelMetadata> _propertyMetadata;

		// Token: 0x04002A6B RID: 10859
		private ModelValidationNode _validationNode;

		// Token: 0x04002A6C RID: 10860
		private IValueProvider _valueProvider;

		// Token: 0x02000A1E RID: 2590
		private sealed class UnvalidatedValueProviderWrapper : IValueProvider, IUnvalidatedValueProvider
		{
			// Token: 0x06006E06 RID: 28166 RVA: 0x00188DAD File Offset: 0x00186FAD
			public UnvalidatedValueProviderWrapper(IValueProvider backingProvider)
			{
				this._backingProvider = backingProvider;
			}

			// Token: 0x06006E07 RID: 28167 RVA: 0x00188DBC File Offset: 0x00186FBC
			public ValueProviderResult GetValue(string key, bool skipValidation)
			{
				return this.GetValue(key);
			}

			// Token: 0x06006E08 RID: 28168 RVA: 0x00188DC5 File Offset: 0x00186FC5
			public bool ContainsPrefix(string prefix)
			{
				return this._backingProvider.ContainsPrefix(prefix);
			}

			// Token: 0x06006E09 RID: 28169 RVA: 0x00188DD3 File Offset: 0x00186FD3
			public ValueProviderResult GetValue(string key)
			{
				return this._backingProvider.GetValue(key);
			}

			// Token: 0x04003AA8 RID: 15016
			private readonly IValueProvider _backingProvider;
		}
	}
}
