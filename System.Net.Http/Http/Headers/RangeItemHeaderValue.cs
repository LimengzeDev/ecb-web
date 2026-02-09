using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x0200002F RID: 47
	public class RangeItemHeaderValue : ICloneable
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000ADDF File Offset: 0x00008FDF
		public long? From
		{
			get
			{
				return this.from;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000ADE7 File Offset: 0x00008FE7
		public long? To
		{
			get
			{
				return this.to;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		public RangeItemHeaderValue(long? from, long? to)
		{
			if (from == null && to == null)
			{
				throw new ArgumentException(SR.net_http_headers_invalid_range);
			}
			if (from != null && from.Value < 0L)
			{
				throw new ArgumentOutOfRangeException("from");
			}
			if (to != null && to.Value < 0L)
			{
				throw new ArgumentOutOfRangeException("to");
			}
			if (from != null && to != null && from.Value > to.Value)
			{
				throw new ArgumentOutOfRangeException("from");
			}
			this.from = from;
			this.to = to;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000AE99 File Offset: 0x00009099
		private RangeItemHeaderValue(RangeItemHeaderValue source)
		{
			this.from = source.from;
			this.to = source.to;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000AEBC File Offset: 0x000090BC
		public override string ToString()
		{
			if (this.from == null)
			{
				return "-" + this.to.Value.ToString(NumberFormatInfo.InvariantInfo);
			}
			if (this.to == null)
			{
				return this.from.Value.ToString(NumberFormatInfo.InvariantInfo) + "-";
			}
			return this.from.Value.ToString(NumberFormatInfo.InvariantInfo) + "-" + this.to.Value.ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000AF64 File Offset: 0x00009164
		public override bool Equals(object obj)
		{
			RangeItemHeaderValue rangeItemHeaderValue = obj as RangeItemHeaderValue;
			return rangeItemHeaderValue != null && this.from == rangeItemHeaderValue.from && this.to == rangeItemHeaderValue.to;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000AFE4 File Offset: 0x000091E4
		public override int GetHashCode()
		{
			if (this.from == null)
			{
				return this.to.GetHashCode();
			}
			if (this.to == null)
			{
				return this.from.GetHashCode();
			}
			return this.from.GetHashCode() ^ this.to.GetHashCode();
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000B054 File Offset: 0x00009254
		internal static int GetRangeItemListLength(string input, int startIndex, ICollection<RangeItemHeaderValue> rangeCollection)
		{
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			bool flag = false;
			int num = HeaderUtilities.GetNextNonEmptyOrWhitespaceIndex(input, startIndex, true, out flag);
			if (num == input.Length)
			{
				return 0;
			}
			RangeItemHeaderValue item = null;
			for (;;)
			{
				int rangeItemLength = RangeItemHeaderValue.GetRangeItemLength(input, num, out item);
				if (rangeItemLength == 0)
				{
					break;
				}
				rangeCollection.Add(item);
				num += rangeItemLength;
				num = HeaderUtilities.GetNextNonEmptyOrWhitespaceIndex(input, num, true, out flag);
				if (num < input.Length && !flag)
				{
					return 0;
				}
				if (num == input.Length)
				{
					goto Block_6;
				}
			}
			return 0;
			Block_6:
			return num - startIndex;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000B0D0 File Offset: 0x000092D0
		internal static int GetRangeItemLength(string input, int startIndex, out RangeItemHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int numberLength = HttpRuleParser.GetNumberLength(input, startIndex, false);
			if (numberLength > 19)
			{
				return 0;
			}
			int num = startIndex + numberLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length || input[num] != '-')
			{
				return 0;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			int startIndex2 = num;
			int num2 = 0;
			if (num < input.Length)
			{
				num2 = HttpRuleParser.GetNumberLength(input, num, false);
				if (num2 > 19)
				{
					return 0;
				}
				num += num2;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
			}
			if (numberLength == 0 && num2 == 0)
			{
				return 0;
			}
			long num3 = 0L;
			if (numberLength > 0 && !HeaderUtilities.TryParseInt64(input.Substring(startIndex, numberLength), out num3))
			{
				return 0;
			}
			long num4 = 0L;
			if (num2 > 0 && !HeaderUtilities.TryParseInt64(input.Substring(startIndex2, num2), out num4))
			{
				return 0;
			}
			if (numberLength > 0 && num2 > 0 && num3 > num4)
			{
				return 0;
			}
			parsedValue = new RangeItemHeaderValue((numberLength == 0) ? null : new long?(num3), (num2 == 0) ? null : new long?(num4));
			return num - startIndex;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000B1F1 File Offset: 0x000093F1
		object ICloneable.Clone()
		{
			return new RangeItemHeaderValue(this);
		}

		// Token: 0x040000C0 RID: 192
		private long? from;

		// Token: 0x040000C1 RID: 193
		private long? to;
	}
}
