using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000BA RID: 186
	public class ModelBindingContext
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x000102CF File Offset: 0x0000E4CF
		public ModelBindingContext() : this(null)
		{
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000102D8 File Offset: 0x0000E4D8
		public ModelBindingContext(ModelBindingContext bindingContext)
		{
			if (bindingContext != null)
			{
				this.ModelState = bindingContext.ModelState;
				this.ValueProvider = bindingContext.ValueProvider;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x000102FB File Offset: 0x0000E4FB
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0001030E File Offset: 0x0000E50E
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

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00010322 File Offset: 0x0000E522
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0001032A File Offset: 0x0000E52A
		public ModelMetadata ModelMetadata { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00010333 File Offset: 0x0000E533
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001034E File Offset: 0x0000E54E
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00010357 File Offset: 0x0000E557
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00010372 File Offset: 0x0000E572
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0001037B File Offset: 0x0000E57B
		public Type ModelType
		{
			get
			{
				this.EnsureModelMetadata();
				return this.ModelMetadata.ModelType;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00010398 File Offset: 0x0000E598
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x000103EB File Offset: 0x0000E5EB
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00010412 File Offset: 0x0000E612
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

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0001041B File Offset: 0x0000E61B
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00010423 File Offset: 0x0000E623
		public IValueProvider ValueProvider { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0001042C File Offset: 0x0000E62C
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00010434 File Offset: 0x0000E634
		public bool FallbackToEmptyPrefix { get; set; }

		// Token: 0x06000441 RID: 1089 RVA: 0x0001043D File Offset: 0x0000E63D
		private void EnsureModelMetadata()
		{
			if (this.ModelMetadata == null)
			{
				throw Error.InvalidOperation(SRResources.ModelBindingContext_ModelMetadataMustBeSet, new object[0]);
			}
		}

		// Token: 0x04000148 RID: 328
		private string _modelName;

		// Token: 0x04000149 RID: 329
		private ModelStateDictionary _modelState;

		// Token: 0x0400014A RID: 330
		private Dictionary<string, ModelMetadata> _propertyMetadata;

		// Token: 0x0400014B RID: 331
		private ModelValidationNode _validationNode;
	}
}
