using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Web.Configuration;

namespace System.Web.Compilation
{
	// Token: 0x02000834 RID: 2100
	public sealed class CompilerType
	{
		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x06006438 RID: 25656 RVA: 0x0015FB1C File Offset: 0x0015DD1C
		public Type CodeDomProviderType
		{
			get
			{
				return this._codeDomProviderType;
			}
		}

		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x06006439 RID: 25657 RVA: 0x0015FB24 File Offset: 0x0015DD24
		public CompilerParameters CompilerParameters
		{
			get
			{
				return this._compilParams;
			}
		}

		// Token: 0x0600643A RID: 25658 RVA: 0x0015FB2C File Offset: 0x0015DD2C
		internal CompilerType(Type codeDomProviderType, CompilerParameters compilParams)
		{
			this._codeDomProviderType = codeDomProviderType;
			if (compilParams == null)
			{
				this._compilParams = new CompilerParameters();
				return;
			}
			this._compilParams = compilParams;
		}

		// Token: 0x0600643B RID: 25659 RVA: 0x0015FB51 File Offset: 0x0015DD51
		internal CompilerType Clone()
		{
			return new CompilerType(this._codeDomProviderType, this.CloneCompilerParameters());
		}

		// Token: 0x0600643C RID: 25660 RVA: 0x0015FB64 File Offset: 0x0015DD64
		private CompilerParameters CloneCompilerParameters()
		{
			return new CompilerParameters
			{
				IncludeDebugInformation = this._compilParams.IncludeDebugInformation,
				TreatWarningsAsErrors = this._compilParams.TreatWarningsAsErrors,
				WarningLevel = this._compilParams.WarningLevel,
				CompilerOptions = this._compilParams.CompilerOptions
			};
		}

		// Token: 0x0600643D RID: 25661 RVA: 0x0015FBBC File Offset: 0x0015DDBC
		public override int GetHashCode()
		{
			return this._codeDomProviderType.GetHashCode();
		}

		// Token: 0x0600643E RID: 25662 RVA: 0x0015FBCC File Offset: 0x0015DDCC
		public override bool Equals(object o)
		{
			CompilerType compilerType = o as CompilerType;
			return o != null && (this._codeDomProviderType == compilerType._codeDomProviderType && this._compilParams.WarningLevel == compilerType._compilParams.WarningLevel && this._compilParams.IncludeDebugInformation == compilerType._compilParams.IncludeDebugInformation) && this._compilParams.CompilerOptions == compilerType._compilParams.CompilerOptions;
		}

		// Token: 0x0600643F RID: 25663 RVA: 0x0015FC45 File Offset: 0x0015DE45
		internal AssemblyBuilder CreateAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies)
		{
			return this.CreateAssemblyBuilder(compConfig, referencedAssemblies, null, null);
		}

		// Token: 0x06006440 RID: 25664 RVA: 0x0015FC51 File Offset: 0x0015DE51
		internal AssemblyBuilder CreateAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies, string generatedFilesDir, string outputAssemblyName)
		{
			if (generatedFilesDir != null)
			{
				return new CbmCodeGeneratorBuildProviderHost(compConfig, referencedAssemblies, this, generatedFilesDir, outputAssemblyName);
			}
			return new AssemblyBuilder(compConfig, referencedAssemblies, this, outputAssemblyName);
		}

		// Token: 0x06006441 RID: 25665 RVA: 0x0015FC6C File Offset: 0x0015DE6C
		private static CompilerType GetDefaultCompilerTypeWithParams(CompilationSection compConfig, VirtualPath configPath)
		{
			return CompilationUtil.GetCSharpCompilerInfo(compConfig, configPath);
		}

		// Token: 0x06006442 RID: 25666 RVA: 0x0015FC75 File Offset: 0x0015DE75
		internal static AssemblyBuilder GetDefaultAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies, VirtualPath configPath, string outputAssemblyName)
		{
			return CompilerType.GetDefaultAssemblyBuilder(compConfig, referencedAssemblies, configPath, null, outputAssemblyName);
		}

		// Token: 0x06006443 RID: 25667 RVA: 0x0015FC84 File Offset: 0x0015DE84
		internal static AssemblyBuilder GetDefaultAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies, VirtualPath configPath, string generatedFilesDir, string outputAssemblyName)
		{
			CompilerType defaultCompilerTypeWithParams = CompilerType.GetDefaultCompilerTypeWithParams(compConfig, configPath);
			return defaultCompilerTypeWithParams.CreateAssemblyBuilder(compConfig, referencedAssemblies, generatedFilesDir, outputAssemblyName);
		}

		// Token: 0x040033D6 RID: 13270
		private Type _codeDomProviderType;

		// Token: 0x040033D7 RID: 13271
		private CompilerParameters _compilParams;
	}
}
