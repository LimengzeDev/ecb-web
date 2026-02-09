using System;

namespace System.Net.Http.Headers
{
	// Token: 0x0200002D RID: 45
	public class RangeConditionHeaderValue : ICloneable
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000A870 File Offset: 0x00008A70
		public DateTimeOffset? Date
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000A878 File Offset: 0x00008A78
		public EntityTagHeaderValue EntityTag
		{
			get
			{
				return this.entityTag;
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000A880 File Offset: 0x00008A80
		public RangeConditionHeaderValue(DateTimeOffset date)
		{
			this.date = new DateTimeOffset?(date);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000A894 File Offset: 0x00008A94
		public RangeConditionHeaderValue(EntityTagHeaderValue entityTag)
		{
			if (entityTag == null)
			{
				throw new ArgumentNullException("entityTag");
			}
			this.entityTag = entityTag;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000A8B1 File Offset: 0x00008AB1
		public RangeConditionHeaderValue(string entityTag) : this(new EntityTagHeaderValue(entityTag))
		{
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000A8BF File Offset: 0x00008ABF
		private RangeConditionHeaderValue(RangeConditionHeaderValue source)
		{
			this.entityTag = source.entityTag;
			this.date = source.date;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000A8DF File Offset: 0x00008ADF
		private RangeConditionHeaderValue()
		{
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000A8E7 File Offset: 0x00008AE7
		public override string ToString()
		{
			if (this.entityTag == null)
			{
				return HttpRuleParser.DateToString(this.date.Value);
			}
			return this.entityTag.ToString();
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000A910 File Offset: 0x00008B10
		public override bool Equals(object obj)
		{
			RangeConditionHeaderValue rangeConditionHeaderValue = obj as RangeConditionHeaderValue;
			if (rangeConditionHeaderValue == null)
			{
				return false;
			}
			if (this.entityTag == null)
			{
				return rangeConditionHeaderValue.date != null && this.date.Value == rangeConditionHeaderValue.date.Value;
			}
			return this.entityTag.Equals(rangeConditionHeaderValue.entityTag);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000A970 File Offset: 0x00008B70
		public override int GetHashCode()
		{
			if (this.entityTag == null)
			{
				return this.date.Value.GetHashCode();
			}
			return this.entityTag.GetHashCode();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000A9AC File Offset: 0x00008BAC
		public static RangeConditionHeaderValue Parse(string input)
		{
			int num = 0;
			return (RangeConditionHeaderValue)GenericHeaderParser.RangeConditionParser.ParseValue(input, null, ref num);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000A9D0 File Offset: 0x00008BD0
		public static bool TryParse(string input, out RangeConditionHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.RangeConditionParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (RangeConditionHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000AA00 File Offset: 0x00008C00
		internal static int GetRangeConditionLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex + 1 >= input.Length)
			{
				return 0;
			}
			DateTimeOffset minValue = DateTimeOffset.MinValue;
			EntityTagHeaderValue entityTagHeaderValue = null;
			char c = input[startIndex];
			char c2 = input[startIndex + 1];
			int num;
			if (c == '"' || ((c == 'w' || c == 'W') && c2 == '/'))
			{
				int entityTagLength = EntityTagHeaderValue.GetEntityTagLength(input, startIndex, out entityTagHeaderValue);
				if (entityTagLength == 0)
				{
					return 0;
				}
				num = startIndex + entityTagLength;
				if (num != input.Length)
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
				num = input.Length;
			}
			RangeConditionHeaderValue rangeConditionHeaderValue = new RangeConditionHeaderValue();
			if (entityTagHeaderValue == null)
			{
				rangeConditionHeaderValue.date = new DateTimeOffset?(minValue);
			}
			else
			{
				rangeConditionHeaderValue.entityTag = entityTagHeaderValue;
			}
			parsedValue = rangeConditionHeaderValue;
			return num - startIndex;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000AAB9 File Offset: 0x00008CB9
		object ICloneable.Clone()
		{
			return new RangeConditionHeaderValue(this);
		}

		// Token: 0x040000BC RID: 188
		private DateTimeOffset? date;

		// Token: 0x040000BD RID: 189
		private EntityTagHeaderValue entityTag;
	}
}
