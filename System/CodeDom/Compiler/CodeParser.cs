using System;
using System.IO;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000671 RID: 1649
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class CodeParser : ICodeParser
	{
		// Token: 0x06003C5B RID: 15451
		public abstract CodeCompileUnit Parse(TextReader codeStream);
	}
}
