using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Build.Framework;

namespace System.Web.Compilation
{
	// Token: 0x020007F6 RID: 2038
	internal class AssemblyResolutionResult
	{
		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x06006139 RID: 24889 RVA: 0x00150146 File Offset: 0x0014E346
		// (set) Token: 0x0600613A RID: 24890 RVA: 0x0015014E File Offset: 0x0014E34E
		internal ICollection<string> ResolvedFiles { get; set; }

		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x0600613B RID: 24891 RVA: 0x00150157 File Offset: 0x0014E357
		// (set) Token: 0x0600613C RID: 24892 RVA: 0x0015015F File Offset: 0x0014E35F
		internal ICollection<string> ResolvedFilesWithWarnings { get; set; }

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x0600613D RID: 24893 RVA: 0x00150168 File Offset: 0x0014E368
		// (set) Token: 0x0600613E RID: 24894 RVA: 0x00150170 File Offset: 0x0014E370
		internal ICollection<Assembly> UnresolvedAssemblies { get; set; }

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x0600613F RID: 24895 RVA: 0x00150179 File Offset: 0x0014E379
		// (set) Token: 0x06006140 RID: 24896 RVA: 0x00150181 File Offset: 0x0014E381
		internal ICollection<BuildErrorEventArgs> Errors { get; set; }

		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x06006141 RID: 24897 RVA: 0x0015018A File Offset: 0x0014E38A
		// (set) Token: 0x06006142 RID: 24898 RVA: 0x00150192 File Offset: 0x0014E392
		internal ICollection<BuildWarningEventArgs> Warnings { get; set; }
	}
}
