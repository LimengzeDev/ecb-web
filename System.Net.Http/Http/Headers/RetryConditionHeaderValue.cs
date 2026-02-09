using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000030 RID: 48
	public class RetryConditionHeaderValue : ICloneable
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000B1F9 File Offset: 0x000093F9
		public DateTimeOffset? Date
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000B201 File Offset: 0x00009401
		public TimeSpan? Delta
		{
			get
			{
				return this.delta;
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000B209 File Offset: 0x00009409
		public RetryConditionHeaderValue(DateTimeOffset date)
		{
			this.date = new DateTimeOffset?(date);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000B21D File Offset: 0x0000941D
		public RetryConditionHeaderValue(TimeSpan delta)
		{
			if (delta.TotalSeconds > 2147483647.0)
			{
				throw new ArgumentOutOfRangeException("delta");
			}
			this.delta = new TimeSpan?(delta);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000B24E File Offset: 0x0000944E
		private RetryConditionHeaderValue(RetryConditionHeaderValue source)
		{
			this.delta = source.delta;
			this.date = source.date;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000B26E File Offset: 0x0000946E
		private RetryConditionHeaderValue()
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000B278 File Offset: 0x00009478
		public override string ToString()
		{
			if (this.delta != null)
			{
				return ((int)this.delta.Value.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo);
			}
			return HttpRuleParser.DateToString(this.date.Value);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000B2C4 File Offset: 0x000094C4
		public override bool Equals(object obj)
		{
			RetryConditionHeaderValue retryConditionHeaderValue = obj as RetryConditionHeaderValue;
			if (retryConditionHeaderValue == null)
			{
				return false;
			}
			if (this.delta != null)
			{
				return retryConditionHeaderValue.delta != null && this.delta.Value == retryConditionHeaderValue.delta.Value;
			}
			return retryConditionHeaderValue.date != null && this.date.Value == retryConditionHeaderValue.date.Value;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000B340 File Offset: 0x00009540
		public override int GetHashCode()
		{
			if (this.delta == null)
			{
				return this.date.Value.GetHashCode();
			}
			return this.delta.Value.GetHashCode();
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000B390 File Offset: 0x00009590
		public static RetryConditionHeaderValue Parse(string input)
		{
			int num = 0;
			return (RetryConditionHeaderValue)GenericHeaderParser.RetryConditionParser.ParseValue(input, null, ref num);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000B3B4 File Offset: 0x000095B4
		public static bool TryParse(string input, out RetryConditionHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.RetryConditionParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (RetryConditionHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000B3E4 File Offset: 0x000095E4
		internal static int GetRetryConditionLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			DateTimeOffset minValue = DateTimeOffset.MinValue;
			int num = -1;
			char c = input[startIndex];
			int num2;
			if (c >= '0' && c <= '9')
			{
				int numberLength = HttpRuleParser.GetNumberLength(input, startIndex, false);
				if (numberLength == 0 || numberLength > 10)
				{
					return 0;
				}
				num2 = startIndex + numberLength;
				num2 += HttpRuleParser.GetWhitespaceLength(input, num2);
				if (num2 != input.Length)
				{
					return 0;
				}
				if (!HeaderUtilities.TryParseInt32(input.Substring(startIndex, numberLength), out num))
				{
					return 0;
				}
			}
			else
			{
				if (!HttpRuleParser.TryStringToDate(input.Substring(startIndex), out minValue))
				{
					return 0;
				}
				num2 = input.Length;
			}
			RetryConditionHeaderValue retryConditionHeaderValue = new RetryConditionHeaderValue();
			if (num == -1)
			{
				retryConditionHeaderValue.date = new DateTimeOffset?(minValue);
			}
			else
			{
				retryConditionHeaderValue.delta = new TimeSpan?(new TimeSpan(0, 0, num));
			}
			parsedValue = retryConditionHeaderValue;
			return num2 - startIndex;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000B4B9 File Offset: 0x000096B9
		object ICloneable.Clone()
		{
			return new RetryConditionHeaderValue(this);
		}

		// Token: 0x040000C2 RID: 194
		private DateTimeOffset? date;

		// Token: 0x040000C3 RID: 195
		private TimeSpan? delta;
	}
}
