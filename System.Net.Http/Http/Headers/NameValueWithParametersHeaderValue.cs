using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x02000028 RID: 40
	public class NameValueWithParametersHeaderValue : NameValueHeaderValue, ICloneable
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000A0EB File Offset: 0x000082EB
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

		// Token: 0x06000261 RID: 609 RVA: 0x0000A106 File Offset: 0x00008306
		public NameValueWithParametersHeaderValue(string name) : base(name)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000A10F File Offset: 0x0000830F
		public NameValueWithParametersHeaderValue(string name, string value) : base(name, value)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000A119 File Offset: 0x00008319
		internal NameValueWithParametersHeaderValue()
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000A124 File Offset: 0x00008324
		protected NameValueWithParametersHeaderValue(NameValueWithParametersHeaderValue source) : base(source)
		{
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add((NameValueHeaderValue)((ICloneable)nameValueHeaderValue).Clone());
				}
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000A190 File Offset: 0x00008390
		public override bool Equals(object obj)
		{
			bool flag = base.Equals(obj);
			if (flag)
			{
				NameValueWithParametersHeaderValue nameValueWithParametersHeaderValue = obj as NameValueWithParametersHeaderValue;
				return nameValueWithParametersHeaderValue != null && HeaderUtilities.AreEqualCollections<NameValueHeaderValue>(this.parameters, nameValueWithParametersHeaderValue.parameters);
			}
			return false;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000A1C7 File Offset: 0x000083C7
		public override int GetHashCode()
		{
			return base.GetHashCode() ^ NameValueHeaderValue.GetHashCode(this.parameters);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000A1DB File Offset: 0x000083DB
		public override string ToString()
		{
			return base.ToString() + NameValueHeaderValue.ToString(this.parameters, ';', true);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000A1F8 File Offset: 0x000083F8
		public new static NameValueWithParametersHeaderValue Parse(string input)
		{
			int num = 0;
			return (NameValueWithParametersHeaderValue)GenericHeaderParser.SingleValueNameValueWithParametersParser.ParseValue(input, null, ref num);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000A21C File Offset: 0x0000841C
		public static bool TryParse(string input, out NameValueWithParametersHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueNameValueWithParametersParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (NameValueWithParametersHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000A24C File Offset: 0x0000844C
		internal static int GetNameValueWithParametersLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			NameValueHeaderValue nameValueHeaderValue = null;
			int nameValueLength = NameValueHeaderValue.GetNameValueLength(input, startIndex, NameValueWithParametersHeaderValue.nameValueCreator, out nameValueHeaderValue);
			if (nameValueLength == 0)
			{
				return 0;
			}
			int num = startIndex + nameValueLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			NameValueWithParametersHeaderValue nameValueWithParametersHeaderValue = nameValueHeaderValue as NameValueWithParametersHeaderValue;
			if (num >= input.Length || input[num] != ';')
			{
				parsedValue = nameValueWithParametersHeaderValue;
				return num - startIndex;
			}
			num++;
			int nameValueListLength = NameValueHeaderValue.GetNameValueListLength(input, num, ';', nameValueWithParametersHeaderValue.Parameters);
			if (nameValueListLength == 0)
			{
				return 0;
			}
			parsedValue = nameValueWithParametersHeaderValue;
			return num + nameValueListLength - startIndex;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000A2D9 File Offset: 0x000084D9
		private static NameValueHeaderValue CreateNameValue()
		{
			return new NameValueWithParametersHeaderValue();
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000A2E0 File Offset: 0x000084E0
		object ICloneable.Clone()
		{
			return new NameValueWithParametersHeaderValue(this);
		}

		// Token: 0x040000B1 RID: 177
		private static readonly Func<NameValueHeaderValue> nameValueCreator = new Func<NameValueHeaderValue>(NameValueWithParametersHeaderValue.CreateNameValue);

		// Token: 0x040000B2 RID: 178
		private ICollection<NameValueHeaderValue> parameters;
	}
}
