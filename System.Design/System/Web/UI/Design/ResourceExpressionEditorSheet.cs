using System;
using System.Collections;
using System.ComponentModel;
using System.Design;
using System.Resources;
using System.Web.Compilation;

namespace System.Web.UI.Design
{
	// Token: 0x02000064 RID: 100
	public class ResourceExpressionEditorSheet : ExpressionEditorSheet
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x000102A4 File Offset: 0x0000E4A4
		public ResourceExpressionEditorSheet(string expression, IServiceProvider serviceProvider) : base(serviceProvider)
		{
			if (!string.IsNullOrEmpty(expression))
			{
				ResourceExpressionEditorSheet.ResourceExpressionFields resourceExpressionFields = ResourceExpressionEditorSheet.ParseExpressionInternal(expression);
				this.ClassKey = resourceExpressionFields.ClassKey;
				this.ResourceKey = resourceExpressionFields.ResourceKey;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000102DF File Offset: 0x0000E4DF
		// (set) Token: 0x060002FA RID: 762 RVA: 0x000102F5 File Offset: 0x0000E4F5
		[DefaultValue("")]
		[SRDescription("ResourceExpressionEditorSheet_ClassKey")]
		public string ClassKey
		{
			get
			{
				if (this._classKey == null)
				{
					return string.Empty;
				}
				return this._classKey;
			}
			set
			{
				this._classKey = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002FB RID: 763 RVA: 0x000102FE File Offset: 0x0000E4FE
		public override bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.ResourceKey);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0001030E File Offset: 0x0000E50E
		// (set) Token: 0x060002FD RID: 765 RVA: 0x00010324 File Offset: 0x0000E524
		[DefaultValue("")]
		[SRDescription("ResourceExpressionEditorSheet_ResourceKey")]
		[TypeConverter(typeof(ResourceExpressionEditorSheet.ResourceKeyTypeConverter))]
		public string ResourceKey
		{
			get
			{
				if (this._resourceKey == null)
				{
					return string.Empty;
				}
				return this._resourceKey;
			}
			set
			{
				this._resourceKey = value;
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00010330 File Offset: 0x0000E530
		public override string GetExpression()
		{
			string empty = string.Empty;
			if (!string.IsNullOrEmpty(this._classKey))
			{
				return this._classKey + ", " + this._resourceKey;
			}
			return this._resourceKey;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00010370 File Offset: 0x0000E570
		private static ResourceExpressionEditorSheet.ResourceExpressionFields ParseExpressionInternal(string expression)
		{
			ResourceExpressionEditorSheet.ResourceExpressionFields resourceExpressionFields = new ResourceExpressionEditorSheet.ResourceExpressionFields();
			int length = expression.Length;
			string[] array = expression.Split(new char[]
			{
				','
			});
			int num = array.Length;
			if (num > 2)
			{
				return null;
			}
			if (num == 1)
			{
				resourceExpressionFields.ResourceKey = array[0].Trim();
			}
			else
			{
				resourceExpressionFields.ClassKey = array[0].Trim();
				resourceExpressionFields.ResourceKey = array[1].Trim();
			}
			return resourceExpressionFields;
		}

		// Token: 0x04000164 RID: 356
		private string _classKey;

		// Token: 0x04000165 RID: 357
		private string _resourceKey;

		// Token: 0x020003B4 RID: 948
		internal class ResourceExpressionFields
		{
			// Token: 0x04001BAF RID: 7087
			internal string ClassKey;

			// Token: 0x04001BB0 RID: 7088
			internal string ResourceKey;
		}

		// Token: 0x020003B5 RID: 949
		private class ResourceKeyTypeConverter : StringConverter
		{
			// Token: 0x06002614 RID: 9748 RVA: 0x000EC670 File Offset: 0x000EA870
			private static ICollection GetResourceKeys(IServiceProvider serviceProvider, string classKey)
			{
				DesignTimeResourceProviderFactory designTimeResourceProviderFactory = ControlDesigner.GetDesignTimeResourceProviderFactory(serviceProvider);
				IResourceProvider resourceProvider;
				if (string.IsNullOrEmpty(classKey))
				{
					resourceProvider = designTimeResourceProviderFactory.CreateDesignTimeLocalResourceProvider(serviceProvider);
				}
				else
				{
					resourceProvider = designTimeResourceProviderFactory.CreateDesignTimeGlobalResourceProvider(serviceProvider, classKey);
				}
				if (resourceProvider != null)
				{
					IResourceReader resourceReader = resourceProvider.ResourceReader;
					if (resourceReader != null)
					{
						ArrayList arrayList = new ArrayList();
						foreach (object obj in resourceReader)
						{
							arrayList.Add(((DictionaryEntry)obj).Key);
						}
						arrayList.Sort(StringComparer.CurrentCultureIgnoreCase);
						return arrayList;
					}
				}
				return null;
			}

			// Token: 0x06002615 RID: 9749 RVA: 0x000EC718 File Offset: 0x000EA918
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				if (context != null && context.Instance != null)
				{
					ResourceExpressionEditorSheet resourceExpressionEditorSheet = (ResourceExpressionEditorSheet)context.Instance;
					ICollection resourceKeys = ResourceExpressionEditorSheet.ResourceKeyTypeConverter.GetResourceKeys(resourceExpressionEditorSheet.ServiceProvider, resourceExpressionEditorSheet.ClassKey);
					if (resourceKeys != null && resourceKeys.Count > 0)
					{
						return new TypeConverter.StandardValuesCollection(resourceKeys);
					}
				}
				return base.GetStandardValues(context);
			}

			// Token: 0x06002616 RID: 9750 RVA: 0x00004443 File Offset: 0x00002643
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x06002617 RID: 9751 RVA: 0x000EC768 File Offset: 0x000EA968
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				if (context != null && context.Instance != null)
				{
					ResourceExpressionEditorSheet resourceExpressionEditorSheet = (ResourceExpressionEditorSheet)context.Instance;
					ICollection resourceKeys = ResourceExpressionEditorSheet.ResourceKeyTypeConverter.GetResourceKeys(resourceExpressionEditorSheet.ServiceProvider, resourceExpressionEditorSheet.ClassKey);
					if (resourceKeys != null && resourceKeys.Count > 0)
					{
						return true;
					}
				}
				return base.GetStandardValuesSupported(context);
			}
		}
	}
}
