using System;
using System.Collections.Generic;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x0200002E RID: 46
	public class RangeHeaderValue : ICloneable
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000AAC1 File Offset: 0x00008CC1
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000AAC9 File Offset: 0x00008CC9
		public string Unit
		{
			get
			{
				return this.unit;
			}
			set
			{
				HeaderUtilities.CheckValidToken(value, "value");
				this.unit = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000AADD File Offset: 0x00008CDD
		public ICollection<RangeItemHeaderValue> Ranges
		{
			get
			{
				if (this.ranges == null)
				{
					this.ranges = new ObjectCollection<RangeItemHeaderValue>();
				}
				return this.ranges;
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000AAF8 File Offset: 0x00008CF8
		public RangeHeaderValue()
		{
			this.unit = "bytes";
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000AB0B File Offset: 0x00008D0B
		public RangeHeaderValue(long? from, long? to)
		{
			this.unit = "bytes";
			this.Ranges.Add(new RangeItemHeaderValue(from, to));
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000AB30 File Offset: 0x00008D30
		private RangeHeaderValue(RangeHeaderValue source)
		{
			this.unit = source.unit;
			if (source.ranges != null)
			{
				foreach (RangeItemHeaderValue rangeItemHeaderValue in source.ranges)
				{
					this.Ranges.Add((RangeItemHeaderValue)((ICloneable)rangeItemHeaderValue).Clone());
				}
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000ABA8 File Offset: 0x00008DA8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(this.unit);
			stringBuilder.Append('=');
			bool flag = true;
			foreach (RangeItemHeaderValue rangeItemHeaderValue in this.Ranges)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(rangeItemHeaderValue.From);
				stringBuilder.Append('-');
				stringBuilder.Append(rangeItemHeaderValue.To);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000AC4C File Offset: 0x00008E4C
		public override bool Equals(object obj)
		{
			RangeHeaderValue rangeHeaderValue = obj as RangeHeaderValue;
			return rangeHeaderValue != null && string.Compare(this.unit, rangeHeaderValue.unit, StringComparison.OrdinalIgnoreCase) == 0 && HeaderUtilities.AreEqualCollections<RangeItemHeaderValue>(this.Ranges, rangeHeaderValue.Ranges);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000AC8C File Offset: 0x00008E8C
		public override int GetHashCode()
		{
			int num = this.unit.ToLowerInvariant().GetHashCode();
			foreach (RangeItemHeaderValue rangeItemHeaderValue in this.Ranges)
			{
				num ^= rangeItemHeaderValue.GetHashCode();
			}
			return num;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		public static RangeHeaderValue Parse(string input)
		{
			int num = 0;
			return (RangeHeaderValue)GenericHeaderParser.RangeParser.ParseValue(input, null, ref num);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000AD14 File Offset: 0x00008F14
		public static bool TryParse(string input, out RangeHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.RangeParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (RangeHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000AD44 File Offset: 0x00008F44
		internal static int GetRangeLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0)
			{
				return 0;
			}
			RangeHeaderValue rangeHeaderValue = new RangeHeaderValue();
			rangeHeaderValue.unit = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length || input[num] != '=')
			{
				return 0;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			int rangeItemListLength = RangeItemHeaderValue.GetRangeItemListLength(input, num, rangeHeaderValue.Ranges);
			if (rangeItemListLength == 0)
			{
				return 0;
			}
			num += rangeItemListLength;
			parsedValue = rangeHeaderValue;
			return num - startIndex;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000ADD7 File Offset: 0x00008FD7
		object ICloneable.Clone()
		{
			return new RangeHeaderValue(this);
		}

		// Token: 0x040000BE RID: 190
		private string unit;

		// Token: 0x040000BF RID: 191
		private ICollection<RangeItemHeaderValue> ranges;
	}
}
