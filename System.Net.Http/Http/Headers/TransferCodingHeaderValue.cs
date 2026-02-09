using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x02000034 RID: 52
	public class TransferCodingHeaderValue : ICloneable
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000B971 File Offset: 0x00009B71
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000B979 File Offset: 0x00009B79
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

		// Token: 0x060002DD RID: 733 RVA: 0x0000B994 File Offset: 0x00009B94
		internal TransferCodingHeaderValue()
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000B99C File Offset: 0x00009B9C
		protected TransferCodingHeaderValue(TransferCodingHeaderValue source)
		{
			this.value = source.value;
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add((NameValueHeaderValue)((ICloneable)nameValueHeaderValue).Clone());
				}
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000BA14 File Offset: 0x00009C14
		public TransferCodingHeaderValue(string value)
		{
			HeaderUtilities.CheckValidToken(value, "value");
			this.value = value;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000BA30 File Offset: 0x00009C30
		public static TransferCodingHeaderValue Parse(string input)
		{
			int num = 0;
			return (TransferCodingHeaderValue)TransferCodingHeaderParser.SingleValueParser.ParseValue(input, null, ref num);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000BA54 File Offset: 0x00009C54
		public static bool TryParse(string input, out TransferCodingHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (TransferCodingHeaderParser.SingleValueParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (TransferCodingHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000BA84 File Offset: 0x00009C84
		internal static int GetTransferCodingLength(string input, int startIndex, Func<TransferCodingHeaderValue> transferCodingCreator, out TransferCodingHeaderValue parsedValue)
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
			string text = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			TransferCodingHeaderValue transferCodingHeaderValue;
			if (num >= input.Length || input[num] != ';')
			{
				transferCodingHeaderValue = transferCodingCreator();
				transferCodingHeaderValue.value = text;
				parsedValue = transferCodingHeaderValue;
				return num - startIndex;
			}
			transferCodingHeaderValue = transferCodingCreator();
			transferCodingHeaderValue.value = text;
			num++;
			int nameValueListLength = NameValueHeaderValue.GetNameValueListLength(input, num, ';', transferCodingHeaderValue.Parameters);
			if (nameValueListLength == 0)
			{
				return 0;
			}
			parsedValue = transferCodingHeaderValue;
			return num + nameValueListLength - startIndex;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000BB28 File Offset: 0x00009D28
		public override string ToString()
		{
			return this.value + NameValueHeaderValue.ToString(this.parameters, ';', true);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000BB44 File Offset: 0x00009D44
		public override bool Equals(object obj)
		{
			TransferCodingHeaderValue transferCodingHeaderValue = obj as TransferCodingHeaderValue;
			return transferCodingHeaderValue != null && string.Compare(this.value, transferCodingHeaderValue.value, StringComparison.OrdinalIgnoreCase) == 0 && HeaderUtilities.AreEqualCollections<NameValueHeaderValue>(this.parameters, transferCodingHeaderValue.parameters);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000BB84 File Offset: 0x00009D84
		public override int GetHashCode()
		{
			return this.value.ToLowerInvariant().GetHashCode() ^ NameValueHeaderValue.GetHashCode(this.parameters);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000BBA2 File Offset: 0x00009DA2
		object ICloneable.Clone()
		{
			return new TransferCodingHeaderValue(this);
		}

		// Token: 0x040000CC RID: 204
		private ICollection<NameValueHeaderValue> parameters;

		// Token: 0x040000CD RID: 205
		private string value;
	}
}
