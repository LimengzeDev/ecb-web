using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000659 RID: 1625
	public class ModelMetadata
	{
		// Token: 0x06004FCA RID: 20426 RVA: 0x0011486C File Offset: 0x00112A6C
		public ModelMetadata(ModelMetadataProvider provider, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			this.Provider = provider;
			this._containerType = containerType;
			this._isRequired = !TypeHelpers.TypeAllowsNullValue(modelType);
			this._modelAccessor = modelAccessor;
			this._modelType = modelType;
			this._propertyName = propertyName;
		}

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06004FCB RID: 20427 RVA: 0x0011490E File Offset: 0x00112B0E
		public virtual Dictionary<string, object> AdditionalValues
		{
			get
			{
				return this._additionalValues;
			}
		}

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06004FCC RID: 20428 RVA: 0x00114916 File Offset: 0x00112B16
		public Type ContainerType
		{
			get
			{
				return this._containerType;
			}
		}

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06004FCD RID: 20429 RVA: 0x0011491E File Offset: 0x00112B1E
		// (set) Token: 0x06004FCE RID: 20430 RVA: 0x00114926 File Offset: 0x00112B26
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				return this._convertEmptyStringToNull;
			}
			set
			{
				this._convertEmptyStringToNull = value;
			}
		}

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06004FCF RID: 20431 RVA: 0x0011492F File Offset: 0x00112B2F
		// (set) Token: 0x06004FD0 RID: 20432 RVA: 0x00114937 File Offset: 0x00112B37
		public virtual string DataTypeName { get; set; }

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06004FD1 RID: 20433 RVA: 0x00114940 File Offset: 0x00112B40
		// (set) Token: 0x06004FD2 RID: 20434 RVA: 0x00114948 File Offset: 0x00112B48
		public virtual string Description { get; set; }

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06004FD3 RID: 20435 RVA: 0x00114951 File Offset: 0x00112B51
		// (set) Token: 0x06004FD4 RID: 20436 RVA: 0x00114959 File Offset: 0x00112B59
		public virtual string DisplayFormatString { get; set; }

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06004FD5 RID: 20437 RVA: 0x00114962 File Offset: 0x00112B62
		// (set) Token: 0x06004FD6 RID: 20438 RVA: 0x0011496A File Offset: 0x00112B6A
		public virtual string DisplayName { get; set; }

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06004FD7 RID: 20439 RVA: 0x00114973 File Offset: 0x00112B73
		// (set) Token: 0x06004FD8 RID: 20440 RVA: 0x0011497B File Offset: 0x00112B7B
		public virtual string EditFormatString { get; set; }

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06004FD9 RID: 20441 RVA: 0x00114984 File Offset: 0x00112B84
		// (set) Token: 0x06004FDA RID: 20442 RVA: 0x0011498C File Offset: 0x00112B8C
		public virtual bool HideSurroundingHtml { get; set; }

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x06004FDB RID: 20443 RVA: 0x00114995 File Offset: 0x00112B95
		public virtual bool IsComplexType
		{
			get
			{
				return !TypeDescriptor.GetConverter(this.ModelType).CanConvertFrom(typeof(string));
			}
		}

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x06004FDC RID: 20444 RVA: 0x001149B4 File Offset: 0x00112BB4
		public bool IsNullableValueType
		{
			get
			{
				return TypeHelpers.IsNullableValueType(this.ModelType);
			}
		}

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x06004FDD RID: 20445 RVA: 0x001149C1 File Offset: 0x00112BC1
		// (set) Token: 0x06004FDE RID: 20446 RVA: 0x001149C9 File Offset: 0x00112BC9
		public virtual bool IsReadOnly { get; set; }

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x06004FDF RID: 20447 RVA: 0x001149D2 File Offset: 0x00112BD2
		// (set) Token: 0x06004FE0 RID: 20448 RVA: 0x001149DA File Offset: 0x00112BDA
		public virtual bool IsRequired
		{
			get
			{
				return this._isRequired;
			}
			set
			{
				this._isRequired = value;
			}
		}

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06004FE1 RID: 20449 RVA: 0x001149E3 File Offset: 0x00112BE3
		// (set) Token: 0x06004FE2 RID: 20450 RVA: 0x00114A0B File Offset: 0x00112C0B
		public object Model
		{
			get
			{
				if (this._modelAccessor != null)
				{
					this._model = this._modelAccessor();
					this._modelAccessor = null;
				}
				return this._model;
			}
			set
			{
				this._model = value;
				this._modelAccessor = null;
				this._properties = null;
				this._realModelType = null;
			}
		}

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06004FE3 RID: 20451 RVA: 0x00114A29 File Offset: 0x00112C29
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x06004FE4 RID: 20452 RVA: 0x00114A31 File Offset: 0x00112C31
		// (set) Token: 0x06004FE5 RID: 20453 RVA: 0x00114A39 File Offset: 0x00112C39
		public virtual string NullDisplayText { get; set; }

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x06004FE6 RID: 20454 RVA: 0x00114A42 File Offset: 0x00112C42
		// (set) Token: 0x06004FE7 RID: 20455 RVA: 0x00114A4A File Offset: 0x00112C4A
		public virtual int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x06004FE8 RID: 20456 RVA: 0x00114A54 File Offset: 0x00112C54
		public virtual IEnumerable<ModelMetadata> Properties
		{
			get
			{
				if (this._properties == null)
				{
					this._properties = from m in this.Provider.GetMetadataForProperties(this.Model, this.RealModelType)
					orderby m.Order
					select m;
				}
				return this._properties;
			}
		}

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x06004FE9 RID: 20457 RVA: 0x00114AB0 File Offset: 0x00112CB0
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x06004FEA RID: 20458 RVA: 0x00114AB8 File Offset: 0x00112CB8
		// (set) Token: 0x06004FEB RID: 20459 RVA: 0x00114AC0 File Offset: 0x00112CC0
		protected ModelMetadataProvider Provider { get; set; }

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x06004FEC RID: 20460 RVA: 0x00114ACC File Offset: 0x00112CCC
		internal Type RealModelType
		{
			get
			{
				if (this._realModelType == null)
				{
					this._realModelType = this.ModelType;
					if (this.Model != null && !TypeHelpers.IsNullableValueType(this.ModelType))
					{
						this._realModelType = this.Model.GetType();
					}
				}
				return this._realModelType;
			}
		}

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x06004FED RID: 20461 RVA: 0x00114B1F File Offset: 0x00112D1F
		// (set) Token: 0x06004FEE RID: 20462 RVA: 0x00114B27 File Offset: 0x00112D27
		public virtual bool RequestValidationEnabled
		{
			get
			{
				return this._requestValidationEnabled;
			}
			set
			{
				this._requestValidationEnabled = value;
			}
		}

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x06004FEF RID: 20463 RVA: 0x00114B30 File Offset: 0x00112D30
		// (set) Token: 0x06004FF0 RID: 20464 RVA: 0x00114B38 File Offset: 0x00112D38
		public virtual string ShortDisplayName { get; set; }

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x06004FF1 RID: 20465 RVA: 0x00114B41 File Offset: 0x00112D41
		// (set) Token: 0x06004FF2 RID: 20466 RVA: 0x00114B49 File Offset: 0x00112D49
		public virtual bool ShowForDisplay
		{
			get
			{
				return this._showForDisplay;
			}
			set
			{
				this._showForDisplay = value;
			}
		}

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x06004FF3 RID: 20467 RVA: 0x00114B52 File Offset: 0x00112D52
		// (set) Token: 0x06004FF4 RID: 20468 RVA: 0x00114B5A File Offset: 0x00112D5A
		public virtual bool ShowForEdit
		{
			get
			{
				return this._showForEdit;
			}
			set
			{
				this._showForEdit = value;
			}
		}

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x06004FF5 RID: 20469 RVA: 0x00114B63 File Offset: 0x00112D63
		// (set) Token: 0x06004FF6 RID: 20470 RVA: 0x00114B7F File Offset: 0x00112D7F
		public virtual string SimpleDisplayText
		{
			get
			{
				if (this._simpleDisplayText == null)
				{
					this._simpleDisplayText = this.GetSimpleDisplayText();
				}
				return this._simpleDisplayText;
			}
			set
			{
				this._simpleDisplayText = value;
			}
		}

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x06004FF7 RID: 20471 RVA: 0x00114B88 File Offset: 0x00112D88
		// (set) Token: 0x06004FF8 RID: 20472 RVA: 0x00114B90 File Offset: 0x00112D90
		public virtual string TemplateHint { get; set; }

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x06004FF9 RID: 20473 RVA: 0x00114B99 File Offset: 0x00112D99
		// (set) Token: 0x06004FFA RID: 20474 RVA: 0x00114BA1 File Offset: 0x00112DA1
		public virtual string Watermark { get; set; }

		// Token: 0x06004FFB RID: 20475 RVA: 0x00114BAA File Offset: 0x00112DAA
		public string GetDisplayName()
		{
			string result;
			if ((result = this.DisplayName) == null)
			{
				result = (this.PropertyName ?? this.ModelType.Name);
			}
			return result;
		}

		// Token: 0x06004FFC RID: 20476 RVA: 0x00114BCB File Offset: 0x00112DCB
		private static ModelMetadata GetMetadataFromProvider(Func<object> modelAccessor, Type modelType, string propertyName, Type containerType, ModelMetadataProvider metadataProvider)
		{
			metadataProvider = (metadataProvider ?? ModelMetadataProviders.Current);
			if (containerType != null && !string.IsNullOrEmpty(propertyName))
			{
				return metadataProvider.GetMetadataForProperty(modelAccessor, containerType, propertyName);
			}
			return metadataProvider.GetMetadataForType(modelAccessor, modelType);
		}

		// Token: 0x06004FFD RID: 20477 RVA: 0x00114C00 File Offset: 0x00112E00
		protected virtual string GetSimpleDisplayText()
		{
			if (this.Model == null)
			{
				return this.NullDisplayText;
			}
			string text = Convert.ToString(this.Model, CultureInfo.CurrentCulture);
			if (text == null)
			{
				return string.Empty;
			}
			if (!text.Equals(this.Model.GetType().FullName, StringComparison.Ordinal))
			{
				return text;
			}
			ModelMetadata modelMetadata = this.Properties.FirstOrDefault<ModelMetadata>();
			if (modelMetadata == null)
			{
				return string.Empty;
			}
			if (modelMetadata.Model == null)
			{
				return modelMetadata.NullDisplayText;
			}
			return Convert.ToString(modelMetadata.Model, CultureInfo.CurrentCulture);
		}

		// Token: 0x06004FFE RID: 20478 RVA: 0x00114C85 File Offset: 0x00112E85
		public virtual IEnumerable<ModelValidator> GetValidators(ModelBindingExecutionContext context)
		{
			return ModelValidatorProviders.Providers.GetValidators(this, context);
		}

		// Token: 0x04002A90 RID: 10896
		public const int DefaultOrder = 10000;

		// Token: 0x04002A91 RID: 10897
		private Dictionary<string, object> _additionalValues = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002A92 RID: 10898
		private readonly Type _containerType;

		// Token: 0x04002A93 RID: 10899
		private bool _convertEmptyStringToNull = true;

		// Token: 0x04002A94 RID: 10900
		private bool _isRequired;

		// Token: 0x04002A95 RID: 10901
		private object _model;

		// Token: 0x04002A96 RID: 10902
		private Func<object> _modelAccessor;

		// Token: 0x04002A97 RID: 10903
		private readonly Type _modelType;

		// Token: 0x04002A98 RID: 10904
		private int _order = 10000;

		// Token: 0x04002A99 RID: 10905
		private IEnumerable<ModelMetadata> _properties;

		// Token: 0x04002A9A RID: 10906
		private readonly string _propertyName;

		// Token: 0x04002A9B RID: 10907
		private Type _realModelType;

		// Token: 0x04002A9C RID: 10908
		private bool _requestValidationEnabled = true;

		// Token: 0x04002A9D RID: 10909
		private bool _showForDisplay = true;

		// Token: 0x04002A9E RID: 10910
		private bool _showForEdit = true;

		// Token: 0x04002A9F RID: 10911
		private string _simpleDisplayText;
	}
}
