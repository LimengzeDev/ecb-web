using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.OpenXml4Net.Exceptions;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x0200000A RID: 10
	public class ContentType : IComparable
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000022B4 File Offset: 0x000004B4
		static ContentType()
		{
			string text = "[\\x21\\x23-\\x27\\x2A\\x2B\\x2D\\x2E0-9A-Z\\x5E\\x5F\\x60a-z\\x7E]";
			string text2 = string.Concat(new string[]
			{
				"(",
				text,
				"+)=(\"?",
				text,
				"+\"?)"
			});
			ContentType.patternTypeSubType = new Regex(string.Concat(new string[]
			{
				"^(",
				text,
				"+)/(",
				text,
				"+)$"
			}));
			ContentType.patternTypeSubTypeParams = new Regex(string.Concat(new string[]
			{
				"^(",
				text,
				"+)/(",
				text,
				"+)(;",
				text2,
				")*$"
			}));
			ContentType.patternParams = new Regex(";" + text2);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002390 File Offset: 0x00000590
		public ContentType(string contentType)
		{
			Match match = ContentType.patternTypeSubType.Match(contentType);
			if (!match.Success)
			{
				match = ContentType.patternTypeSubTypeParams.Match(contentType);
			}
			if (!match.Success)
			{
				throw new InvalidFormatException("The specified content type '" + contentType + "' is not compliant with RFC 2616: malformed content type.");
			}
			if (match.Groups.Count >= 2)
			{
				this.type = match.Groups[1].Value;
				this.subType = match.Groups[2].Value;
				this.parameters = new Dictionary<string, string>();
				if (match.Groups.Count >= 5)
				{
					Match match2 = ContentType.patternParams.Match(contentType.Substring(match.Groups[2].Index + match.Groups[2].Length));
					while (match2.Success)
					{
						this.parameters.Add(match2.Groups[1].Value, match2.Groups[2].Value);
						match2 = match2.NextMatch();
					}
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024AB File Offset: 0x000006AB
		public override string ToString()
		{
			return this.ToString(true);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024B4 File Offset: 0x000006B4
		public string ToString(bool withParameters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.Type);
			stringBuilder.Append("/");
			stringBuilder.Append(this.SubType);
			if (withParameters)
			{
				foreach (string text in this.parameters.Keys)
				{
					stringBuilder.Append(";");
					stringBuilder.Append(text);
					stringBuilder.Append("=");
					stringBuilder.Append(this.parameters[text]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002570 File Offset: 0x00000770
		public string ToStringWithParameters()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.ToString());
			foreach (string text in this.parameters.Keys)
			{
				stringBuilder.Append(";");
				stringBuilder.Append(text);
				stringBuilder.Append("=");
				stringBuilder.Append(this.parameters[text]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002610 File Offset: 0x00000810
		public override bool Equals(object obj)
		{
			return !(obj is ContentType) || this.ToString().Equals(obj.ToString(), StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000262E File Offset: 0x0000082E
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000263B File Offset: 0x0000083B
		public string SubType
		{
			get
			{
				return this.subType;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002643 File Offset: 0x00000843
		public string Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000264B File Offset: 0x0000084B
		public bool HasParameters()
		{
			return this.parameters != null && this.parameters.Count != 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002668 File Offset: 0x00000868
		public string[] GetParameterKeys()
		{
			if (this.parameters == null)
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			list.AddRange(this.parameters.Keys);
			return list.ToArray();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026A1 File Offset: 0x000008A1
		public string GetParameter(string key)
		{
			return this.parameters[key];
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026AF File Offset: 0x000008AF
		public string GetParameters(string key)
		{
			return this.GetParameter(key);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000026B8 File Offset: 0x000008B8
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return -1;
			}
			if (this.Equals(obj))
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x04000024 RID: 36
		private string type;

		// Token: 0x04000025 RID: 37
		private string subType;

		// Token: 0x04000026 RID: 38
		private Hashtable p;

		// Token: 0x04000027 RID: 39
		private Dictionary<string, string> parameters;

		// Token: 0x04000028 RID: 40
		private static Regex patternTypeSubType;

		// Token: 0x04000029 RID: 41
		private static Regex patternTypeSubTypeParams;

		// Token: 0x0400002A RID: 42
		private static Regex patternParams;
	}
}
