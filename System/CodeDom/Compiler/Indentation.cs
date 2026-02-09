using System;
using System.Text;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000680 RID: 1664
	internal class Indentation
	{
		// Token: 0x06003D60 RID: 15712 RVA: 0x000FB523 File Offset: 0x000F9723
		internal Indentation(IndentedTextWriter writer, int indent)
		{
			this.writer = writer;
			this.indent = indent;
			this.s = null;
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06003D61 RID: 15713 RVA: 0x000FB540 File Offset: 0x000F9740
		internal string IndentationString
		{
			get
			{
				if (this.s == null)
				{
					string tabString = this.writer.TabString;
					StringBuilder stringBuilder = new StringBuilder(this.indent * tabString.Length);
					for (int i = 0; i < this.indent; i++)
					{
						stringBuilder.Append(tabString);
					}
					this.s = stringBuilder.ToString();
				}
				return this.s;
			}
		}

		// Token: 0x04002C9B RID: 11419
		private IndentedTextWriter writer;

		// Token: 0x04002C9C RID: 11420
		private int indent;

		// Token: 0x04002C9D RID: 11421
		private string s;
	}
}
