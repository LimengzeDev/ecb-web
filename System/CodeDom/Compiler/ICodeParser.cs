using System;
using System.IO;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200067E RID: 1662
	public interface ICodeParser
	{
		// Token: 0x06003D35 RID: 15669
		CodeCompileUnit Parse(TextReader codeStream);
	}
}
