using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200085F RID: 2143
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web)]
	internal abstract class SimpleHandlerBuildProvider : InternalBuildProvider
	{
		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x0600655C RID: 25948 RVA: 0x001649B6 File Offset: 0x00162BB6
		internal override IAssemblyDependencyParser AssemblyDependencyParser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x0600655D RID: 25949
		protected abstract SimpleWebHandlerParser CreateParser();

		// Token: 0x17001C75 RID: 7285
		// (get) Token: 0x0600655E RID: 25950 RVA: 0x001649C0 File Offset: 0x00162BC0
		public override CompilerType CodeCompilerType
		{
			get
			{
				this._parser = this.CreateParser();
				this._parser.SetBuildProvider(this);
				this._parser.IgnoreParseErrors = this.IgnoreParseErrors;
				this._parser.Parse(base.ReferencedAssemblies);
				return this._parser.CompilerType;
			}
		}

		// Token: 0x0600655F RID: 25951 RVA: 0x00164A14 File Offset: 0x00162C14
		protected internal override CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			CodeCompileUnit codeModel = this._parser.GetCodeModel();
			linePragmasTable = this._parser.GetLinePragmasTable();
			return codeModel;
		}

		// Token: 0x06006560 RID: 25952 RVA: 0x00164A3C File Offset: 0x00162C3C
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			CodeCompileUnit codeModel = this._parser.GetCodeModel();
			if (codeModel == null)
			{
				return;
			}
			assemblyBuilder.AddCodeCompileUnit(this, codeModel);
			if (this._parser.AssemblyDependencies != null)
			{
				foreach (object obj in this._parser.AssemblyDependencies)
				{
					Assembly a = (Assembly)obj;
					assemblyBuilder.AddAssemblyReference(a, codeModel);
				}
			}
		}

		// Token: 0x06006561 RID: 25953 RVA: 0x00164AC0 File Offset: 0x00162CC0
		public override Type GetGeneratedType(CompilerResults results)
		{
			Type typeToCache;
			if (this._parser.HasInlineCode)
			{
				typeToCache = this._parser.GetTypeToCache(results.CompiledAssembly);
			}
			else
			{
				typeToCache = this._parser.GetTypeToCache(null);
			}
			return typeToCache;
		}

		// Token: 0x17001C76 RID: 7286
		// (get) Token: 0x06006562 RID: 25954 RVA: 0x00164AFC File Offset: 0x00162CFC
		public override ICollection VirtualPathDependencies
		{
			get
			{
				return this._parser.SourceDependencies;
			}
		}

		// Token: 0x06006563 RID: 25955 RVA: 0x00164B09 File Offset: 0x00162D09
		internal CompilerType GetDefaultCompilerTypeForLanguageInternal(string language)
		{
			return base.GetDefaultCompilerTypeForLanguage(language);
		}

		// Token: 0x06006564 RID: 25956 RVA: 0x00164B12 File Offset: 0x00162D12
		internal CompilerType GetDefaultCompilerTypeInternal()
		{
			return base.GetDefaultCompilerType();
		}

		// Token: 0x06006565 RID: 25957 RVA: 0x00164B1A File Offset: 0x00162D1A
		internal TextReader OpenReaderInternal()
		{
			return base.OpenReader();
		}

		// Token: 0x06006566 RID: 25958 RVA: 0x00164B22 File Offset: 0x00162D22
		internal override ICollection GetGeneratedTypeNames()
		{
			return new SingleObjectCollection(this._parser.TypeName);
		}

		// Token: 0x04003431 RID: 13361
		private SimpleWebHandlerParser _parser;
	}
}
