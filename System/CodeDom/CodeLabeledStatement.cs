using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000639 RID: 1593
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeLabeledStatement : CodeStatement
	{
		// Token: 0x060039EA RID: 14826 RVA: 0x000F296E File Offset: 0x000F0B6E
		public CodeLabeledStatement()
		{
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x000F2976 File Offset: 0x000F0B76
		public CodeLabeledStatement(string label)
		{
			this.label = label;
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x000F2985 File Offset: 0x000F0B85
		public CodeLabeledStatement(string label, CodeStatement statement)
		{
			this.label = label;
			this.statement = statement;
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060039ED RID: 14829 RVA: 0x000F299B File Offset: 0x000F0B9B
		// (set) Token: 0x060039EE RID: 14830 RVA: 0x000F29B1 File Offset: 0x000F0BB1
		public string Label
		{
			get
			{
				if (this.label != null)
				{
					return this.label;
				}
				return string.Empty;
			}
			set
			{
				this.label = value;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060039EF RID: 14831 RVA: 0x000F29BA File Offset: 0x000F0BBA
		// (set) Token: 0x060039F0 RID: 14832 RVA: 0x000F29C2 File Offset: 0x000F0BC2
		public CodeStatement Statement
		{
			get
			{
				return this.statement;
			}
			set
			{
				this.statement = value;
			}
		}

		// Token: 0x04002BB0 RID: 11184
		private string label;

		// Token: 0x04002BB1 RID: 11185
		private CodeStatement statement;
	}
}
