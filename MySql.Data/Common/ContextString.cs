using System;
using System.Collections;
using System.Text;

namespace MySql.Data.Common
{
	// Token: 0x0200004C RID: 76
	internal class ContextString
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x0001AD89 File Offset: 0x00019D89
		public ContextString(string contextMarkers, bool escapeBackslash)
		{
			this.contextMarkers = contextMarkers;
			this.escapeBackslash = escapeBackslash;
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0001AD9F File Offset: 0x00019D9F
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0001ADA7 File Offset: 0x00019DA7
		public string ContextMarkers
		{
			get
			{
				return this.contextMarkers;
			}
			set
			{
				this.contextMarkers = value;
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001ADB0 File Offset: 0x00019DB0
		public int IndexOf(string src, string target)
		{
			return this.IndexOf(src, target, 0);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001ADBC File Offset: 0x00019DBC
		public int IndexOf(string src, string target, int startIndex)
		{
			int num = src.IndexOf(target, startIndex);
			while (num != -1 && this.IndexInQuotes(src, num, startIndex))
			{
				num = src.IndexOf(target, num + 1);
			}
			return num;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001ADF0 File Offset: 0x00019DF0
		private bool IndexInQuotes(string src, int index, int startIndex)
		{
			char c = '\0';
			bool flag = false;
			for (int i = startIndex; i < index; i++)
			{
				char c2 = src[i];
				int num = this.contextMarkers.IndexOf(c2);
				if (num > -1 && c == this.contextMarkers[num] && !flag)
				{
					c = '\0';
				}
				else if (c == '\0' && num > -1 && !flag)
				{
					c = c2;
				}
				else if (c2 == '\\' && this.escapeBackslash)
				{
					flag = !flag;
				}
			}
			return c != '\0' || flag;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001AE68 File Offset: 0x00019E68
		public int IndexOf(string src, char target)
		{
			char c = '\0';
			bool flag = false;
			int num = 0;
			foreach (char c2 in src)
			{
				int num2 = this.contextMarkers.IndexOf(c2);
				if (num2 > -1 && c == this.contextMarkers[num2] && !flag)
				{
					c = '\0';
				}
				else if (c == '\0' && num2 > -1 && !flag)
				{
					c = c2;
				}
				else
				{
					if (c == '\0' && c2 == target)
					{
						return num;
					}
					if (c2 == '\\' && this.escapeBackslash)
					{
						flag = !flag;
					}
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001AF00 File Offset: 0x00019F00
		public string[] Split(string src, string delimiters)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			char c = '\0';
			foreach (char c2 in src)
			{
				if (delimiters.IndexOf(c2) != -1 && !flag)
				{
					if (c != '\0')
					{
						stringBuilder.Append(c2);
					}
					else if (stringBuilder.Length > 0)
					{
						arrayList.Add(stringBuilder.ToString());
						stringBuilder.Remove(0, stringBuilder.Length);
					}
				}
				else if (c2 == '\\' && this.escapeBackslash)
				{
					flag = !flag;
				}
				else
				{
					int num = this.contextMarkers.IndexOf(c2);
					if (!flag && num != -1)
					{
						if (num % 2 == 1)
						{
							if (c == this.contextMarkers[num - 1])
							{
								c = '\0';
							}
						}
						else if (c == this.contextMarkers[num + 1])
						{
							c = '\0';
						}
						else if (c == '\0')
						{
							c = c2;
						}
					}
					stringBuilder.Append(c2);
				}
			}
			if (stringBuilder.Length > 0)
			{
				arrayList.Add(stringBuilder.ToString());
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x040002F9 RID: 761
		private string contextMarkers;

		// Token: 0x040002FA RID: 762
		private bool escapeBackslash;
	}
}
