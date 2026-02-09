using System;
using System.Configuration;
using System.Reflection;

namespace System.Web.Configuration
{
	// Token: 0x0200069A RID: 1690
	public sealed class AssemblyInfo : ConfigurationElement
	{
		// Token: 0x0600515C RID: 20828 RVA: 0x00117C2C File Offset: 0x00115E2C
		internal void SetCompilationReference(CompilationSection compSection)
		{
			this._compilationSection = compSection;
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x00117C35 File Offset: 0x00115E35
		static AssemblyInfo()
		{
			AssemblyInfo._properties = new ConfigurationPropertyCollection();
			AssemblyInfo._properties.Add(AssemblyInfo._propAssembly);
		}

		// Token: 0x0600515E RID: 20830 RVA: 0x00117C72 File Offset: 0x00115E72
		internal AssemblyInfo()
		{
		}

		// Token: 0x0600515F RID: 20831 RVA: 0x00117C7A File Offset: 0x00115E7A
		public AssemblyInfo(string assemblyName)
		{
			this.Assembly = assemblyName;
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06005160 RID: 20832 RVA: 0x00117C89 File Offset: 0x00115E89
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssemblyInfo._properties;
			}
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x06005161 RID: 20833 RVA: 0x00117C90 File Offset: 0x00115E90
		// (set) Token: 0x06005162 RID: 20834 RVA: 0x00117CA2 File Offset: 0x00115EA2
		[ConfigurationProperty("assembly", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Assembly
		{
			get
			{
				return (string)base[AssemblyInfo._propAssembly];
			}
			set
			{
				base[AssemblyInfo._propAssembly] = value;
			}
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x06005163 RID: 20835 RVA: 0x00117CB0 File Offset: 0x00115EB0
		// (set) Token: 0x06005164 RID: 20836 RVA: 0x00117CD2 File Offset: 0x00115ED2
		internal Assembly[] AssemblyInternal
		{
			get
			{
				if (this._assembly == null)
				{
					this._assembly = this._compilationSection.LoadAssembly(this);
				}
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x04002AF7 RID: 10999
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002AF8 RID: 11000
		private static readonly ConfigurationProperty _propAssembly = new ConfigurationProperty("assembly", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey | ConfigurationPropertyOptions.IsAssemblyStringTransformationRequired);

		// Token: 0x04002AF9 RID: 11001
		private Assembly[] _assembly;

		// Token: 0x04002AFA RID: 11002
		private CompilationSection _compilationSection;
	}
}
