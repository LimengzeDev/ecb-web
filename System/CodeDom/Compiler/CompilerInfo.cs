using System;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000675 RID: 1653
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class CompilerInfo
	{
		// Token: 0x06003CD2 RID: 15570 RVA: 0x000FA477 File Offset: 0x000F8677
		private CompilerInfo()
		{
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x000FA47F File Offset: 0x000F867F
		public string[] GetLanguages()
		{
			return this.CloneCompilerLanguages();
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x000FA487 File Offset: 0x000F8687
		public string[] GetExtensions()
		{
			return this.CloneCompilerExtensions();
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06003CD5 RID: 15573 RVA: 0x000FA490 File Offset: 0x000F8690
		public Type CodeDomProviderType
		{
			get
			{
				if (this.type == null)
				{
					lock (this)
					{
						if (this.type == null)
						{
							this.type = Type.GetType(this._codeDomProviderTypeName);
							if (this.type == null)
							{
								if (this.configFileName == null)
								{
									throw new ConfigurationErrorsException(SR.GetString("Unable_To_Locate_Type", new object[]
									{
										this._codeDomProviderTypeName,
										string.Empty,
										0
									}));
								}
								throw new ConfigurationErrorsException(SR.GetString("Unable_To_Locate_Type", new object[]
								{
									this._codeDomProviderTypeName
								}), this.configFileName, this.configFileLineNumber);
							}
						}
					}
				}
				return this.type;
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06003CD6 RID: 15574 RVA: 0x000FA570 File Offset: 0x000F8770
		public bool IsCodeDomProviderTypeValid
		{
			get
			{
				Type left = Type.GetType(this._codeDomProviderTypeName);
				return left != null;
			}
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x000FA590 File Offset: 0x000F8790
		public CodeDomProvider CreateProvider()
		{
			if (this._providerOptions.Count > 0)
			{
				ConstructorInfo constructor = this.CodeDomProviderType.GetConstructor(new Type[]
				{
					typeof(IDictionary<string, string>)
				});
				if (constructor != null)
				{
					return (CodeDomProvider)constructor.Invoke(new object[]
					{
						this._providerOptions
					});
				}
			}
			return (CodeDomProvider)Activator.CreateInstance(this.CodeDomProviderType);
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x000FA600 File Offset: 0x000F8800
		public CodeDomProvider CreateProvider(IDictionary<string, string> providerOptions)
		{
			if (providerOptions == null)
			{
				throw new ArgumentNullException("providerOptions");
			}
			ConstructorInfo constructor = this.CodeDomProviderType.GetConstructor(new Type[]
			{
				typeof(IDictionary<string, string>)
			});
			if (constructor != null)
			{
				return (CodeDomProvider)constructor.Invoke(new object[]
				{
					providerOptions
				});
			}
			throw new InvalidOperationException(SR.GetString("Provider_does_not_support_options", new object[]
			{
				this.CodeDomProviderType.ToString()
			}));
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x000FA67C File Offset: 0x000F887C
		public CompilerParameters CreateDefaultCompilerParameters()
		{
			return this.CloneCompilerParameters();
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x000FA684 File Offset: 0x000F8884
		internal CompilerInfo(CompilerParameters compilerParams, string codeDomProviderTypeName, string[] compilerLanguages, string[] compilerExtensions)
		{
			this._compilerLanguages = compilerLanguages;
			this._compilerExtensions = compilerExtensions;
			this._codeDomProviderTypeName = codeDomProviderTypeName;
			if (compilerParams == null)
			{
				compilerParams = new CompilerParameters();
			}
			this._compilerParams = compilerParams;
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x000FA6B3 File Offset: 0x000F88B3
		internal CompilerInfo(CompilerParameters compilerParams, string codeDomProviderTypeName)
		{
			this._codeDomProviderTypeName = codeDomProviderTypeName;
			if (compilerParams == null)
			{
				compilerParams = new CompilerParameters();
			}
			this._compilerParams = compilerParams;
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x000FA6D3 File Offset: 0x000F88D3
		public override int GetHashCode()
		{
			return this._codeDomProviderTypeName.GetHashCode();
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x000FA6E0 File Offset: 0x000F88E0
		public override bool Equals(object o)
		{
			CompilerInfo compilerInfo = o as CompilerInfo;
			return o != null && (this.CodeDomProviderType == compilerInfo.CodeDomProviderType && this.CompilerParams.WarningLevel == compilerInfo.CompilerParams.WarningLevel && this.CompilerParams.IncludeDebugInformation == compilerInfo.CompilerParams.IncludeDebugInformation) && this.CompilerParams.CompilerOptions == compilerInfo.CompilerParams.CompilerOptions;
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x000FA75C File Offset: 0x000F895C
		private CompilerParameters CloneCompilerParameters()
		{
			return new CompilerParameters
			{
				IncludeDebugInformation = this._compilerParams.IncludeDebugInformation,
				TreatWarningsAsErrors = this._compilerParams.TreatWarningsAsErrors,
				WarningLevel = this._compilerParams.WarningLevel,
				CompilerOptions = this._compilerParams.CompilerOptions
			};
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x000FA7B4 File Offset: 0x000F89B4
		private string[] CloneCompilerLanguages()
		{
			string[] array = new string[this._compilerLanguages.Length];
			Array.Copy(this._compilerLanguages, array, this._compilerLanguages.Length);
			return array;
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x000FA7E4 File Offset: 0x000F89E4
		private string[] CloneCompilerExtensions()
		{
			string[] array = new string[this._compilerExtensions.Length];
			Array.Copy(this._compilerExtensions, array, this._compilerExtensions.Length);
			return array;
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06003CE1 RID: 15585 RVA: 0x000FA814 File Offset: 0x000F8A14
		internal CompilerParameters CompilerParams
		{
			get
			{
				return this._compilerParams;
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06003CE2 RID: 15586 RVA: 0x000FA81C File Offset: 0x000F8A1C
		internal IDictionary<string, string> ProviderOptions
		{
			get
			{
				return this._providerOptions;
			}
		}

		// Token: 0x04002C57 RID: 11351
		internal string _codeDomProviderTypeName;

		// Token: 0x04002C58 RID: 11352
		internal CompilerParameters _compilerParams;

		// Token: 0x04002C59 RID: 11353
		internal string[] _compilerLanguages;

		// Token: 0x04002C5A RID: 11354
		internal string[] _compilerExtensions;

		// Token: 0x04002C5B RID: 11355
		internal string configFileName;

		// Token: 0x04002C5C RID: 11356
		internal IDictionary<string, string> _providerOptions;

		// Token: 0x04002C5D RID: 11357
		internal int configFileLineNumber;

		// Token: 0x04002C5E RID: 11358
		internal bool _mapped;

		// Token: 0x04002C5F RID: 11359
		private Type type;
	}
}
