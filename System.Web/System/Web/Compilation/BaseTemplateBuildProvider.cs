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
	// Token: 0x020007FC RID: 2044
	internal abstract class BaseTemplateBuildProvider : InternalBuildProvider
	{
		// Token: 0x17001BB8 RID: 7096
		// (get) Token: 0x06006195 RID: 24981 RVA: 0x00152058 File Offset: 0x00150258
		internal TemplateParser Parser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x17001BB9 RID: 7097
		// (get) Token: 0x06006196 RID: 24982 RVA: 0x00152058 File Offset: 0x00150258
		internal override IAssemblyDependencyParser AssemblyDependencyParser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x06006197 RID: 24983
		protected abstract TemplateParser CreateParser();

		// Token: 0x06006198 RID: 24984
		internal abstract BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser);

		// Token: 0x06006199 RID: 24985 RVA: 0x00152060 File Offset: 0x00150260
		protected internal override CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			Type codeDomProviderType = this._parser.CompilerType.CodeDomProviderType;
			CodeDomProvider codeDomProvider = CompilationUtil.CreateCodeDomProviderNonPublic(codeDomProviderType);
			BaseCodeDomTreeGenerator baseCodeDomTreeGenerator = this.CreateCodeDomTreeGenerator(this._parser);
			baseCodeDomTreeGenerator.SetDesignerMode();
			CodeCompileUnit codeDomTree = baseCodeDomTreeGenerator.GetCodeDomTree(codeDomProvider, new StringResourceBuilder(), base.VirtualPathObject);
			linePragmasTable = baseCodeDomTreeGenerator.LinePragmasTable;
			return codeDomTree;
		}

		// Token: 0x17001BBA RID: 7098
		// (get) Token: 0x0600619A RID: 24986 RVA: 0x001520B4 File Offset: 0x001502B4
		public override CompilerType CodeCompilerType
		{
			get
			{
				this._parser = this.CreateParser();
				if (this.IgnoreParseErrors)
				{
					this._parser.IgnoreParseErrors = true;
				}
				if (base.IgnoreControlProperties)
				{
					this._parser.IgnoreControlProperties = true;
				}
				if (!base.ThrowOnFirstParseError)
				{
					this._parser.ThrowOnFirstParseError = false;
				}
				this._parser.Parse(base.ReferencedAssemblies, base.VirtualPathObject);
				if (!this.Parser.RequiresCompilation)
				{
					return null;
				}
				return this._parser.CompilerType;
			}
		}

		// Token: 0x0600619B RID: 24987 RVA: 0x0015213A File Offset: 0x0015033A
		internal override ICollection GetCompileWithDependencies()
		{
			if (this._parser.CodeFileVirtualPath == null)
			{
				return null;
			}
			return new SingleObjectCollection(this._parser.CodeFileVirtualPath);
		}

		// Token: 0x0600619C RID: 24988 RVA: 0x00152164 File Offset: 0x00150364
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			if (!this.Parser.RequiresCompilation)
			{
				return;
			}
			BaseCodeDomTreeGenerator baseCodeDomTreeGenerator = this.CreateCodeDomTreeGenerator(this._parser);
			CodeCompileUnit codeDomTree = baseCodeDomTreeGenerator.GetCodeDomTree(assemblyBuilder.CodeDomProvider, assemblyBuilder.StringResourceBuilder, base.VirtualPathObject);
			if (codeDomTree != null)
			{
				if (this._parser.AssemblyDependencies != null)
				{
					foreach (object obj in ((IEnumerable)this._parser.AssemblyDependencies))
					{
						Assembly a = (Assembly)obj;
						assemblyBuilder.AddAssemblyReference(a, codeDomTree);
					}
				}
				assemblyBuilder.AddCodeCompileUnit(this, codeDomTree);
			}
			this._instantiatableFullTypeName = baseCodeDomTreeGenerator.GetInstantiatableFullTypeName();
			if (this._instantiatableFullTypeName != null)
			{
				assemblyBuilder.GenerateTypeFactory(this._instantiatableFullTypeName, codeDomTree);
			}
			this._intermediateFullTypeName = baseCodeDomTreeGenerator.GetIntermediateFullTypeName();
		}

		// Token: 0x0600619D RID: 24989 RVA: 0x00152240 File Offset: 0x00150440
		public override Type GetGeneratedType(CompilerResults results)
		{
			return this.GetGeneratedType(results, false);
		}

		// Token: 0x0600619E RID: 24990 RVA: 0x0015224C File Offset: 0x0015044C
		internal Type GetGeneratedType(CompilerResults results, bool useDelayLoadTypeIfEnabled)
		{
			if (!this.Parser.RequiresCompilation)
			{
				return null;
			}
			string text;
			if (this._instantiatableFullTypeName == null)
			{
				if (!(this.Parser.CodeFileVirtualPath != null))
				{
					return this.Parser.BaseType;
				}
				text = this._intermediateFullTypeName;
			}
			else
			{
				text = this._instantiatableFullTypeName;
			}
			Type result;
			if (useDelayLoadTypeIfEnabled && DelayLoadType.Enabled)
			{
				string fileName = Path.GetFileName(results.PathToAssembly);
				string assemblyNameFromFileName = Util.GetAssemblyNameFromFileName(fileName);
				result = new DelayLoadType(assemblyNameFromFileName, text);
			}
			else
			{
				result = results.CompiledAssembly.GetType(text);
			}
			return result;
		}

		// Token: 0x0600619F RID: 24991 RVA: 0x001522D4 File Offset: 0x001504D4
		internal override BuildResultCompiledType CreateBuildResult(Type t)
		{
			return new BuildResultCompiledTemplateType(t);
		}

		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x060061A0 RID: 24992 RVA: 0x001522DC File Offset: 0x001504DC
		public override ICollection VirtualPathDependencies
		{
			get
			{
				return this._parser.SourceDependencies;
			}
		}

		// Token: 0x060061A1 RID: 24993 RVA: 0x001522EC File Offset: 0x001504EC
		internal override ICollection GetGeneratedTypeNames()
		{
			if (this._parser.GeneratedClassName == null && this._parser.BaseTypeName == null)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			if (this._parser.GeneratedClassName != null)
			{
				arrayList.Add(this._parser.GeneratedClassName);
			}
			if (this._parser.BaseTypeName != null)
			{
				arrayList.Add(Util.MakeFullTypeName(this._parser.BaseTypeNamespace, this._parser.BaseTypeName));
			}
			return arrayList;
		}

		// Token: 0x040032BA RID: 12986
		private TemplateParser _parser;

		// Token: 0x040032BB RID: 12987
		private string _instantiatableFullTypeName;

		// Token: 0x040032BC RID: 12988
		private string _intermediateFullTypeName;
	}
}
