using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	// Token: 0x020006C3 RID: 1731
	public sealed class Compiler : ConfigurationElement
	{
		// Token: 0x060053AC RID: 21420 RVA: 0x001260C8 File Offset: 0x001242C8
		static Compiler()
		{
			Compiler._properties = new ConfigurationPropertyCollection();
			Compiler._properties.Add(Compiler._propLanguage);
			Compiler._properties.Add(Compiler._propExtension);
			Compiler._properties.Add(Compiler._propType);
			Compiler._properties.Add(Compiler._propWarningLevel);
			Compiler._properties.Add(Compiler._propCompilerOptions);
		}

		// Token: 0x060053AD RID: 21421 RVA: 0x00117C72 File Offset: 0x00115E72
		internal Compiler()
		{
		}

		// Token: 0x060053AE RID: 21422 RVA: 0x001261D0 File Offset: 0x001243D0
		public Compiler(string compilerOptions, string extension, string language, string type, int warningLevel) : this()
		{
			base[Compiler._propCompilerOptions] = compilerOptions;
			base[Compiler._propExtension] = extension;
			base[Compiler._propLanguage] = language;
			base[Compiler._propType] = type;
			base[Compiler._propWarningLevel] = warningLevel;
		}

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x060053AF RID: 21423 RVA: 0x00126226 File Offset: 0x00124426
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return Compiler._properties;
			}
		}

		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x060053B0 RID: 21424 RVA: 0x0012622D File Offset: 0x0012442D
		[ConfigurationProperty("language", DefaultValue = "", IsRequired = true, IsKey = true)]
		public string Language
		{
			get
			{
				return (string)base[Compiler._propLanguage];
			}
		}

		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x060053B1 RID: 21425 RVA: 0x0012623F File Offset: 0x0012443F
		[ConfigurationProperty("extension", DefaultValue = "")]
		public string Extension
		{
			get
			{
				return (string)base[Compiler._propExtension];
			}
		}

		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x060053B2 RID: 21426 RVA: 0x00126251 File Offset: 0x00124451
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[Compiler._propType];
			}
		}

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x060053B3 RID: 21427 RVA: 0x00126264 File Offset: 0x00124464
		internal CompilerType CompilerTypeInternal
		{
			get
			{
				if (this._compilerType == null)
				{
					lock (this)
					{
						if (this._compilerType == null)
						{
							Type codeDomProviderType = CompilationUtil.LoadTypeWithChecks(this.Type, typeof(CodeDomProvider), null, this, "type");
							CompilerParameters compilerParameters = new CompilerParameters();
							compilerParameters.WarningLevel = this.WarningLevel;
							compilerParameters.TreatWarningsAsErrors = (this.WarningLevel > 0);
							string compilerOptions = this.CompilerOptions;
							CompilationUtil.CheckCompilerOptionsAllowed(compilerOptions, true, base.ElementInformation.Properties["compilerOptions"].Source, base.ElementInformation.Properties["compilerOptions"].LineNumber);
							compilerParameters.CompilerOptions = compilerOptions;
							this._compilerType = new CompilerType(codeDomProviderType, compilerParameters);
						}
					}
				}
				return this._compilerType;
			}
		}

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x060053B4 RID: 21428 RVA: 0x0012634C File Offset: 0x0012454C
		[ConfigurationProperty("warningLevel", DefaultValue = 0)]
		[IntegerValidator(MinValue = 0, MaxValue = 4)]
		public int WarningLevel
		{
			get
			{
				return (int)base[Compiler._propWarningLevel];
			}
		}

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x060053B5 RID: 21429 RVA: 0x0012635E File Offset: 0x0012455E
		[ConfigurationProperty("compilerOptions", DefaultValue = "")]
		public string CompilerOptions
		{
			get
			{
				return (string)base[Compiler._propCompilerOptions];
			}
		}

		// Token: 0x04002C09 RID: 11273
		private const string compilerOptionsAttribName = "compilerOptions";

		// Token: 0x04002C0A RID: 11274
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C0B RID: 11275
		private static readonly ConfigurationProperty _propLanguage = new ConfigurationProperty("language", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C0C RID: 11276
		private static readonly ConfigurationProperty _propExtension = new ConfigurationProperty("extension", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C0D RID: 11277
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002C0E RID: 11278
		private static readonly ConfigurationProperty _propWarningLevel = new ConfigurationProperty("warningLevel", typeof(int), 0, null, new IntegerValidator(0, 4), ConfigurationPropertyOptions.None);

		// Token: 0x04002C0F RID: 11279
		private static readonly ConfigurationProperty _propCompilerOptions = new ConfigurationProperty("compilerOptions", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C10 RID: 11280
		private CompilerType _compilerType;
	}
}
