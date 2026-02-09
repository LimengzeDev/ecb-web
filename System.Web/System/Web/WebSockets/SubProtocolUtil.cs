using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.WebSockets
{
	// Token: 0x020001BD RID: 445
	internal static class SubProtocolUtil
	{
		// Token: 0x06001703 RID: 5891 RVA: 0x00048473 File Offset: 0x00046673
		public static bool IsValidSubProtocolName(string subprotocol)
		{
			return !string.IsNullOrEmpty(subprotocol) && subprotocol.All(new Func<char, bool>(SubProtocolUtil.IsValidSubProtocolChar));
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00048491 File Offset: 0x00046691
		private static bool IsValidSubProtocolChar(char c)
		{
			return '!' <= c && c <= '~' && !SubProtocolUtil.IsSeparatorChar(c);
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x000484A8 File Offset: 0x000466A8
		private static bool IsSeparatorChar(char c)
		{
			if (c <= ',')
			{
				if (c <= ' ')
				{
					if (c != '\t' && c != ' ')
					{
						return false;
					}
				}
				else if (c != '"')
				{
					switch (c)
					{
					case '(':
					case ')':
					case ',':
						break;
					case '*':
					case '+':
						return false;
					default:
						return false;
					}
				}
			}
			else if (c <= '@')
			{
				if (c != '/')
				{
					switch (c)
					{
					case ':':
					case ';':
					case '<':
					case '=':
					case '>':
					case '?':
					case '@':
						break;
					default:
						return false;
					}
				}
			}
			else
			{
				switch (c)
				{
				case '[':
				case '\\':
				case ']':
					break;
				default:
					if (c != '{' && c != '}')
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00048544 File Offset: 0x00046744
		public static List<string> ParseHeader(string headerValue)
		{
			if (headerValue == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			foreach (string text in headerValue.Split(SubProtocolUtil._splitChars))
			{
				string text2 = text.Trim(SubProtocolUtil._lwsTrimChars);
				if (text2.Length != 0)
				{
					if (!SubProtocolUtil.IsValidSubProtocolName(text2))
					{
						return null;
					}
					list.Add(text2);
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			if (list.Distinct(StringComparer.Ordinal).Count<string>() != list.Count)
			{
				return null;
			}
			return list;
		}

		// Token: 0x040016C1 RID: 5825
		private static readonly char[] _lwsTrimChars = new char[]
		{
			' ',
			'\t'
		};

		// Token: 0x040016C2 RID: 5826
		private static readonly char[] _splitChars = new char[]
		{
			','
		};
	}
}
