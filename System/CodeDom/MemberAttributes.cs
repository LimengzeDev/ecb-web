using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000669 RID: 1641
	[ComVisible(true)]
	[Serializable]
	public enum MemberAttributes
	{
		// Token: 0x04002C32 RID: 11314
		Abstract = 1,
		// Token: 0x04002C33 RID: 11315
		Final,
		// Token: 0x04002C34 RID: 11316
		Static,
		// Token: 0x04002C35 RID: 11317
		Override,
		// Token: 0x04002C36 RID: 11318
		Const,
		// Token: 0x04002C37 RID: 11319
		New = 16,
		// Token: 0x04002C38 RID: 11320
		Overloaded = 256,
		// Token: 0x04002C39 RID: 11321
		Assembly = 4096,
		// Token: 0x04002C3A RID: 11322
		FamilyAndAssembly = 8192,
		// Token: 0x04002C3B RID: 11323
		Family = 12288,
		// Token: 0x04002C3C RID: 11324
		FamilyOrAssembly = 16384,
		// Token: 0x04002C3D RID: 11325
		Private = 20480,
		// Token: 0x04002C3E RID: 11326
		Public = 24576,
		// Token: 0x04002C3F RID: 11327
		AccessMask = 61440,
		// Token: 0x04002C40 RID: 11328
		ScopeMask = 15,
		// Token: 0x04002C41 RID: 11329
		VTableMask = 240
	}
}
