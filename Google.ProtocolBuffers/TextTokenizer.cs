using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B2 RID: 178
	internal sealed class TextTokenizer
	{
		// Token: 0x06000BCF RID: 3023 RVA: 0x0001D701 File Offset: 0x0001B901
		public TextTokenizer(string text)
		{
			this.text = text;
			this.SkipWhitespace();
			this.NextToken();
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0001D71C File Offset: 0x0001B91C
		public bool AtEnd
		{
			get
			{
				return this.currentToken.Length == 0;
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0001D72C File Offset: 0x0001B92C
		public void NextToken()
		{
			this.previousLine = this.line;
			this.previousColumn = this.column;
			while (this.pos < this.matchPos)
			{
				if (this.text[this.pos] == '\n')
				{
					this.line++;
					this.column = 0;
				}
				else
				{
					this.column++;
				}
				this.pos++;
			}
			if (this.matchPos == this.text.Length)
			{
				this.currentToken = "";
				return;
			}
			Match match = TextTokenizer.TokenPattern.Match(this.text, this.matchPos);
			if (match.Success)
			{
				this.currentToken = match.Value;
				this.matchPos += match.Length;
			}
			else
			{
				this.currentToken = this.text[this.matchPos].ToString();
				this.matchPos++;
			}
			this.SkipWhitespace();
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0001D83C File Offset: 0x0001BA3C
		private void SkipWhitespace()
		{
			Match match = TextTokenizer.WhitespaceAndCommentPattern.Match(this.text, this.matchPos);
			if (match.Success)
			{
				this.matchPos += match.Length;
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0001D87B File Offset: 0x0001BA7B
		public bool TryConsume(string token)
		{
			if (this.currentToken == token)
			{
				this.NextToken();
				return true;
			}
			return false;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0001D894 File Offset: 0x0001BA94
		public void Consume(string token)
		{
			if (!this.TryConsume(token))
			{
				throw this.CreateFormatException("Expected \"" + token + "\".");
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0001D8B8 File Offset: 0x0001BAB8
		public bool LookingAtInteger()
		{
			if (this.currentToken.Length == 0)
			{
				return false;
			}
			char c = this.currentToken[0];
			return ('0' <= c && c <= '9') || c == '-' || c == '+';
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0001D8F8 File Offset: 0x0001BAF8
		public string ConsumeIdentifier()
		{
			foreach (char c in this.currentToken)
			{
				if (('a' > c || c > 'z') && ('A' > c || c > 'Z') && ('0' > c || c > '9') && c != '_' && c != '.')
				{
					throw this.CreateFormatException("Expected identifier.");
				}
			}
			string result = this.currentToken;
			this.NextToken();
			return result;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0001D968 File Offset: 0x0001BB68
		public int ConsumeInt32()
		{
			int result;
			try
			{
				int num = TextFormat.ParseInt32(this.currentToken);
				this.NextToken();
				result = num;
			}
			catch (FormatException e)
			{
				throw this.CreateIntegerParseException(e);
			}
			return result;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0001D9A8 File Offset: 0x0001BBA8
		public uint ConsumeUInt32()
		{
			uint result;
			try
			{
				uint num = TextFormat.ParseUInt32(this.currentToken);
				this.NextToken();
				result = num;
			}
			catch (FormatException e)
			{
				throw this.CreateIntegerParseException(e);
			}
			return result;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0001D9E8 File Offset: 0x0001BBE8
		public long ConsumeInt64()
		{
			long result;
			try
			{
				long num = TextFormat.ParseInt64(this.currentToken);
				this.NextToken();
				result = num;
			}
			catch (FormatException e)
			{
				throw this.CreateIntegerParseException(e);
			}
			return result;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0001DA28 File Offset: 0x0001BC28
		public ulong ConsumeUInt64()
		{
			ulong result;
			try
			{
				ulong num = TextFormat.ParseUInt64(this.currentToken);
				this.NextToken();
				result = num;
			}
			catch (FormatException e)
			{
				throw this.CreateIntegerParseException(e);
			}
			return result;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0001DA68 File Offset: 0x0001BC68
		public double ConsumeDouble()
		{
			if (TextTokenizer.DoubleInfinity.IsMatch(this.currentToken))
			{
				bool flag = this.currentToken.StartsWith("-");
				this.NextToken();
				if (!flag)
				{
					return double.PositiveInfinity;
				}
				return double.NegativeInfinity;
			}
			else
			{
				if (this.currentToken.Equals("nan", StringComparison.InvariantCultureIgnoreCase))
				{
					this.NextToken();
					return double.NaN;
				}
				double result;
				try
				{
					double num = double.Parse(this.currentToken, CultureInfo.InvariantCulture);
					this.NextToken();
					result = num;
				}
				catch (FormatException e)
				{
					throw this.CreateFloatParseException(e);
				}
				catch (OverflowException e2)
				{
					throw this.CreateFloatParseException(e2);
				}
				return result;
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0001DB24 File Offset: 0x0001BD24
		public float ConsumeFloat()
		{
			if (TextTokenizer.FloatInfinity.IsMatch(this.currentToken))
			{
				bool flag = this.currentToken.StartsWith("-");
				this.NextToken();
				if (!flag)
				{
					return float.PositiveInfinity;
				}
				return float.NegativeInfinity;
			}
			else
			{
				if (TextTokenizer.FloatNan.IsMatch(this.currentToken))
				{
					this.NextToken();
					return float.NaN;
				}
				if (this.currentToken.EndsWith("f"))
				{
					this.currentToken = this.currentToken.TrimEnd(new char[]
					{
						'f'
					});
				}
				float result;
				try
				{
					float num = float.Parse(this.currentToken, CultureInfo.InvariantCulture);
					this.NextToken();
					result = num;
				}
				catch (FormatException e)
				{
					throw this.CreateFloatParseException(e);
				}
				catch (OverflowException e2)
				{
					throw this.CreateFloatParseException(e2);
				}
				return result;
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0001DC08 File Offset: 0x0001BE08
		public bool ConsumeBoolean()
		{
			if (this.currentToken == "true")
			{
				this.NextToken();
				return true;
			}
			if (this.currentToken == "false")
			{
				this.NextToken();
				return false;
			}
			throw this.CreateFormatException("Expected \"true\" or \"false\".");
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0001DC54 File Offset: 0x0001BE54
		public string ConsumeString()
		{
			return this.ConsumeByteString().ToStringUtf8();
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0001DC64 File Offset: 0x0001BE64
		public ByteString ConsumeByteString()
		{
			char c = (this.currentToken.Length > 0) ? this.currentToken[0] : '\0';
			if (c != '"' && c != '\'')
			{
				throw this.CreateFormatException("Expected string.");
			}
			if (this.currentToken.Length < 2 || this.currentToken[this.currentToken.Length - 1] != c)
			{
				throw this.CreateFormatException("String missing ending quote.");
			}
			ByteString result;
			try
			{
				string input = this.currentToken.Substring(1, this.currentToken.Length - 2);
				ByteString byteString = TextFormat.UnescapeBytes(input);
				this.NextToken();
				result = byteString;
			}
			catch (FormatException ex)
			{
				throw this.CreateFormatException(ex.Message);
			}
			return result;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0001DD28 File Offset: 0x0001BF28
		public FormatException CreateFormatException(string description)
		{
			return new FormatException(string.Concat(new object[]
			{
				this.line + 1,
				":",
				this.column + 1,
				": ",
				description
			}));
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0001DD7C File Offset: 0x0001BF7C
		public FormatException CreateFormatExceptionPreviousToken(string description)
		{
			return new FormatException(string.Concat(new object[]
			{
				this.previousLine + 1,
				":",
				this.previousColumn + 1,
				": ",
				description
			}));
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0001DDCF File Offset: 0x0001BFCF
		private FormatException CreateIntegerParseException(FormatException e)
		{
			return this.CreateFormatException("Couldn't parse integer: " + e.Message);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0001DDE7 File Offset: 0x0001BFE7
		private FormatException CreateFloatParseException(Exception e)
		{
			return this.CreateFormatException("Couldn't parse number: " + e.Message);
		}

		// Token: 0x040002BA RID: 698
		private readonly string text;

		// Token: 0x040002BB RID: 699
		private string currentToken;

		// Token: 0x040002BC RID: 700
		private int matchPos;

		// Token: 0x040002BD RID: 701
		private int pos;

		// Token: 0x040002BE RID: 702
		private int line;

		// Token: 0x040002BF RID: 703
		private int column;

		// Token: 0x040002C0 RID: 704
		private int previousLine;

		// Token: 0x040002C1 RID: 705
		private int previousColumn;

		// Token: 0x040002C2 RID: 706
		internal static readonly Regex WhitespaceAndCommentPattern = new Regex("\\G(?>(\\s|(#.*$))+)", RegexOptions.Multiline | RegexOptions.Compiled);

		// Token: 0x040002C3 RID: 707
		private static readonly Regex TokenPattern = new Regex("\\G[a-zA-Z_](?>[0-9a-zA-Z_+-]*)|\\G[0-9+-](?>[0-9a-zA-Z_.+-]*)|\\G\"(?>([^\"\\\n\\\\]|\\\\.)*)(\"|\\\\?$)|\\G'(?>([^\"\\\n\\\\]|\\\\.)*)('|\\\\?$)", RegexOptions.Multiline | RegexOptions.Compiled);

		// Token: 0x040002C4 RID: 708
		private static readonly Regex DoubleInfinity = new Regex("^-?inf(inity)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x040002C5 RID: 709
		private static readonly Regex FloatInfinity = new Regex("^-?inf(inity)?f?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x040002C6 RID: 710
		private static readonly Regex FloatNan = new Regex("^nanf?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
