using System;
using System.Text;

namespace MySql.Data.Common
{
	// Token: 0x0200001C RID: 28
	internal class SqlTokenizer
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00007B25 File Offset: 0x00006B25
		public SqlTokenizer(string input)
		{
			this.input = input;
			this.index = -1;
			this.backslashEscapes = true;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00007B42 File Offset: 0x00006B42
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00007B4A File Offset: 0x00006B4A
		public bool AnsiQuotes
		{
			get
			{
				return this.ansiQuotes;
			}
			set
			{
				this.ansiQuotes = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00007B53 File Offset: 0x00006B53
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00007B5B File Offset: 0x00006B5B
		public bool BackslashEscapes
		{
			get
			{
				return this.backslashEscapes;
			}
			set
			{
				this.backslashEscapes = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00007B64 File Offset: 0x00006B64
		public bool IsSize
		{
			get
			{
				return this.isSize;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007B6C File Offset: 0x00006B6C
		public bool Quoted
		{
			get
			{
				return this.quoted;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00007B74 File Offset: 0x00006B74
		public string NextToken()
		{
			char c = '\0';
			bool flag = false;
			char c2 = '\0';
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = false;
			bool flag3 = false;
			this.quoted = (this.isSize = false);
			while (this.index + 1 < this.input.Length)
			{
				char c3 = this.input[++this.index];
				if (flag)
				{
					stringBuilder.Append(c3);
					flag = false;
				}
				else
				{
					if (c3 == c2)
					{
						this.quoted = true;
						return stringBuilder.ToString();
					}
					if (c2 != '\0')
					{
						stringBuilder.Append(c3);
					}
					else if (c3 == '`' || (c3 == '"' && this.AnsiQuotes))
					{
						c2 = c3;
					}
					else if (c3 == '/' && c == '*' && flag2)
					{
						flag2 = false;
					}
					else if (c3 == '*' && c == '/')
					{
						flag2 = true;
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					else if (flag2 || flag3)
					{
						if (flag3 && c3 == '\n')
						{
							flag3 = false;
						}
					}
					else if (c3 == '\\' && this.BackslashEscapes)
					{
						flag = true;
						stringBuilder.Append(c3);
					}
					else if (c3 == '#')
					{
						flag3 = true;
					}
					else if (c3 == '-' && c == '-')
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
						flag3 = true;
					}
					else
					{
						if ((c3 == ',' || c3 == ')' || c3 == '(') && stringBuilder.Length == 0)
						{
							this.inParamters = true;
							return c3.ToString();
						}
						if (char.IsWhiteSpace(c3) || c3 == '(' || c3 == ')' || (c3 == ',' && !this.inSize))
						{
							if (c3 == ',' || (c3 == ')' && !this.inSize))
							{
								this.index--;
							}
							if (c3 == ')' && this.inSize)
							{
								this.isSize = true;
								this.inSize = false;
							}
							if (c3 == '(' && this.inParamters)
							{
								this.inSize = true;
							}
							if (stringBuilder.Length > 0)
							{
								return stringBuilder.ToString();
							}
						}
						else
						{
							stringBuilder.Append(c3);
						}
					}
				}
				c = c3;
			}
			return null;
		}

		// Token: 0x04000143 RID: 323
		private string input;

		// Token: 0x04000144 RID: 324
		private int index;

		// Token: 0x04000145 RID: 325
		private bool ansiQuotes;

		// Token: 0x04000146 RID: 326
		private bool backslashEscapes;

		// Token: 0x04000147 RID: 327
		private bool inSize;

		// Token: 0x04000148 RID: 328
		private bool isSize;

		// Token: 0x04000149 RID: 329
		private bool quoted;

		// Token: 0x0400014A RID: 330
		private bool inParamters;
	}
}
