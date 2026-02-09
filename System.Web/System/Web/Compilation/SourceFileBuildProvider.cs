using System;
using System.CodeDom;
using System.Collections;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000862 RID: 2146
	internal sealed class SourceFileBuildProvider : InternalBuildProvider
	{
		// Token: 0x17001C77 RID: 7287
		// (get) Token: 0x0600656C RID: 25964 RVA: 0x00164B56 File Offset: 0x00162D56
		public override CompilerType CodeCompilerType
		{
			get
			{
				return CompilationUtil.GetCompilerInfoFromVirtualPath(base.VirtualPathObject);
			}
		}

		// Token: 0x0600656D RID: 25965 RVA: 0x00164B64 File Offset: 0x00162D64
		private void EnsureCodeCompileUnit()
		{
			if (this._snippetCompileUnit == null)
			{
				string value = Util.StringFromVirtualPath(base.VirtualPathObject);
				this._snippetCompileUnit = new CodeSnippetCompileUnit(value);
				this._snippetCompileUnit.LinePragma = BaseCodeDomTreeGenerator.CreateCodeLinePragmaHelper(base.VirtualPath, 1);
			}
		}

		// Token: 0x0600656E RID: 25966 RVA: 0x00164BA8 File Offset: 0x00162DA8
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			this.EnsureCodeCompileUnit();
			assemblyBuilder.AddCodeCompileUnit(this, this._snippetCompileUnit);
		}

		// Token: 0x0600656F RID: 25967 RVA: 0x00164BBD File Offset: 0x00162DBD
		protected internal override CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			this.EnsureCodeCompileUnit();
			linePragmasTable = new Hashtable();
			linePragmasTable[1] = this._snippetCompileUnit.LinePragma;
			return this._snippetCompileUnit;
		}

		// Token: 0x17001C78 RID: 7288
		// (get) Token: 0x06006570 RID: 25968 RVA: 0x00164BEA File Offset: 0x00162DEA
		// (set) Token: 0x06006571 RID: 25969 RVA: 0x00164BF2 File Offset: 0x00162DF2
		internal BuildProvider OwningBuildProvider
		{
			get
			{
				return this._owningBuildProvider;
			}
			set
			{
				this._owningBuildProvider = value;
			}
		}

		// Token: 0x04003432 RID: 13362
		private CodeSnippetCompileUnit _snippetCompileUnit;

		// Token: 0x04003433 RID: 13363
		private BuildProvider _owningBuildProvider;
	}
}
