using System;
using System.Configuration;
using System.Globalization;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006DA RID: 1754
	public sealed class FolderLevelBuildProvider : ConfigurationElement
	{
		// Token: 0x0600546A RID: 21610 RVA: 0x00127A34 File Offset: 0x00125C34
		static FolderLevelBuildProvider()
		{
			FolderLevelBuildProvider._properties = new ConfigurationPropertyCollection();
			FolderLevelBuildProvider._properties.Add(FolderLevelBuildProvider._propName);
			FolderLevelBuildProvider._properties.Add(FolderLevelBuildProvider._propType);
		}

		// Token: 0x0600546B RID: 21611 RVA: 0x00127AAC File Offset: 0x00125CAC
		public FolderLevelBuildProvider(string name, string type) : this()
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x0600546C RID: 21612 RVA: 0x00117C72 File Offset: 0x00115E72
		internal FolderLevelBuildProvider()
		{
		}

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x0600546D RID: 21613 RVA: 0x00127AC2 File Offset: 0x00125CC2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FolderLevelBuildProvider._properties;
			}
		}

		// Token: 0x0600546E RID: 21614 RVA: 0x00127ACC File Offset: 0x00125CCC
		public override bool Equals(object provider)
		{
			FolderLevelBuildProvider folderLevelBuildProvider = provider as FolderLevelBuildProvider;
			return folderLevelBuildProvider != null && StringUtil.EqualsIgnoreCase(this.Name, folderLevelBuildProvider.Name) && this.Type == folderLevelBuildProvider.Type;
		}

		// Token: 0x0600546F RID: 21615 RVA: 0x00127B09 File Offset: 0x00125D09
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(StringUtil.GetNonRandomizedHashCode(this.Name.ToLower(CultureInfo.InvariantCulture), false), this.Type.GetHashCode());
		}

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x06005470 RID: 21616 RVA: 0x00127B31 File Offset: 0x00125D31
		// (set) Token: 0x06005471 RID: 21617 RVA: 0x00127B43 File Offset: 0x00125D43
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[FolderLevelBuildProvider._propName];
			}
			set
			{
				base[FolderLevelBuildProvider._propName] = value;
			}
		}

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x06005472 RID: 21618 RVA: 0x00127B51 File Offset: 0x00125D51
		// (set) Token: 0x06005473 RID: 21619 RVA: 0x00127B63 File Offset: 0x00125D63
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[FolderLevelBuildProvider._propType];
			}
			set
			{
				base[FolderLevelBuildProvider._propType] = value;
			}
		}

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06005474 RID: 21620 RVA: 0x00127B74 File Offset: 0x00125D74
		internal Type TypeInternal
		{
			get
			{
				if (this._type == null)
				{
					lock (this)
					{
						if (this._type == null)
						{
							this._type = CompilationUtil.LoadTypeWithChecks(this.Type, typeof(BuildProvider), null, this, "type");
						}
					}
				}
				return this._type;
			}
		}

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06005475 RID: 21621 RVA: 0x00127BF0 File Offset: 0x00125DF0
		internal FolderLevelBuildProviderAppliesTo AppliesToInternal
		{
			get
			{
				if (this._appliesToInternal != FolderLevelBuildProviderAppliesTo.None)
				{
					return this._appliesToInternal;
				}
				object[] customAttributes = this.TypeInternal.GetCustomAttributes(typeof(FolderLevelBuildProviderAppliesToAttribute), true);
				if (customAttributes != null && customAttributes.Length != 0)
				{
					this._appliesToInternal = ((FolderLevelBuildProviderAppliesToAttribute)customAttributes[0]).AppliesTo;
				}
				else
				{
					this._appliesToInternal = FolderLevelBuildProviderAppliesTo.None;
				}
				return this._appliesToInternal;
			}
		}

		// Token: 0x04002C4D RID: 11341
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C4E RID: 11342
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C4F RID: 11343
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002C50 RID: 11344
		private Type _type;

		// Token: 0x04002C51 RID: 11345
		private FolderLevelBuildProviderAppliesTo _appliesToInternal;
	}
}
