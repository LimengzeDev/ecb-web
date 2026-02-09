using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000659 RID: 1625
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeConstructor : CodeMemberMethod
	{
		// Token: 0x06003AD8 RID: 15064 RVA: 0x000F3DB0 File Offset: 0x000F1FB0
		public CodeTypeConstructor()
		{
			base.Name = ".cctor";
		}
	}
}
