using System;
using System.IO;
using System.Text;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B1 RID: 177
	public sealed class TextGenerator
	{
		// Token: 0x06000BC6 RID: 3014 RVA: 0x0001D5C1 File Offset: 0x0001B7C1
		public TextGenerator(TextWriter writer, string lineBreak)
		{
			this.writer = writer;
			this.lineBreak = lineBreak;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0001D5E9 File Offset: 0x0001B7E9
		public void Indent()
		{
			this.indent.Append("  ");
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0001D5FC File Offset: 0x0001B7FC
		public void Outdent()
		{
			if (this.indent.Length == 0)
			{
				throw new InvalidOperationException("Too many calls to Outdent()");
			}
			this.indent.Length -= 2;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0001D629 File Offset: 0x0001B829
		public void WriteLine(string text)
		{
			this.Print(text);
			this.Print("\n");
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0001D63D File Offset: 0x0001B83D
		public void WriteLine(string format, params object[] args)
		{
			this.WriteLine(string.Format(format, args));
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0001D64C File Offset: 0x0001B84C
		public void WriteLine()
		{
			this.WriteLine("");
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0001D65C File Offset: 0x0001B85C
		public void Print(string text)
		{
			int num = 0;
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == '\n')
				{
					this.Write(text.Substring(num, i - num));
					this.Write(this.lineBreak);
					num = i + 1;
					this.atStartOfLine = true;
				}
			}
			this.Write(text.Substring(num));
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0001D6BB File Offset: 0x0001B8BB
		public void Write(string format, params object[] args)
		{
			this.Write(string.Format(format, args));
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0001D6CA File Offset: 0x0001B8CA
		private void Write(string data)
		{
			if (data.Length == 0)
			{
				return;
			}
			if (this.atStartOfLine)
			{
				this.atStartOfLine = false;
				this.writer.Write(this.indent);
			}
			this.writer.Write(data);
		}

		// Token: 0x040002B6 RID: 694
		private readonly string lineBreak;

		// Token: 0x040002B7 RID: 695
		private readonly TextWriter writer;

		// Token: 0x040002B8 RID: 696
		private bool atStartOfLine = true;

		// Token: 0x040002B9 RID: 697
		private readonly StringBuilder indent = new StringBuilder();
	}
}
