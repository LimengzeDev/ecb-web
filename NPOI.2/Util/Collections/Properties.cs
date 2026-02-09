using System;
using System.Collections;
using System.IO;
using System.Text;

namespace NPOI.Util.Collections
{
	// Token: 0x0200018E RID: 398
	public class Properties
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x00026E5F File Offset: 0x0002505F
		public Properties()
		{
			this._col = new Hashtable();
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00026E74 File Offset: 0x00025074
		public string Remove(string key)
		{
			string result = (string)this._col[key];
			this._col.Remove(key);
			return result;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00026EA0 File Offset: 0x000250A0
		public IEnumerator GetEnumerator()
		{
			return this._col.GetEnumerator();
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00026EAD File Offset: 0x000250AD
		public bool ContainsKey(string key)
		{
			return this._col.ContainsKey(key);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00026EBB File Offset: 0x000250BB
		public virtual void Add(string key, string value)
		{
			this._col[key] = value;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00026ECC File Offset: 0x000250CC
		public void AddAll(Properties col)
		{
			foreach (object obj in col.Keys)
			{
				string key = (string)obj;
				this._col[key] = col[key];
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00026F34 File Offset: 0x00025134
		public int Count
		{
			get
			{
				return this._col.Count;
			}
		}

		// Token: 0x1700046A RID: 1130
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

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00026F63 File Offset: 0x00025163
		public ICollection Keys
		{
			get
			{
				return this._col.Keys;
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00026F70 File Offset: 0x00025170
		public void Clear()
		{
			this._col.Clear();
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00026F80 File Offset: 0x00025180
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

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00027158 File Offset: 0x00025358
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

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000272E0 File Offset: 0x000254E0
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

		// Token: 0x040005EB RID: 1515
		private const string whiteSpaceChars = " \t\r\n\f";

		// Token: 0x040005EC RID: 1516
		private const string keyValueSeparators = "=: \t\r\n\f";

		// Token: 0x040005ED RID: 1517
		private const string strictKeyValueSeparators = "=:";

		// Token: 0x040005EE RID: 1518
		private Hashtable _col;
	}
}
