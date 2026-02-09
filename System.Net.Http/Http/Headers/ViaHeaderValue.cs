using System;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x02000037 RID: 55
	public class ViaHeaderValue : ICloneable
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		public string ProtocolName
		{
			get
			{
				return this.protocolName;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		public string ProtocolVersion
		{
			get
			{
				return this.protocolVersion;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		public string ReceivedBy
		{
			get
			{
				return this.receivedBy;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		public string Comment
		{
			get
			{
				return this.comment;
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000BDE8 File Offset: 0x00009FE8
		public ViaHeaderValue(string protocolVersion, string receivedBy) : this(protocolVersion, receivedBy, null, null)
		{
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000BDF4 File Offset: 0x00009FF4
		public ViaHeaderValue(string protocolVersion, string receivedBy, string protocolName) : this(protocolVersion, receivedBy, protocolName, null)
		{
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000BE00 File Offset: 0x0000A000
		public ViaHeaderValue(string protocolVersion, string receivedBy, string protocolName, string comment)
		{
			HeaderUtilities.CheckValidToken(protocolVersion, "protocolVersion");
			ViaHeaderValue.CheckReceivedBy(receivedBy);
			if (!string.IsNullOrEmpty(protocolName))
			{
				HeaderUtilities.CheckValidToken(protocolName, "protocolName");
				this.protocolName = protocolName;
			}
			if (!string.IsNullOrEmpty(comment))
			{
				HeaderUtilities.CheckValidComment(comment, "comment");
				this.comment = comment;
			}
			this.protocolVersion = protocolVersion;
			this.receivedBy = receivedBy;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000BE69 File Offset: 0x0000A069
		private ViaHeaderValue()
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000BE71 File Offset: 0x0000A071
		private ViaHeaderValue(ViaHeaderValue source)
		{
			this.protocolName = source.protocolName;
			this.protocolVersion = source.protocolVersion;
			this.receivedBy = source.receivedBy;
			this.comment = source.comment;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.protocolName))
			{
				stringBuilder.Append(this.protocolName);
				stringBuilder.Append('/');
			}
			stringBuilder.Append(this.protocolVersion);
			stringBuilder.Append(' ');
			stringBuilder.Append(this.receivedBy);
			if (!string.IsNullOrEmpty(this.comment))
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(this.comment);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000BF30 File Offset: 0x0000A130
		public override bool Equals(object obj)
		{
			ViaHeaderValue viaHeaderValue = obj as ViaHeaderValue;
			return viaHeaderValue != null && (string.Compare(this.protocolVersion, viaHeaderValue.protocolVersion, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this.receivedBy, viaHeaderValue.receivedBy, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this.protocolName, viaHeaderValue.protocolName, StringComparison.OrdinalIgnoreCase) == 0) && string.CompareOrdinal(this.comment, viaHeaderValue.comment) == 0;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000BF9C File Offset: 0x0000A19C
		public override int GetHashCode()
		{
			int num = this.protocolVersion.ToLowerInvariant().GetHashCode() ^ this.receivedBy.ToLowerInvariant().GetHashCode();
			if (!string.IsNullOrEmpty(this.protocolName))
			{
				num ^= this.protocolName.ToLowerInvariant().GetHashCode();
			}
			if (!string.IsNullOrEmpty(this.comment))
			{
				num ^= this.comment.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000C008 File Offset: 0x0000A208
		public static ViaHeaderValue Parse(string input)
		{
			int num = 0;
			return (ViaHeaderValue)GenericHeaderParser.SingleValueViaParser.ParseValue(input, null, ref num);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000C02C File Offset: 0x0000A22C
		public static bool TryParse(string input, out ViaHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueViaParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (ViaHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000C05C File Offset: 0x0000A25C
		internal static int GetViaLength(string input, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			string text = null;
			string text2 = null;
			int num = ViaHeaderValue.GetProtocolEndIndex(input, startIndex, out text, out text2);
			if (num == startIndex || num == input.Length)
			{
				return 0;
			}
			string text3 = null;
			int hostLength = HttpRuleParser.GetHostLength(input, num, true, out text3);
			if (hostLength == 0)
			{
				return 0;
			}
			num += hostLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			string text4 = null;
			if (num < input.Length && input[num] == '(')
			{
				int num2 = 0;
				if (HttpRuleParser.GetCommentLength(input, num, out num2) != HttpParseResult.Parsed)
				{
					return 0;
				}
				text4 = input.Substring(num, num2);
				num += num2;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
			}
			parsedValue = new ViaHeaderValue
			{
				protocolVersion = text2,
				protocolName = text,
				receivedBy = text3,
				comment = text4
			};
			return num - startIndex;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000C134 File Offset: 0x0000A334
		private static int GetProtocolEndIndex(string input, int startIndex, out string protocolName, out string protocolVersion)
		{
			protocolName = null;
			protocolVersion = null;
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0)
			{
				return 0;
			}
			int num = startIndex + tokenLength;
			int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, num);
			num += whitespaceLength;
			if (num == input.Length)
			{
				return 0;
			}
			if (input[num] == '/')
			{
				protocolName = input.Substring(startIndex, tokenLength);
				num++;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
				tokenLength = HttpRuleParser.GetTokenLength(input, num);
				if (tokenLength == 0)
				{
					return 0;
				}
				protocolVersion = input.Substring(num, tokenLength);
				num += tokenLength;
				whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, num);
				num += whitespaceLength;
			}
			else
			{
				protocolVersion = input.Substring(startIndex, tokenLength);
			}
			if (whitespaceLength == 0)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000C1CD File Offset: 0x0000A3CD
		object ICloneable.Clone()
		{
			return new ViaHeaderValue(this);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		private static void CheckReceivedBy(string receivedBy)
		{
			if (string.IsNullOrEmpty(receivedBy))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "receivedBy");
			}
			string text = null;
			if (HttpRuleParser.GetHostLength(receivedBy, 0, true, out text) != receivedBy.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					receivedBy
				}));
			}
		}

		// Token: 0x040000D0 RID: 208
		private string protocolName;

		// Token: 0x040000D1 RID: 209
		private string protocolVersion;

		// Token: 0x040000D2 RID: 210
		private string receivedBy;

		// Token: 0x040000D3 RID: 211
		private string comment;
	}
}
