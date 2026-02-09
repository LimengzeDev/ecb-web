using System;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x02000038 RID: 56
	public class WarningHeaderValue : ICloneable
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000C232 File Offset: 0x0000A432
		public int Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000C23A File Offset: 0x0000A43A
		public string Agent
		{
			get
			{
				return this.agent;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000C242 File Offset: 0x0000A442
		public string Text
		{
			get
			{
				return this.text;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000C24A File Offset: 0x0000A44A
		public DateTimeOffset? Date
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C252 File Offset: 0x0000A452
		public WarningHeaderValue(int code, string agent, string text)
		{
			WarningHeaderValue.CheckCode(code);
			WarningHeaderValue.CheckAgent(agent);
			HeaderUtilities.CheckValidQuotedString(text, "text");
			this.code = code;
			this.agent = agent;
			this.text = text;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C288 File Offset: 0x0000A488
		public WarningHeaderValue(int code, string agent, string text, DateTimeOffset date)
		{
			WarningHeaderValue.CheckCode(code);
			WarningHeaderValue.CheckAgent(agent);
			HeaderUtilities.CheckValidQuotedString(text, "text");
			this.code = code;
			this.agent = agent;
			this.text = text;
			this.date = new DateTimeOffset?(date);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
		private WarningHeaderValue()
		{
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000C2DC File Offset: 0x0000A4DC
		private WarningHeaderValue(WarningHeaderValue source)
		{
			this.code = source.code;
			this.agent = source.agent;
			this.text = source.text;
			this.date = source.date;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000C314 File Offset: 0x0000A514
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.code.ToString("000", NumberFormatInfo.InvariantInfo));
			stringBuilder.Append(' ');
			stringBuilder.Append(this.agent);
			stringBuilder.Append(' ');
			stringBuilder.Append(this.text);
			if (this.date != null)
			{
				stringBuilder.Append(" \"");
				stringBuilder.Append(HttpRuleParser.DateToString(this.date.Value));
				stringBuilder.Append('"');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		public override bool Equals(object obj)
		{
			WarningHeaderValue warningHeaderValue = obj as WarningHeaderValue;
			if (warningHeaderValue == null)
			{
				return false;
			}
			if (this.code != warningHeaderValue.code || string.Compare(this.agent, warningHeaderValue.agent, StringComparison.OrdinalIgnoreCase) != 0 || string.CompareOrdinal(this.text, warningHeaderValue.text) != 0)
			{
				return false;
			}
			if (this.date != null)
			{
				return warningHeaderValue.date != null && this.date.Value == warningHeaderValue.date.Value;
			}
			return warningHeaderValue.date == null;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C448 File Offset: 0x0000A648
		public override int GetHashCode()
		{
			int num = this.code.GetHashCode() ^ this.agent.ToLowerInvariant().GetHashCode() ^ this.text.GetHashCode();
			if (this.date != null)
			{
				num ^= this.date.Value.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		public static WarningHeaderValue Parse(string input)
		{
			int num = 0;
			return (WarningHeaderValue)GenericHeaderParser.SingleValueWarningParser.ParseValue(input, null, ref num);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000C4CC File Offset: 0x0000A6CC
		public static bool TryParse(string input, out WarningHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueWarningParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (WarningHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000C4FC File Offset: 0x0000A6FC
		internal static int GetWarningLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int num = startIndex;
			int num2;
			if (!WarningHeaderValue.TryReadCode(input, ref num, out num2))
			{
				return 0;
			}
			string text;
			if (!WarningHeaderValue.TryReadAgent(input, num, ref num, out text))
			{
				return 0;
			}
			int num3 = 0;
			int startIndex2 = num;
			if (HttpRuleParser.GetQuotedStringLength(input, num, out num3) != HttpParseResult.Parsed)
			{
				return 0;
			}
			num += num3;
			DateTimeOffset? dateTimeOffset = null;
			if (!WarningHeaderValue.TryReadDate(input, ref num, out dateTimeOffset))
			{
				return 0;
			}
			parsedValue = new WarningHeaderValue
			{
				code = num2,
				agent = text,
				text = input.Substring(startIndex2, num3),
				date = dateTimeOffset
			};
			return num - startIndex;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		private static bool TryReadAgent(string input, int startIndex, ref int current, out string agent)
		{
			agent = null;
			int hostLength = HttpRuleParser.GetHostLength(input, startIndex, true, out agent);
			if (hostLength == 0)
			{
				return false;
			}
			current += hostLength;
			int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, current);
			current += whitespaceLength;
			return whitespaceLength != 0 && current != input.Length;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000C5E8 File Offset: 0x0000A7E8
		private static bool TryReadCode(string input, ref int current, out int code)
		{
			code = 0;
			int numberLength = HttpRuleParser.GetNumberLength(input, current, false);
			if (numberLength == 0 || numberLength > 3)
			{
				return false;
			}
			if (!HeaderUtilities.TryParseInt32(input.Substring(current, numberLength), out code))
			{
				return false;
			}
			current += numberLength;
			int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, current);
			current += whitespaceLength;
			return whitespaceLength != 0 && current != input.Length;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000C644 File Offset: 0x0000A844
		private static bool TryReadDate(string input, ref int current, out DateTimeOffset? date)
		{
			date = null;
			int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, current);
			current += whitespaceLength;
			if (current < input.Length && input[current] == '"')
			{
				if (whitespaceLength == 0)
				{
					return false;
				}
				current++;
				int num = current;
				while (current < input.Length && input[current] != '"')
				{
					current++;
				}
				if (current == input.Length || current == num)
				{
					return false;
				}
				DateTimeOffset value;
				if (!HttpRuleParser.TryStringToDate(input.Substring(num, current - num), out value))
				{
					return false;
				}
				date = new DateTimeOffset?(value);
				current++;
				current += HttpRuleParser.GetWhitespaceLength(input, current);
			}
			return true;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		object ICloneable.Clone()
		{
			return new WarningHeaderValue(this);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000C6F8 File Offset: 0x0000A8F8
		private static void CheckCode(int code)
		{
			if (code < 0 || code > 999)
			{
				throw new ArgumentOutOfRangeException("code");
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000C714 File Offset: 0x0000A914
		private static void CheckAgent(string agent)
		{
			if (string.IsNullOrEmpty(agent))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "agent");
			}
			string text = null;
			if (HttpRuleParser.GetHostLength(agent, 0, true, out text) != agent.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					agent
				}));
			}
		}

		// Token: 0x040000D4 RID: 212
		private int code;

		// Token: 0x040000D5 RID: 213
		private string agent;

		// Token: 0x040000D6 RID: 214
		private string text;

		// Token: 0x040000D7 RID: 215
		private DateTimeOffset? date;
	}
}
