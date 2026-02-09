using System;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200067C RID: 1660
	public interface ICodeCompiler
	{
		// Token: 0x06003D24 RID: 15652
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		CompilerResults CompileAssemblyFromDom(CompilerParameters options, CodeCompileUnit compilationUnit);

		// Token: 0x06003D25 RID: 15653
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		CompilerResults CompileAssemblyFromFile(CompilerParameters options, string fileName);

		// Token: 0x06003D26 RID: 15654
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		CompilerResults CompileAssemblyFromSource(CompilerParameters options, string source);

		// Token: 0x06003D27 RID: 15655
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		CompilerResults CompileAssemblyFromDomBatch(CompilerParameters options, CodeCompileUnit[] compilationUnits);

		// Token: 0x06003D28 RID: 15656
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		CompilerResults CompileAssemblyFromFileBatch(CompilerParameters options, string[] fileNames);

		// Token: 0x06003D29 RID: 15657
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		CompilerResults CompileAssemblyFromSourceBatch(CompilerParameters options, string[] sources);
	}
}
