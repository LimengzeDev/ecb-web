using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace YunEdu.Common
{
	// Token: 0x0200000C RID: 12
	public class CollectionCommon
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00005B98 File Offset: 0x00004B98
		public string ConvertToAbsluteUrl(string relativeAddress, string absoluteAddress)
		{
			string text = "";
			bool flag = DataValidator.IsUrl(relativeAddress);
			string result;
			if (flag)
			{
				result = relativeAddress;
			}
			else
			{
				bool flag2 = DataValidator.IsUrl(absoluteAddress);
				if (flag2)
				{
					try
					{
						Uri baseUri = new Uri(absoluteAddress);
						text = new Uri(baseUri, relativeAddress).ToString();
					}
					catch (InvalidOperationException ex)
					{
						this.m_CollectionMessage = ex.Message;
					}
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005C0C File Offset: 0x00004C0C
		public static string CreateKeyWord(string conStr, int num)
		{
			string text = "";
			bool flag = string.IsNullOrEmpty(conStr);
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				bool flag2 = num < 2;
				if (flag2)
				{
					num = 2;
				}
				conStr = conStr.Replace(Convert.ToChar(32).ToString(), "");
				conStr = conStr.Replace(Convert.ToChar(9).ToString(), "");
				conStr = conStr.Replace("&nbsp;".ToString(), "");
				conStr = conStr.Replace(" ".ToString(), "");
				conStr = conStr.Replace("(".ToString(), "");
				conStr = conStr.Replace(")".ToString(), "");
				conStr = conStr.Replace("<".ToString(), "");
				conStr = conStr.Replace(">".ToString(), "");
				bool flag3 = num >= conStr.Length;
				if (flag3)
				{
					result = "|" + conStr.Substring(0, conStr.Length) + "|";
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < conStr.Length; i++)
					{
						bool flag4 = i + num > conStr.Length;
						if (flag4)
						{
							break;
						}
						stringBuilder.Append("|" + conStr.Substring(i, num));
					}
					text = stringBuilder.ToString();
					bool flag5 = text.Length < 254;
					if (flag5)
					{
						result = text + "|";
					}
					else
					{
						result = text.Substring(0, 254) + "|";
					}
				}
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005DD0 File Offset: 0x00004DD0
		public ArrayList GetArray(string code, string wordsBegin, string wordsEnd)
		{
			ArrayList arrayList = new ArrayList();
			try
			{
				Regex regex = new Regex(wordsBegin + "(?<title>[\\s\\S]+?)" + wordsEnd, RegexOptions.IgnoreCase | RegexOptions.Compiled);
				Match match = regex.Match(code);
				while (match.Success)
				{
					bool flag = !arrayList.Contains(match.Groups["title"].ToString());
					if (flag)
					{
						arrayList.Add(match.Groups["title"].ToString());
					}
					match = match.NextMatch();
				}
			}
			catch (ArgumentException ex)
			{
				this.m_CollectionMessage = ex.Message;
			}
			return arrayList;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005E88 File Offset: 0x00004E88
		public string GetHttpPage(Uri url, string coding)
		{
			string result = "";
			bool flag = string.IsNullOrEmpty(coding);
			if (flag)
			{
				coding = "gb2312";
			}
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				Stream responseStream = httpWebResponse.GetResponseStream();
				result = new StreamReader(responseStream, Encoding.GetEncoding(coding)).ReadToEnd();
				responseStream.Close();
				httpWebResponse.Close();
			}
			catch (NotSupportedException ex)
			{
				this.m_CollectionMessage = ex.Message;
			}
			catch (InvalidOperationException ex2)
			{
				this.m_CollectionMessage = ex2.Message;
			}
			catch (IOException ex3)
			{
				this.m_CollectionMessage = ex3.Message;
			}
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005F60 File Offset: 0x00004F60
		public string GetHttpPageProxy(Uri url, string coding)
		{
			string result = "";
			bool flag = string.IsNullOrEmpty(coding);
			if (flag)
			{
				coding = "gb2312";
			}
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				Stream responseStream = httpWebResponse.GetResponseStream();
				result = new StreamReader(responseStream, Encoding.GetEncoding(coding)).ReadToEnd();
				responseStream.Close();
				httpWebResponse.Close();
			}
			catch (NotSupportedException ex)
			{
				this.m_CollectionMessage = ex.Message;
			}
			catch (InvalidOperationException ex2)
			{
				this.m_CollectionMessage = ex2.Message;
			}
			catch (IOException ex3)
			{
				this.m_CollectionMessage = ex3.Message;
			}
			return result;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006038 File Offset: 0x00005038
		public string GetInterceptionString(string conStr, string startStr, string overStr)
		{
			return this.GetInterceptionString(conStr, startStr, overStr, false, false);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006058 File Offset: 0x00005058
		public string GetInterceptionString(string conStr, string startStr, string overStr, bool incluL, bool incluR)
		{
			int num = 0;
			string result = "";
			int i = 0;
			bool flag = !string.IsNullOrEmpty(conStr) && !string.IsNullOrEmpty(startStr) && !string.IsNullOrEmpty(overStr);
			if (flag)
			{
				conStr = conStr.Replace("\n", "\r\n").Replace("\r\r\n", "\r\n");
				try
				{
					Regex regex = new Regex(startStr, RegexOptions.IgnoreCase | RegexOptions.Compiled);
					Match match = regex.Match(conStr);
					bool success = match.Success;
					if (success)
					{
						try
						{
							num = match.Index;
							bool flag2 = num <= 0;
							if (flag2)
							{
								return result;
							}
							bool flag3 = !incluL;
							if (flag3)
							{
								num += match.Length;
							}
						}
						catch (ArgumentOutOfRangeException ex)
						{
							this.m_CollectionMessage = ex.Message;
						}
					}
					else
					{
						try
						{
							num = conStr.IndexOf(startStr, 1, StringComparison.OrdinalIgnoreCase);
							bool flag4 = num <= 0;
							if (flag4)
							{
								return result;
							}
							bool flag5 = !incluL;
							if (flag5)
							{
								num += startStr.Length;
							}
						}
						catch (ArgumentOutOfRangeException ex2)
						{
							this.m_CollectionMessage = ex2.Message;
						}
					}
					Regex regex2 = new Regex(overStr, RegexOptions.IgnoreCase | RegexOptions.Compiled);
					Match match2 = regex2.Match(conStr);
					int num2 = 0;
					while (i < num)
					{
						bool success2 = match2.Success;
						if (success2)
						{
							try
							{
								i = match2.Index;
								bool flag6 = i <= 0;
								if (flag6)
								{
									return result;
								}
								if (incluR)
								{
									i += match2.Length;
								}
							}
							catch (ArgumentOutOfRangeException ex3)
							{
								this.m_CollectionMessage = ex3.Message;
							}
							match2 = match2.NextMatch();
						}
						else
						{
							try
							{
								i = conStr.IndexOf(overStr, 1, StringComparison.OrdinalIgnoreCase);
								bool flag7 = i <= 0;
								if (flag7)
								{
									return result;
								}
								if (incluR)
								{
									i += overStr.Length;
								}
							}
							catch (ArgumentOutOfRangeException ex4)
							{
								this.m_CollectionMessage = ex4.Message;
							}
						}
						num2++;
					}
					bool flag8 = num > 0 && i - num > 0;
					if (flag8)
					{
						result = conStr.Substring(num, i - num);
					}
				}
				catch (ArgumentException ex5)
				{
					this.m_CollectionMessage = ex5.Message;
				}
			}
			return result;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006310 File Offset: 0x00005310
		public string GetPaing(string code, string wordsBegin, string wordsEnd)
		{
			string interceptionString = this.GetInterceptionString(code, wordsBegin, wordsEnd);
			bool flag = string.IsNullOrEmpty(interceptionString);
			if (flag)
			{
				code = code.Trim();
				code = code.Replace(" ", "%20");
				code = code.Replace(",", "");
				code = code.Replace("'", "");
				code = code.Replace("\"", "");
				code = code.Replace("<", "");
				code = code.Replace(">", "");
				code = code.Replace("&nbsp;", "");
			}
			return interceptionString;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000063C4 File Offset: 0x000053C4
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000063DC File Offset: 0x000053DC
		public string CollectionMessage
		{
			get
			{
				return this.m_CollectionMessage;
			}
			set
			{
				this.m_CollectionMessage = value;
			}
		}

		// Token: 0x04000019 RID: 25
		private string m_CollectionMessage;
	}
}
