using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x02000047 RID: 71
	internal class FormUrlEncodedParser
	{
		// Token: 0x06000251 RID: 593 RVA: 0x00009FD8 File Offset: 0x000081D8
		public FormUrlEncodedParser(ICollection<KeyValuePair<string, string>> nameValuePairs, long maxMessageSize)
		{
			if (maxMessageSize < 1L)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxMessageSize", maxMessageSize, 1);
			}
			if (nameValuePairs == null)
			{
				throw Error.ArgumentNull("nameValuePairs");
			}
			this._nameValuePairs = nameValuePairs;
			this._maxMessageSize = maxMessageSize;
			this._currentNameValuePair = new FormUrlEncodedParser.CurrentNameValuePair();
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000A030 File Offset: 0x00008230
		public ParserState ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed, bool isFinal)
		{
			if (buffer == null)
			{
				throw Error.ArgumentNull("buffer");
			}
			ParserState parserState = ParserState.NeedMoreData;
			if (bytesConsumed >= bytesReady)
			{
				if (isFinal)
				{
					parserState = this.CopyCurrent(parserState);
				}
				return parserState;
			}
			try
			{
				parserState = FormUrlEncodedParser.ParseNameValuePairs(buffer, bytesReady, ref bytesConsumed, ref this._nameValueState, this._maxMessageSize, ref this._totalBytesConsumed, this._currentNameValuePair, this._nameValuePairs);
				if (isFinal)
				{
					parserState = this.CopyCurrent(parserState);
				}
			}
			catch (Exception)
			{
				parserState = ParserState.Invalid;
			}
			return parserState;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000A0AC File Offset: 0x000082AC
		private static ParserState ParseNameValuePairs(byte[] buffer, int bytesReady, ref int bytesConsumed, ref FormUrlEncodedParser.NameValueState nameValueState, long maximumLength, ref long totalBytesConsumed, FormUrlEncodedParser.CurrentNameValuePair currentNameValuePair, ICollection<KeyValuePair<string, string>> nameValuePairs)
		{
			int num = bytesConsumed;
			ParserState result = ParserState.DataTooBig;
			long num2 = (maximumLength <= 0L) ? long.MaxValue : (maximumLength - totalBytesConsumed + (long)num);
			if ((long)bytesReady < num2)
			{
				result = ParserState.NeedMoreData;
				num2 = (long)bytesReady;
			}
			switch (nameValueState)
			{
			case FormUrlEncodedParser.NameValueState.Name:
				break;
			case FormUrlEncodedParser.NameValueState.Value:
				goto IL_F1;
			default:
				goto IL_174;
			}
			int num3;
			for (;;)
			{
				IL_42:
				num3 = bytesConsumed;
				while (buffer[bytesConsumed] != 61 && buffer[bytesConsumed] != 38)
				{
					if ((long)(++bytesConsumed) == num2)
					{
						goto Block_4;
					}
				}
				if (bytesConsumed > num3)
				{
					string @string = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentNameValuePair.Name.Append(@string);
				}
				if (buffer[bytesConsumed] == 61)
				{
					goto Block_7;
				}
				currentNameValuePair.CopyNameOnlyTo(nameValuePairs);
				if ((long)(++bytesConsumed) == num2)
				{
					goto Block_9;
				}
			}
			Block_4:
			string string2 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentNameValuePair.Name.Append(string2);
			goto IL_174;
			Block_7:
			nameValueState = FormUrlEncodedParser.NameValueState.Value;
			if ((long)(++bytesConsumed) != num2)
			{
				goto IL_F1;
			}
			Block_9:
			goto IL_174;
			IL_F1:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 38)
			{
				if ((long)(++bytesConsumed) == num2)
				{
					string string3 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentNameValuePair.Value.Append(string3);
					goto IL_174;
				}
			}
			if (bytesConsumed > num3)
			{
				string string4 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentNameValuePair.Value.Append(string4);
			}
			currentNameValuePair.CopyTo(nameValuePairs);
			nameValueState = FormUrlEncodedParser.NameValueState.Name;
			if ((long)(++bytesConsumed) != num2)
			{
				goto IL_42;
			}
			IL_174:
			totalBytesConsumed += (long)(bytesConsumed - num);
			return result;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000A239 File Offset: 0x00008439
		private ParserState CopyCurrent(ParserState parseState)
		{
			if (this._nameValueState == FormUrlEncodedParser.NameValueState.Name)
			{
				if (this._totalBytesConsumed > 0L)
				{
					this._currentNameValuePair.CopyNameOnlyTo(this._nameValuePairs);
				}
			}
			else
			{
				this._currentNameValuePair.CopyTo(this._nameValuePairs);
			}
			if (parseState != ParserState.NeedMoreData)
			{
				return parseState;
			}
			return ParserState.Done;
		}

		// Token: 0x040000B7 RID: 183
		private const int MinMessageSize = 1;

		// Token: 0x040000B8 RID: 184
		private long _totalBytesConsumed;

		// Token: 0x040000B9 RID: 185
		private long _maxMessageSize;

		// Token: 0x040000BA RID: 186
		private FormUrlEncodedParser.NameValueState _nameValueState;

		// Token: 0x040000BB RID: 187
		private ICollection<KeyValuePair<string, string>> _nameValuePairs;

		// Token: 0x040000BC RID: 188
		private readonly FormUrlEncodedParser.CurrentNameValuePair _currentNameValuePair;

		// Token: 0x02000048 RID: 72
		private enum NameValueState
		{
			// Token: 0x040000BE RID: 190
			Name,
			// Token: 0x040000BF RID: 191
			Value
		}

		// Token: 0x02000049 RID: 73
		private class CurrentNameValuePair
		{
			// Token: 0x17000090 RID: 144
			// (get) Token: 0x06000255 RID: 597 RVA: 0x0000A277 File Offset: 0x00008477
			public StringBuilder Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x06000256 RID: 598 RVA: 0x0000A27F File Offset: 0x0000847F
			public StringBuilder Value
			{
				get
				{
					return this._value;
				}
			}

			// Token: 0x06000257 RID: 599 RVA: 0x0000A288 File Offset: 0x00008488
			public void CopyTo(ICollection<KeyValuePair<string, string>> nameValuePairs)
			{
				string key = UriQueryUtility.UrlDecode(this._name.ToString());
				string str = this._value.ToString();
				string value = UriQueryUtility.UrlDecode(str);
				nameValuePairs.Add(new KeyValuePair<string, string>(key, value));
				this.Clear();
			}

			// Token: 0x06000258 RID: 600 RVA: 0x0000A2CC File Offset: 0x000084CC
			public void CopyNameOnlyTo(ICollection<KeyValuePair<string, string>> nameValuePairs)
			{
				string key = UriQueryUtility.UrlDecode(this._name.ToString());
				string empty = string.Empty;
				nameValuePairs.Add(new KeyValuePair<string, string>(key, empty));
				this.Clear();
			}

			// Token: 0x06000259 RID: 601 RVA: 0x0000A303 File Offset: 0x00008503
			private void Clear()
			{
				this._name.Clear();
				this._value.Clear();
			}

			// Token: 0x040000C0 RID: 192
			private const int DefaultNameAllocation = 128;

			// Token: 0x040000C1 RID: 193
			private const int DefaultValueAllocation = 2048;

			// Token: 0x040000C2 RID: 194
			private readonly StringBuilder _name = new StringBuilder(128);

			// Token: 0x040000C3 RID: 195
			private readonly StringBuilder _value = new StringBuilder(2048);
		}
	}
}
