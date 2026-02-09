using System;

namespace NPOI.Util.Collections
{
	// Token: 0x020001C6 RID: 454
	public class StringTokenizer
	{
		// Token: 0x0600113B RID: 4411 RVA: 0x0002DFE3 File Offset: 0x0002C1E3
		public StringTokenizer(string str) : this(str, " \t\n\r\f", false)
		{
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0002DFF2 File Offset: 0x0002C1F2
		public StringTokenizer(string str, string delim) : this(str, delim, false)
		{
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0002DFFD File Offset: 0x0002C1FD
		public StringTokenizer(string str, string delim, bool retDelims)
		{
			this.len = str.Length;
			this.str = str;
			this.delim = delim;
			this.retDelims = retDelims;
			this.pos = 0;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0002E030 File Offset: 0x0002C230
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

		// Token: 0x0600113F RID: 4415 RVA: 0x0002E090 File Offset: 0x0002C290
		public string NextToken(string delim)
		{
			this.delim = delim;
			return this.NextToken();
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0002E0A0 File Offset: 0x0002C2A0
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

		// Token: 0x06001141 RID: 4417 RVA: 0x0002E1A0 File Offset: 0x0002C3A0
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

		// Token: 0x04000776 RID: 1910
		private int pos;

		// Token: 0x04000777 RID: 1911
		private string str;

		// Token: 0x04000778 RID: 1912
		private int len;

		// Token: 0x04000779 RID: 1913
		private string delim;

		// Token: 0x0400077A RID: 1914
		private bool retDelims;
	}
}
