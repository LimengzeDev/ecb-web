using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000016 RID: 22
	public class EntityTagHeaderValue : ICloneable
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00005CCB File Offset: 0x00003ECB
		public string Tag
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00005CD3 File Offset: 0x00003ED3
		public bool IsWeak
		{
			get
			{
				return this.isWeak;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00005CDB File Offset: 0x00003EDB
		public static EntityTagHeaderValue Any
		{
			get
			{
				if (EntityTagHeaderValue.any == null)
				{
					EntityTagHeaderValue.any = new EntityTagHeaderValue();
					EntityTagHeaderValue.any.tag = "*";
					EntityTagHeaderValue.any.isWeak = false;
				}
				return EntityTagHeaderValue.any;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005D0D File Offset: 0x00003F0D
		public EntityTagHeaderValue(string tag) : this(tag, false)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00005D18 File Offset: 0x00003F18
		public EntityTagHeaderValue(string tag, bool isWeak)
		{
			if (string.IsNullOrEmpty(tag))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "tag");
			}
			int num = 0;
			if (HttpRuleParser.GetQuotedStringLength(tag, 0, out num) != HttpParseResult.Parsed || num != tag.Length)
			{
				throw new FormatException(SR.net_http_headers_invalid_etag_name);
			}
			this.tag = tag;
			this.isWeak = isWeak;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005D72 File Offset: 0x00003F72
		private EntityTagHeaderValue(EntityTagHeaderValue source)
		{
			this.tag = source.tag;
			this.isWeak = source.isWeak;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005D92 File Offset: 0x00003F92
		private EntityTagHeaderValue()
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005D9A File Offset: 0x00003F9A
		public override string ToString()
		{
			if (this.isWeak)
			{
				return "W/" + this.tag;
			}
			return this.tag;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005DBC File Offset: 0x00003FBC
		public override bool Equals(object obj)
		{
			EntityTagHeaderValue entityTagHeaderValue = obj as EntityTagHeaderValue;
			return entityTagHeaderValue != null && this.isWeak == entityTagHeaderValue.isWeak && string.CompareOrdinal(this.tag, entityTagHeaderValue.tag) == 0;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005DF9 File Offset: 0x00003FF9
		public override int GetHashCode()
		{
			return this.tag.GetHashCode() ^ this.isWeak.GetHashCode();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005E14 File Offset: 0x00004014
		public static EntityTagHeaderValue Parse(string input)
		{
			int num = 0;
			return (EntityTagHeaderValue)GenericHeaderParser.SingleValueEntityTagParser.ParseValue(input, null, ref num);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00005E38 File Offset: 0x00004038
		public static bool TryParse(string input, out EntityTagHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueEntityTagParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (EntityTagHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005E68 File Offset: 0x00004068
		internal static int GetEntityTagLength(string input, int startIndex, out EntityTagHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			bool flag = false;
			int num = startIndex;
			char c = input[startIndex];
			if (c == '*')
			{
				parsedValue = EntityTagHeaderValue.Any;
				num++;
			}
			else
			{
				if (c == 'W' || c == 'w')
				{
					num++;
					if (num + 2 >= input.Length || input[num] != '/')
					{
						return 0;
					}
					flag = true;
					num++;
					num += HttpRuleParser.GetWhitespaceLength(input, num);
				}
				int startIndex2 = num;
				int num2 = 0;
				if (HttpRuleParser.GetQuotedStringLength(input, num, out num2) != HttpParseResult.Parsed)
				{
					return 0;
				}
				parsedValue = new EntityTagHeaderValue();
				if (num2 == input.Length)
				{
					parsedValue.tag = input;
					parsedValue.isWeak = false;
				}
				else
				{
					parsedValue.tag = input.Substring(startIndex2, num2);
					parsedValue.isWeak = flag;
				}
				num += num2;
			}
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			return num - startIndex;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005F41 File Offset: 0x00004141
		object ICloneable.Clone()
		{
			if (this == EntityTagHeaderValue.any)
			{
				return EntityTagHeaderValue.any;
			}
			return new EntityTagHeaderValue(this);
		}

		// Token: 0x0400004C RID: 76
		private static EntityTagHeaderValue any;

		// Token: 0x0400004D RID: 77
		private string tag;

		// Token: 0x0400004E RID: 78
		private bool isWeak;
	}
}
