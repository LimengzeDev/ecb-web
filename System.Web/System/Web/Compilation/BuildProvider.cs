using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000808 RID: 2056
	public abstract class BuildProvider
	{
		// Token: 0x17001BEC RID: 7148
		// (get) Token: 0x060062A3 RID: 25251 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual CompilerType CodeCompilerType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060062A4 RID: 25252 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual Type GetGeneratedType(CompilerResults results)
		{
			return null;
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual string GetCustomString(CompilerResults results)
		{
			return null;
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual BuildProviderResultFlags GetResultFlags(CompilerResults results)
		{
			return BuildProviderResultFlags.Default;
		}

		// Token: 0x060062A8 RID: 25256 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ProcessCompileErrors(CompilerResults results)
		{
		}

		// Token: 0x060062A9 RID: 25257 RVA: 0x00002AA3 File Offset: 0x00000CA3
		internal virtual ICollection GetBuildResultVirtualPathDependencies()
		{
			return null;
		}

		// Token: 0x17001BED RID: 7149
		// (get) Token: 0x060062AA RID: 25258 RVA: 0x00159EDD File Offset: 0x001580DD
		public virtual ICollection VirtualPathDependencies
		{
			get
			{
				return new SingleObjectCollection(this.VirtualPath);
			}
		}

		// Token: 0x17001BEE RID: 7150
		// (get) Token: 0x060062AB RID: 25259 RVA: 0x00159EEA File Offset: 0x001580EA
		protected internal string VirtualPath
		{
			get
			{
				return System.Web.VirtualPath.GetVirtualPathString(this._virtualPath);
			}
		}

		// Token: 0x17001BEF RID: 7151
		// (get) Token: 0x060062AC RID: 25260 RVA: 0x00159EF7 File Offset: 0x001580F7
		internal VirtualPath VirtualPathObject
		{
			get
			{
				return this._virtualPath;
			}
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x00159EFF File Offset: 0x001580FF
		protected Stream OpenStream()
		{
			return this.OpenStream(this.VirtualPath);
		}

		// Token: 0x060062AE RID: 25262 RVA: 0x00159F0D File Offset: 0x0015810D
		protected Stream OpenStream(string virtualPath)
		{
			return VirtualPathProvider.OpenFile(virtualPath);
		}

		// Token: 0x060062AF RID: 25263 RVA: 0x00159F15 File Offset: 0x00158115
		internal Stream OpenStream(VirtualPath virtualPath)
		{
			return virtualPath.OpenFile();
		}

		// Token: 0x060062B0 RID: 25264 RVA: 0x00159F1D File Offset: 0x0015811D
		protected TextReader OpenReader()
		{
			return this.OpenReader(this.VirtualPathObject);
		}

		// Token: 0x060062B1 RID: 25265 RVA: 0x00159F2B File Offset: 0x0015812B
		protected TextReader OpenReader(string virtualPath)
		{
			return this.OpenReader(System.Web.VirtualPath.Create(virtualPath));
		}

		// Token: 0x060062B2 RID: 25266 RVA: 0x00159F3C File Offset: 0x0015813C
		internal TextReader OpenReader(VirtualPath virtualPath)
		{
			Stream stream = this.OpenStream(virtualPath);
			return Util.ReaderFromStream(stream, virtualPath);
		}

		// Token: 0x060062B3 RID: 25267 RVA: 0x00159F58 File Offset: 0x00158158
		public static void RegisterBuildProvider(string extension, Type providerType)
		{
			if (string.IsNullOrEmpty(extension))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("extension");
			}
			if (providerType == null)
			{
				throw new ArgumentNullException("providerType");
			}
			if (!typeof(BuildProvider).IsAssignableFrom(providerType))
			{
				throw ExceptionUtil.ParameterInvalid("providerType");
			}
			BuildManager.ThrowIfPreAppStartNotRunning();
			BuildProvider.s_dynamicallyRegisteredProviders[extension] = new BuildProvider.CompilationBuildProviderInfo(providerType);
		}

		// Token: 0x060062B4 RID: 25268 RVA: 0x00159FC0 File Offset: 0x001581C0
		internal static BuildProviderInfo GetBuildProviderInfo(CompilationSection config, string extension)
		{
			BuildProvider buildProvider = config.BuildProviders[extension];
			if (buildProvider != null)
			{
				return buildProvider.BuildProviderInfo;
			}
			BuildProviderInfo result = null;
			BuildProvider.s_dynamicallyRegisteredProviders.TryGetValue(extension, out result);
			return result;
		}

		// Token: 0x17001BF0 RID: 7152
		// (get) Token: 0x060062B5 RID: 25269 RVA: 0x00159FF5 File Offset: 0x001581F5
		protected ICollection ReferencedAssemblies
		{
			get
			{
				return this._referencedAssemblies;
			}
		}

		// Token: 0x060062B6 RID: 25270 RVA: 0x00159FFD File Offset: 0x001581FD
		protected CompilerType GetDefaultCompilerTypeForLanguage(string language)
		{
			return CompilationUtil.GetCompilerInfoFromLanguage(this.VirtualPathObject, language);
		}

		// Token: 0x060062B7 RID: 25271 RVA: 0x0015A00B File Offset: 0x0015820B
		protected CompilerType GetDefaultCompilerType()
		{
			return CompilationUtil.GetDefaultLanguageCompilerInfo(null, this.VirtualPathObject);
		}

		// Token: 0x17001BF1 RID: 7153
		// (get) Token: 0x060062B8 RID: 25272 RVA: 0x0015A019 File Offset: 0x00158219
		internal BuildProviderSet BuildProviderDependencies
		{
			get
			{
				return this._buildProviderDependencies;
			}
		}

		// Token: 0x17001BF2 RID: 7154
		// (get) Token: 0x060062B9 RID: 25273 RVA: 0x0015A021 File Offset: 0x00158221
		internal bool IsDependedOn
		{
			get
			{
				return this.flags[1];
			}
		}

		// Token: 0x060062BA RID: 25274 RVA: 0x0015A02F File Offset: 0x0015822F
		internal void SetNoBuildResult()
		{
			this.flags[2] = true;
		}

		// Token: 0x060062BB RID: 25275 RVA: 0x0015A03E File Offset: 0x0015823E
		internal void SetContributedCode()
		{
			this.flags[32] = true;
		}

		// Token: 0x060062BC RID: 25276 RVA: 0x0015A04E File Offset: 0x0015824E
		internal void SetVirtualPath(VirtualPath virtualPath)
		{
			this._virtualPath = virtualPath;
		}

		// Token: 0x060062BD RID: 25277 RVA: 0x0015A057 File Offset: 0x00158257
		internal void SetReferencedAssemblies(ICollection referencedAssemblies)
		{
			this._referencedAssemblies = referencedAssemblies;
		}

		// Token: 0x060062BE RID: 25278 RVA: 0x0015A060 File Offset: 0x00158260
		internal void AddBuildProviderDependency(BuildProvider dependentBuildProvider)
		{
			if (this._buildProviderDependencies == null)
			{
				this._buildProviderDependencies = new BuildProviderSet();
			}
			this._buildProviderDependencies.Add(dependentBuildProvider);
			dependentBuildProvider.flags[1] = true;
		}

		// Token: 0x060062BF RID: 25279 RVA: 0x0015A08E File Offset: 0x0015828E
		internal string GetCultureName()
		{
			return Util.GetCultureName(this.VirtualPath);
		}

		// Token: 0x060062C0 RID: 25280 RVA: 0x0015A09C File Offset: 0x0015829C
		internal BuildResult GetBuildResult(CompilerResults results)
		{
			BuildResult buildResult = this.CreateBuildResult(results);
			if (buildResult == null)
			{
				return null;
			}
			buildResult.VirtualPath = this.VirtualPathObject;
			this.SetBuildResultDependencies(buildResult);
			return buildResult;
		}

		// Token: 0x060062C1 RID: 25281 RVA: 0x0015A0CC File Offset: 0x001582CC
		internal virtual BuildResult CreateBuildResult(CompilerResults results)
		{
			if (this.flags[2])
			{
				return null;
			}
			if (!BuildManagerHost.InClientBuildManager && results != null)
			{
				Assembly compiledAssembly = results.CompiledAssembly;
			}
			Type generatedType = this.GetGeneratedType(results);
			BuildResult buildResult;
			if (generatedType != null)
			{
				BuildResultCompiledType buildResultCompiledType = this.CreateBuildResult(generatedType);
				if (!buildResultCompiledType.IsDelayLoadType && (results == null || generatedType.Assembly != results.CompiledAssembly))
				{
					buildResultCompiledType.UsesExistingAssembly = true;
				}
				buildResult = buildResultCompiledType;
			}
			else
			{
				string customString = this.GetCustomString(results);
				if (customString != null)
				{
					buildResult = new BuildResultCustomString(this.flags[32] ? results.CompiledAssembly : null, customString);
				}
				else
				{
					if (results == null)
					{
						return null;
					}
					buildResult = new BuildResultCompiledAssembly(results.CompiledAssembly);
				}
			}
			int num = (int)this.GetResultFlags(results);
			if (num != 0)
			{
				num &= 65535;
				buildResult.Flags |= num;
			}
			return buildResult;
		}

		// Token: 0x060062C2 RID: 25282 RVA: 0x0015A1A2 File Offset: 0x001583A2
		internal virtual BuildResultCompiledType CreateBuildResult(Type t)
		{
			return new BuildResultCompiledType(t);
		}

		// Token: 0x060062C3 RID: 25283 RVA: 0x0015A1AA File Offset: 0x001583AA
		internal void SetBuildResultDependencies(BuildResult result)
		{
			result.AddVirtualPathDependencies(this.VirtualPathDependencies);
		}

		// Token: 0x060062C4 RID: 25284 RVA: 0x0015A1B8 File Offset: 0x001583B8
		internal static CompilerType GetCompilerTypeFromBuildProvider(BuildProvider buildProvider)
		{
			HttpContext httpContext = null;
			if (EtwTrace.IsTraceEnabled(5, 1) && (httpContext = HttpContext.Current) != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_PARSE_ENTER, httpContext.WorkerRequest);
			}
			CompilerType result;
			try
			{
				CompilerType codeCompilerType = buildProvider.CodeCompilerType;
				if (codeCompilerType != null)
				{
					CompilationUtil.CheckCompilerOptionsAllowed(codeCompilerType.CompilerParameters.CompilerOptions, false, null, 0);
				}
				result = codeCompilerType;
			}
			finally
			{
				if (EtwTrace.IsTraceEnabled(5, 1) && httpContext != null)
				{
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_PARSE_LEAVE, httpContext.WorkerRequest);
				}
			}
			return result;
		}

		// Token: 0x060062C5 RID: 25285 RVA: 0x0015A234 File Offset: 0x00158434
		internal static string GetDisplayName(BuildProvider buildProvider)
		{
			if (buildProvider.VirtualPath != null)
			{
				return buildProvider.VirtualPath;
			}
			return buildProvider.GetType().Name;
		}

		// Token: 0x060062C6 RID: 25286 RVA: 0x00002AA3 File Offset: 0x00000CA3
		internal virtual ICollection GetGeneratedTypeNames()
		{
			return null;
		}

		// Token: 0x17001BF3 RID: 7155
		// (get) Token: 0x060062C7 RID: 25287 RVA: 0x0015A250 File Offset: 0x00158450
		// (set) Token: 0x060062C8 RID: 25288 RVA: 0x0015A25E File Offset: 0x0015845E
		internal virtual bool IgnoreParseErrors
		{
			get
			{
				return this.flags[4];
			}
			set
			{
				this.flags[4] = value;
			}
		}

		// Token: 0x17001BF4 RID: 7156
		// (get) Token: 0x060062C9 RID: 25289 RVA: 0x0015A26D File Offset: 0x0015846D
		// (set) Token: 0x060062CA RID: 25290 RVA: 0x0015A27B File Offset: 0x0015847B
		internal bool IgnoreControlProperties
		{
			get
			{
				return this.flags[8];
			}
			set
			{
				this.flags[8] = value;
			}
		}

		// Token: 0x17001BF5 RID: 7157
		// (get) Token: 0x060062CB RID: 25291 RVA: 0x0015A28A File Offset: 0x0015848A
		// (set) Token: 0x060062CC RID: 25292 RVA: 0x0015A29C File Offset: 0x0015849C
		internal bool ThrowOnFirstParseError
		{
			get
			{
				return !this.flags[16];
			}
			set
			{
				this.flags[16] = !value;
			}
		}

		// Token: 0x17001BF6 RID: 7158
		// (get) Token: 0x060062CD RID: 25293 RVA: 0x00002AA3 File Offset: 0x00000CA3
		internal virtual IAssemblyDependencyParser AssemblyDependencyParser
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060062CE RID: 25294 RVA: 0x0015A2B0 File Offset: 0x001584B0
		protected internal virtual CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			string value = Util.StringFromVirtualPath(this.VirtualPathObject);
			CodeSnippetCompileUnit result = new CodeSnippetCompileUnit(value);
			LinePragmaCodeInfo value2 = new LinePragmaCodeInfo(1, 1, 1, -1, false);
			linePragmasTable = new Hashtable();
			linePragmasTable[1] = value2;
			return result;
		}

		// Token: 0x060062CF RID: 25295 RVA: 0x00002AA3 File Offset: 0x00000CA3
		internal virtual ICollection GetCompileWithDependencies()
		{
			return null;
		}

		// Token: 0x04003332 RID: 13106
		private static Dictionary<string, BuildProviderInfo> s_dynamicallyRegisteredProviders = new Dictionary<string, BuildProviderInfo>();

		// Token: 0x04003333 RID: 13107
		internal SimpleBitVector32 flags;

		// Token: 0x04003334 RID: 13108
		internal const int isDependedOn = 1;

		// Token: 0x04003335 RID: 13109
		internal const int noBuildResult = 2;

		// Token: 0x04003336 RID: 13110
		internal const int ignoreParseErrors = 4;

		// Token: 0x04003337 RID: 13111
		internal const int ignoreControlProperties = 8;

		// Token: 0x04003338 RID: 13112
		internal const int dontThrowOnFirstParseError = 16;

		// Token: 0x04003339 RID: 13113
		internal const int contributedCode = 32;

		// Token: 0x0400333A RID: 13114
		private VirtualPath _virtualPath;

		// Token: 0x0400333B RID: 13115
		private ICollection _referencedAssemblies;

		// Token: 0x0400333C RID: 13116
		private BuildProviderSet _buildProviderDependencies;

		// Token: 0x02000A72 RID: 2674
		private class CompilationBuildProviderInfo : BuildProviderInfo
		{
			// Token: 0x06006F2A RID: 28458 RVA: 0x0018B5AF File Offset: 0x001897AF
			public CompilationBuildProviderInfo(Type type)
			{
				this._type = type;
			}

			// Token: 0x17001E44 RID: 7748
			// (get) Token: 0x06006F2B RID: 28459 RVA: 0x0018B5BE File Offset: 0x001897BE
			internal override Type Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x04003BAB RID: 15275
			private readonly Type _type;
		}
	}
}
