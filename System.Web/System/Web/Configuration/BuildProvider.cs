using System;
using System.Configuration;
using System.Globalization;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006AD RID: 1709
	public sealed class BuildProvider : ConfigurationElement
	{
		// Token: 0x060052EA RID: 21226 RVA: 0x00123D40 File Offset: 0x00121F40
		static BuildProvider()
		{
			BuildProvider._properties = new ConfigurationPropertyCollection();
			BuildProvider._properties.Add(BuildProvider._propExtension);
			BuildProvider._properties.Add(BuildProvider._propType);
		}

		// Token: 0x060052EB RID: 21227 RVA: 0x00123DB8 File Offset: 0x00121FB8
		public BuildProvider(string extension, string type) : this()
		{
			this.Extension = extension;
			this.Type = type;
		}

		// Token: 0x060052EC RID: 21228 RVA: 0x00123DCE File Offset: 0x00121FCE
		internal BuildProvider()
		{
			this._info = new BuildProvider.ConfigurationBuildProviderInfo(this);
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x060052ED RID: 21229 RVA: 0x00123DE2 File Offset: 0x00121FE2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BuildProvider._properties;
			}
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x00123DEC File Offset: 0x00121FEC
		public override bool Equals(object provider)
		{
			BuildProvider buildProvider = provider as BuildProvider;
			return buildProvider != null && StringUtil.EqualsIgnoreCase(this.Extension, buildProvider.Extension) && this.Type == buildProvider.Type;
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x00123E29 File Offset: 0x00122029
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(StringUtil.GetNonRandomizedHashCode(this.Extension.ToLower(CultureInfo.InvariantCulture), false), this.Type.GetHashCode());
		}

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x060052F0 RID: 21232 RVA: 0x00123E51 File Offset: 0x00122051
		// (set) Token: 0x060052F1 RID: 21233 RVA: 0x00123E63 File Offset: 0x00122063
		[ConfigurationProperty("extension", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Extension
		{
			get
			{
				return (string)base[BuildProvider._propExtension];
			}
			set
			{
				base[BuildProvider._propExtension] = value;
			}
		}

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x060052F2 RID: 21234 RVA: 0x00123E71 File Offset: 0x00122071
		// (set) Token: 0x060052F3 RID: 21235 RVA: 0x00123E83 File Offset: 0x00122083
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[BuildProvider._propType];
			}
			set
			{
				base[BuildProvider._propType] = value;
			}
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x060052F4 RID: 21236 RVA: 0x00123E91 File Offset: 0x00122091
		internal BuildProviderInfo BuildProviderInfo
		{
			get
			{
				return this._info;
			}
		}

		// Token: 0x04002B76 RID: 11126
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002B77 RID: 11127
		private static readonly ConfigurationProperty _propExtension = new ConfigurationProperty("extension", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002B78 RID: 11128
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002B79 RID: 11129
		private readonly BuildProviderInfo _info;

		// Token: 0x02000A41 RID: 2625
		private class ConfigurationBuildProviderInfo : BuildProviderInfo
		{
			// Token: 0x06006E84 RID: 28292 RVA: 0x00189A36 File Offset: 0x00187C36
			public ConfigurationBuildProviderInfo(BuildProvider buildProvider)
			{
				this._buildProvider = buildProvider;
			}

			// Token: 0x17001E37 RID: 7735
			// (get) Token: 0x06006E85 RID: 28293 RVA: 0x00189A50 File Offset: 0x00187C50
			internal override Type Type
			{
				get
				{
					if (this._type == null)
					{
						object @lock = this._lock;
						lock (@lock)
						{
							if (this._type == null)
							{
								this._type = CompilationUtil.LoadTypeWithChecks(this._buildProvider.Type, typeof(BuildProvider), null, this._buildProvider, "type");
							}
						}
					}
					return this._type;
				}
			}

			// Token: 0x04003B01 RID: 15105
			private readonly BuildProvider _buildProvider;

			// Token: 0x04003B02 RID: 15106
			private object _lock = new object();

			// Token: 0x04003B03 RID: 15107
			private Type _type;
		}
	}
}
