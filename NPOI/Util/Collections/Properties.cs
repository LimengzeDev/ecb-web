using System;
using System.Collections;
using System.IO;
using System.Text;

namespace NPOI.Util.Collections
{
	// Token: 0x0200057D RID: 1405
	public class Properties
	{
		// Token: 0x06002F90 RID: 12176 RVA: 0x0009A8DC File Offset: 0x00098ADC
		public Properties()
		{
			this._col = new Hashtable();
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x0009A8F0 File Offset: 0x00098AF0
		public string Remove(string key)
		{
			string result = (string)this._col[key];
			this._col.Remove(key);
			return result;
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x0009A91C File Offset: 0x00098B1C
		public IEnumerator GetEnumerator()
		{
			return this._col.GetEnumerator();
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x0009A929 File Offset: 0x00098B29
		public bool ContainsKey(string key)
		{
			return this._col.ContainsKey(key);
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x0009A937 File Offset: 0x00098B37
		public virtual void Add(string key, string value)
		{
			this._col[key] = value;
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x0009A948 File Offset: 0x00098B48
		public void AddAll(Properties col)
		{
			foreach (object obj in col.Keys)
			{
				string key = (string)obj;
				this._col[key] = col[key];
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002F96 RID: 12182 RVA: 0x0009A9B0 File Offset: 0x00098BB0
		public int Count
		{
			get
			{
				return this._col.Count;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		public virtual string this[string key]
		{
			get
			{
				return (string)this._col[key];
			}
			set
			{
				this._col[key] = value;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x0009A9DF File Offset: 0x00098BDF
		public ICollection Keys
		{
			get
			{
				return this._col.Keys;
			}
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x0009A9EC File Offset: 0x00098BEC
		public void Clear()
		{
			this._col.Clear();
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x0009A9FC File Offset: 0x00098BFC
		public void Load(Stream inStream)
		{
			StreamReader streamReader = new StreamReader(inStream, Encoding.GetEncoding(1252));
			for (;;)
			{
				string text = streamReader.ReadLine();
				if (text == null)
				{
					break;
				}
				if (text.Length > 0)
				{
					int length = text.Length;
					int num = 0;
					while (num < length && " \t\r\n\f".IndexOf(text[num]) != -1)
					{
						num++;
					}
					if (num != length)
					{
						char c = text[num];
						if (c != '#' && c != '!')
						{
							while (this.ContinueLine(text))
							{
								string text2 = streamReader.ReadLine();
								if (text2 == null)
								{
									text2 = "";
								}
								string str = text.Substring(0, length - 1);
								int num2 = 0;
								while (num2 < text2.Length && " \t\r\n\f".IndexOf(text2[num2]) != -1)
								{
									num2++;
								}
								text2 = text2.Substring(num2, text2.Length - num2);
								text = str + text2;
								length = text.Length;
							}
							int i;
							for (i = num; i < length; i++)
							{
								char c2 = text[i];
								if (c2 == '\\')
								{
									i++;
								}
								else if ("=: \t\r\n\f".IndexOf(c2) != -1)
								{
									break;
								}
							}
							int num3 = i;
							while (num3 < length && " \t\r\n\f".IndexOf(text[num3]) != -1)
							{
								num3++;
							}
							if (num3 < length && "=:".IndexOf(text[num3]) != -1)
							{
								num3++;
							}
							while (num3 < length && " \t\r\n\f".IndexOf(text[num3]) != -1)
							{
								num3++;
							}
							string text3 = text.Substring(num, i - num);
							string text4 = (i < length) ? text.Substring(num3, length - num3) : "";
							text3 = this.LoadConvert(text3);
							text4 = this.LoadConvert(text4);
							this.Add(text3, text4);
						}
					}
				}
			}
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x0009ABD4 File Offset: 0x00098DD4
		private string LoadConvert(string theString)
		{
			int length = theString.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			int i = 0;
			while (i < length)
			{
				char c = theString[i++];
				if (c == '\\')
				{
					c = theString[i++];
					if (c == 'u')
					{
						int num = 0;
						int j = 0;
						while (j < 4)
						{
							c = theString[i++];
							char c2 = c;
							switch (c2)
							{
							case '0':
							case '1':
							case '2':
							case '3':
							case '4':
							case '5':
							case '6':
							case '7':
							case '8':
							case '9':
								num = (num << 4) + (int)c - 48;
								break;
							case ':':
							case ';':
							case '<':
							case '=':
							case '>':
							case '?':
							case '@':
								goto IL_10E;
							case 'A':
							case 'B':
							case 'C':
							case 'D':
							case 'E':
							case 'F':
								num = (num << 4) + 10 + (int)c - 65;
								break;
							default:
								switch (c2)
								{
								case 'a':
								case 'b':
								case 'c':
								case 'd':
								case 'e':
								case 'f':
									num = (num << 4) + 10 + (int)c - 97;
									break;
								default:
									goto IL_10E;
								}
								break;
							}
							j++;
							continue;
							IL_10E:
							throw new ArgumentException("Malformed \\uxxxx encoding.");
						}
						stringBuilder.Append((char)num);
					}
					else
					{
						if (c == 't')
						{
							c = '\t';
						}
						else if (c == 'r')
						{
							c = '\r';
						}
						else if (c == 'n')
						{
							c = '\n';
						}
						else if (c == 'f')
						{
							c = '\f';
						}
						stringBuilder.Append(c);
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x0009AD5C File Offset: 0x00098F5C
		private bool ContinueLine(string line)
		{
			int num = 0;
			int num2 = line.Length - 1;
			while (num2 >= 0 && line[num2--] == '\\')
			{
				num++;
			}
			return num % 2 == 1;
		}

		// Token: 0x040017CF RID: 6095
		private const string whiteSpaceChars = " \t\r\n\f";

		// Token: 0x040017D0 RID: 6096
		private const string keyValueSeparators = "=: \t\r\n\f";

		// Token: 0x040017D1 RID: 6097
		private const string strictKeyValueSeparators = "=:";

		// Token: 0x040017D2 RID: 6098
		private Hashtable _col;
	}
}
