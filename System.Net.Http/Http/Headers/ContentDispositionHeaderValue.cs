using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x02000013 RID: 19
	public class ContentDispositionHeaderValue : ICloneable
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004C16 File Offset: 0x00002E16
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00004C1E File Offset: 0x00002E1E
		public string DispositionType
		{
			get
			{
				return this.dispositionType;
			}
			set
			{
				ContentDispositionHeaderValue.CheckDispositionTypeFormat(value, "value");
				this.dispositionType = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00004C32 File Offset: 0x00002E32
		public ICollection<NameValueHeaderValue> Parameters
		{
			get
			{
				if (this.parameters == null)
				{
					this.parameters = new ObjectCollection<NameValueHeaderValue>();
				}
				return this.parameters;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00004C4D File Offset: 0x00002E4D
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00004C5A File Offset: 0x00002E5A
		public string Name
		{
			get
			{
				return this.GetName("name");
			}
			set
			{
				this.SetName("name", value);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00004C68 File Offset: 0x00002E68
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00004C75 File Offset: 0x00002E75
		public string FileName
		{
			get
			{
				return this.GetName("filename");
			}
			set
			{
				this.SetName("filename", value);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00004C83 File Offset: 0x00002E83
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00004C90 File Offset: 0x00002E90
		public string FileNameStar
		{
			get
			{
				return this.GetName("filename*");
			}
			set
			{
				this.SetName("filename*", value);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00004C9E File Offset: 0x00002E9E
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00004CAB File Offset: 0x00002EAB
		public DateTimeOffset? CreationDate
		{
			get
			{
				return this.GetDate("creation-date");
			}
			set
			{
				this.SetDate("creation-date", value);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00004CB9 File Offset: 0x00002EB9
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00004CC6 File Offset: 0x00002EC6
		public DateTimeOffset? ModificationDate
		{
			get
			{
				return this.GetDate("modification-date");
			}
			set
			{
				this.SetDate("modification-date", value);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004CD4 File Offset: 0x00002ED4
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00004CE1 File Offset: 0x00002EE1
		public DateTimeOffset? ReadDate
		{
			get
			{
				return this.GetDate("read-date");
			}
			set
			{
				this.SetDate("read-date", value);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004CF0 File Offset: 0x00002EF0
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00004D38 File Offset: 0x00002F38
		public long? Size
		{
			get
			{
				NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, "size");
				if (nameValueHeaderValue != null)
				{
					string value = nameValueHeaderValue.Value;
					ulong value2;
					if (ulong.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out value2))
					{
						return new long?((long)value2);
					}
				}
				return null;
			}
			set
			{
				NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, "size");
				if (value == null)
				{
					if (nameValueHeaderValue != null)
					{
						this.parameters.Remove(nameValueHeaderValue);
						return;
					}
				}
				else
				{
					if (value < 0L)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					if (nameValueHeaderValue != null)
					{
						nameValueHeaderValue.Value = value.Value.ToString(CultureInfo.InvariantCulture);
						return;
					}
					string value2 = value.Value.ToString(CultureInfo.InvariantCulture);
					this.parameters.Add(new NameValueHeaderValue("size", value2));
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004DDE File Offset: 0x00002FDE
		internal ContentDispositionHeaderValue()
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004DE8 File Offset: 0x00002FE8
		protected ContentDispositionHeaderValue(ContentDispositionHeaderValue source)
		{
			this.dispositionType = source.dispositionType;
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add((NameValueHeaderValue)((ICloneable)nameValueHeaderValue).Clone());
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004E60 File Offset: 0x00003060
		public ContentDispositionHeaderValue(string dispositionType)
		{
			ContentDispositionHeaderValue.CheckDispositionTypeFormat(dispositionType, "dispositionType");
			this.dispositionType = dispositionType;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004E7A File Offset: 0x0000307A
		public override string ToString()
		{
			return this.dispositionType + NameValueHeaderValue.ToString(this.parameters, ';', true);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004E98 File Offset: 0x00003098
		public override bool Equals(object obj)
		{
			ContentDispositionHeaderValue contentDispositionHeaderValue = obj as ContentDispositionHeaderValue;
			return contentDispositionHeaderValue != null && string.Compare(this.dispositionType, contentDispositionHeaderValue.dispositionType, StringComparison.OrdinalIgnoreCase) == 0 && HeaderUtilities.AreEqualCollections<NameValueHeaderValue>(this.parameters, contentDispositionHeaderValue.parameters);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00004ED8 File Offset: 0x000030D8
		public override int GetHashCode()
		{
			return this.dispositionType.ToLowerInvariant().GetHashCode() ^ NameValueHeaderValue.GetHashCode(this.parameters);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00004EF6 File Offset: 0x000030F6
		object ICloneable.Clone()
		{
			return new ContentDispositionHeaderValue(this);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00004F00 File Offset: 0x00003100
		public static ContentDispositionHeaderValue Parse(string input)
		{
			int num = 0;
			return (ContentDispositionHeaderValue)GenericHeaderParser.ContentDispositionParser.ParseValue(input, null, ref num);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004F24 File Offset: 0x00003124
		public static bool TryParse(string input, out ContentDispositionHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.ContentDispositionParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (ContentDispositionHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004F54 File Offset: 0x00003154
		internal static int GetDispositionTypeLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			string text = null;
			int dispositionTypeExpressionLength = ContentDispositionHeaderValue.GetDispositionTypeExpressionLength(input, startIndex, out text);
			if (dispositionTypeExpressionLength == 0)
			{
				return 0;
			}
			int num = startIndex + dispositionTypeExpressionLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			ContentDispositionHeaderValue contentDispositionHeaderValue = new ContentDispositionHeaderValue();
			contentDispositionHeaderValue.dispositionType = text;
			if (num >= input.Length || input[num] != ';')
			{
				parsedValue = contentDispositionHeaderValue;
				return num - startIndex;
			}
			num++;
			int nameValueListLength = NameValueHeaderValue.GetNameValueListLength(input, num, ';', contentDispositionHeaderValue.Parameters);
			if (nameValueListLength == 0)
			{
				return 0;
			}
			parsedValue = contentDispositionHeaderValue;
			return num + nameValueListLength - startIndex;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004FE4 File Offset: 0x000031E4
		private static int GetDispositionTypeExpressionLength(string input, int startIndex, out string dispositionType)
		{
			dispositionType = null;
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0)
			{
				return 0;
			}
			dispositionType = input.Substring(startIndex, tokenLength);
			return tokenLength;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000500C File Offset: 0x0000320C
		private static void CheckDispositionTypeFormat(string dispositionType, string parameterName)
		{
			if (string.IsNullOrEmpty(dispositionType))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, parameterName);
			}
			string text;
			int dispositionTypeExpressionLength = ContentDispositionHeaderValue.GetDispositionTypeExpressionLength(dispositionType, 0, out text);
			if (dispositionTypeExpressionLength == 0 || text.Length != dispositionType.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					dispositionType
				}));
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000506C File Offset: 0x0000326C
		private DateTimeOffset? GetDate(string parameter)
		{
			NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, parameter);
			if (nameValueHeaderValue != null)
			{
				string text = nameValueHeaderValue.Value;
				if (this.IsQuoted(text))
				{
					text = text.Substring(1, text.Length - 2);
				}
				DateTimeOffset value;
				if (HttpRuleParser.TryStringToDate(text, out value))
				{
					return new DateTimeOffset?(value);
				}
			}
			return null;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000050C4 File Offset: 0x000032C4
		private void SetDate(string parameter, DateTimeOffset? date)
		{
			NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, parameter);
			if (date == null)
			{
				if (nameValueHeaderValue != null)
				{
					this.parameters.Remove(nameValueHeaderValue);
					return;
				}
			}
			else
			{
				string value = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[]
				{
					HttpRuleParser.DateToString(date.Value)
				});
				if (nameValueHeaderValue != null)
				{
					nameValueHeaderValue.Value = value;
					return;
				}
				this.Parameters.Add(new NameValueHeaderValue(parameter, value));
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000513C File Offset: 0x0000333C
		private string GetName(string parameter)
		{
			NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, parameter);
			if (nameValueHeaderValue == null)
			{
				return null;
			}
			if (parameter.EndsWith("*", StringComparison.Ordinal))
			{
				string result;
				if (this.TryDecode5987(nameValueHeaderValue.Value, out result))
				{
					return result;
				}
				return null;
			}
			else
			{
				string result;
				if (this.TryDecodeMime(nameValueHeaderValue.Value, out result))
				{
					return result;
				}
				return nameValueHeaderValue.Value;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005198 File Offset: 0x00003398
		private void SetName(string parameter, string value)
		{
			NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, parameter);
			if (string.IsNullOrEmpty(value))
			{
				if (nameValueHeaderValue != null)
				{
					this.parameters.Remove(nameValueHeaderValue);
					return;
				}
			}
			else
			{
				string value2 = string.Empty;
				if (parameter.EndsWith("*", StringComparison.Ordinal))
				{
					value2 = this.Encode5987(value);
				}
				else
				{
					value2 = this.EncodeAndQuoteMime(value);
				}
				if (nameValueHeaderValue != null)
				{
					nameValueHeaderValue.Value = value2;
					return;
				}
				this.Parameters.Add(new NameValueHeaderValue(parameter, value2));
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00005210 File Offset: 0x00003410
		private string EncodeAndQuoteMime(string input)
		{
			string text = input;
			bool flag = false;
			if (this.IsQuoted(text))
			{
				text = text.Substring(1, text.Length - 2);
				flag = true;
			}
			if (text.IndexOf("\"", 0, StringComparison.Ordinal) >= 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					input
				}));
			}
			if (this.RequiresEncoding(text))
			{
				flag = true;
				text = this.EncodeMime(text);
			}
			else if (!flag && HttpRuleParser.GetTokenLength(text, 0) != text.Length)
			{
				flag = true;
			}
			if (flag)
			{
				text = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[]
				{
					text
				});
			}
			return text;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000052B6 File Offset: 0x000034B6
		private bool IsQuoted(string value)
		{
			return value.Length > 1 && value.StartsWith("\"", StringComparison.Ordinal) && value.EndsWith("\"", StringComparison.Ordinal);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000052E0 File Offset: 0x000034E0
		private bool RequiresEncoding(string input)
		{
			foreach (char c in input)
			{
				if (c > '\u007f')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005314 File Offset: 0x00003514
		private string EncodeMime(string input)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			string text = Convert.ToBase64String(bytes);
			return string.Format(CultureInfo.InvariantCulture, "=?utf-8?B?{0}?=", new object[]
			{
				text
			});
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005350 File Offset: 0x00003550
		private bool TryDecodeMime(string input, out string output)
		{
			output = null;
			if (!this.IsQuoted(input) || input.Length < 10)
			{
				return false;
			}
			string[] array = input.Split(new char[]
			{
				'?'
			});
			if (array.Length != 5 || array[0] != "\"=" || array[4] != "=\"" || array[2].ToLowerInvariant() != "b")
			{
				return false;
			}
			try
			{
				Encoding encoding = Encoding.GetEncoding(array[1]);
				byte[] bytes = Convert.FromBase64String(array[3]);
				output = encoding.GetString(bytes);
				return true;
			}
			catch (ArgumentException)
			{
			}
			catch (FormatException)
			{
			}
			return false;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005410 File Offset: 0x00003610
		private string Encode5987(string input)
		{
			StringBuilder stringBuilder = new StringBuilder("utf-8''");
			foreach (char c in input)
			{
				if (c > '\u007f')
				{
					byte[] bytes = Encoding.UTF8.GetBytes(c.ToString());
					foreach (byte character in bytes)
					{
						stringBuilder.Append(Uri.HexEscape((char)character));
					}
				}
				else if (!HttpRuleParser.IsTokenChar(c) || c == '*' || c == '\'' || c == '%')
				{
					stringBuilder.Append(Uri.HexEscape(c));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000054C8 File Offset: 0x000036C8
		private bool TryDecode5987(string input, out string output)
		{
			output = null;
			string[] array = input.Split(new char[]
			{
				'\''
			});
			if (array.Length != 3)
			{
				return false;
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				Encoding encoding = Encoding.GetEncoding(array[0]);
				string text = array[2];
				byte[] array2 = new byte[text.Length];
				int num = 0;
				for (int i = 0; i < text.Length; i++)
				{
					if (Uri.IsHexEncoding(text, i))
					{
						array2[num++] = (byte)Uri.HexUnescape(text, ref i);
						i--;
					}
					else
					{
						if (num > 0)
						{
							stringBuilder.Append(encoding.GetString(array2, 0, num));
							num = 0;
						}
						stringBuilder.Append(text[i]);
					}
				}
				if (num > 0)
				{
					stringBuilder.Append(encoding.GetString(array2, 0, num));
				}
			}
			catch (ArgumentException)
			{
				return false;
			}
			output = stringBuilder.ToString();
			return true;
		}

		// Token: 0x0400003E RID: 62
		private const string fileName = "filename";

		// Token: 0x0400003F RID: 63
		private const string name = "name";

		// Token: 0x04000040 RID: 64
		private const string fileNameStar = "filename*";

		// Token: 0x04000041 RID: 65
		private const string creationDate = "creation-date";

		// Token: 0x04000042 RID: 66
		private const string modificationDate = "modification-date";

		// Token: 0x04000043 RID: 67
		private const string readDate = "read-date";

		// Token: 0x04000044 RID: 68
		private const string size = "size";

		// Token: 0x04000045 RID: 69
		private ICollection<NameValueHeaderValue> parameters;

		// Token: 0x04000046 RID: 70
		private string dispositionType;
	}
}
