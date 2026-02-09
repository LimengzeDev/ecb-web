using System;

namespace NPOI.Util.Collections
{
	// Token: 0x0200057E RID: 1406
	public class StringTokenizer
	{
		// Token: 0x06002F9E RID: 12190 RVA: 0x0009AD93 File Offset: 0x00098F93
		public StringTokenizer(string str) : this(str, " \t\n\r\f", false)
		{
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x0009ADA2 File Offset: 0x00098FA2
		public StringTokenizer(string str, string delim) : this(str, delim, false)
		{
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x0009ADAD File Offset: 0x00098FAD
		public StringTokenizer(string str, string delim, bool retDelims)
		{
			this.len = str.Length;
			this.str = str;
			this.delim = delim;
			this.retDelims = retDelims;
			this.pos = 0;
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x0009ADE0 File Offset: 0x00098FE0
		public bool HasMoreTokens()
		{
			if (!this.retDelims)
			{
				while (this.pos < this.len && this.delim.IndexOf(this.str[this.pos]) >= 0)
				{
					this.pos++;
				}
			}
			return this.pos < this.len;
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x0009AE40 File Offset: 0x00099040
		public string NextToken(string delim)
		{
			this.delim = delim;
			return this.NextToken();
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x0009AE50 File Offset: 0x00099050
		public string NextToken()
		{
			if (this.pos < this.len && this.delim.IndexOf(this.str[this.pos]) >= 0)
			{
				if (this.retDelims)
				{
					return this.str.Substring(this.pos++, 1);
				}
				while (++this.pos < this.len && this.delim.IndexOf(this.str[this.pos]) >= 0)
				{
				}
			}
			if (this.pos < this.len)
			{
				int num = this.pos;
				while (++this.pos < this.len && this.delim.IndexOf(this.str[this.pos]) < 0)
				{
				}
				return this.str.Substring(num, this.pos - num);
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x0009AF50 File Offset: 0x00099150
		public int CountTokens()
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			int i = this.pos;
			while (i < this.len)
			{
				if (this.delim.IndexOf(this.str[i++]) >= 0)
				{
					if (flag)
					{
						num++;
						flag = false;
					}
					num2++;
				}
				else
				{
					flag = true;
					while (i < this.len && this.delim.IndexOf(this.str[i]) < 0)
					{
						i++;
					}
				}
			}
			if (flag)
			{
				num++;
			}
			if (!this.retDelims)
			{
				return num;
			}
			return num + num2;
		}

		// Token: 0x040017D3 RID: 6099
		private int pos;

		// Token: 0x040017D4 RID: 6100
		private string str;

		// Token: 0x040017D5 RID: 6101
		private int len;

		// Token: 0x040017D6 RID: 6102
		private string delim;

		// Token: 0x040017D7 RID: 6103
		private bool retDelims;
	}
}
