using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000636 RID: 1590
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeGotoStatement : CodeStatement
	{
		// Token: 0x060039D8 RID: 14808 RVA: 0x000F2856 File Offset: 0x000F0A56
		public CodeGotoStatement()
		{
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x000F285E File Offset: 0x000F0A5E
		public CodeGotoStatement(string label)
		{
			this.Label = label;
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x060039DA RID: 14810 RVA: 0x000F286D File Offset: 0x000F0A6D
		// (set) Token: 0x060039DB RID: 14811 RVA: 0x000F2875 File Offset: 0x000F0A75
		public string Label
		{
			get
			{
				return this.label;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException("value");
				}
				this.label = value;
			}
		}

		// Token: 0x04002BA9 RID: 11177
		private string label;
	}
}
