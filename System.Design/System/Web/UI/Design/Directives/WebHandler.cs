using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x0200018F RID: 399
	internal class WebHandler
	{
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x0005462E File Offset: 0x0005282E
		// (set) Token: 0x06000E83 RID: 3715 RVA: 0x00054636 File Offset: 0x00052836
		public string Class { get; set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x0005463F File Offset: 0x0005283F
		// (set) Token: 0x06000E85 RID: 3717 RVA: 0x00054647 File Offset: 0x00052847
		public string CodeBehind { get; set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00054650 File Offset: 0x00052850
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00054658 File Offset: 0x00052858
		public string CompilerOptions { get; set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00054661 File Offset: 0x00052861
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x00054669 File Offset: 0x00052869
		[Filterable(false)]
		public bool Debug { get; set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00054672 File Offset: 0x00052872
		// (set) Token: 0x06000E8B RID: 3723 RVA: 0x0005467A File Offset: 0x0005287A
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00054683 File Offset: 0x00052883
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x0005468B File Offset: 0x0005288B
		[Filterable(false)]
		[TypeConverter(typeof(WarningLevelConverter))]
		public WarningLevel WarningLevel { get; set; }
	}
}
