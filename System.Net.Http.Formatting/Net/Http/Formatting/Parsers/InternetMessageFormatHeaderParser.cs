using System;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x0200005B RID: 91
	internal class InternetMessageFormatHeaderParser
	{
		// Token: 0x060002C6 RID: 710 RVA: 0x0000C800 File Offset: 0x0000AA00
		public InternetMessageFormatHeaderParser(HttpHeaders headers, int maxHeaderSize)
		{
			if (maxHeaderSize < 2)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxHeaderSize", maxHeaderSize, 2);
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			this._headers = headers;
			this._maxHeaderSize = maxHeaderSize;
			this._currentHeader = new InternetMessageFormatHeaderParser.CurrentHeaderFieldStore();
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000C858 File Offset: 0x0000AA58
		public ParserState ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed)
		{
			if (buffer == null)
			{
				throw Error.ArgumentNull("buffer");
			}
			ParserState result = ParserState.NeedMoreData;
			if (bytesConsumed >= bytesReady)
			{
				return result;
			}
			try
			{
				result = InternetMessageFormatHeaderParser.ParseHeaderFields(buffer, bytesReady, ref bytesConsumed, ref this._headerState, this._maxHeaderSize, ref this._totalBytesConsumed, this._currentHeader, this._headers);
			}
			catch (Exception)
			{
				result = ParserState.Invalid;
			}
			return result;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000C8BC File Offset: 0x0000AABC
		private static ParserState ParseHeaderFields(byte[] buffer, int bytesReady, ref int bytesConsumed, ref InternetMessageFormatHeaderParser.HeaderFieldState requestHeaderState, int maximumHeaderLength, ref int totalBytesConsumed, InternetMessageFormatHeaderParser.CurrentHeaderFieldStore currentField, HttpHeaders headers)
		{
			int num = bytesConsumed;
			ParserState result = ParserState.DataTooBig;
			int num2 = (maximumHeaderLength <= 0) ? int.MaxValue : (maximumHeaderLength - totalBytesConsumed + num);
			if (bytesReady < num2)
			{
				result = ParserState.NeedMoreData;
				num2 = bytesReady;
			}
			switch (requestHeaderState)
			{
			case InternetMessageFormatHeaderParser.HeaderFieldState.Name:
				break;
			case InternetMessageFormatHeaderParser.HeaderFieldState.Value:
				goto IL_EE;
			case InternetMessageFormatHeaderParser.HeaderFieldState.AfterCarriageReturn:
				goto IL_166;
			case InternetMessageFormatHeaderParser.HeaderFieldState.FoldingLine:
				goto IL_196;
			default:
				goto IL_1DF;
			}
			IL_42:
			int num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 58)
			{
				if (buffer[bytesConsumed] == 13)
				{
					if (!currentField.IsEmpty())
					{
						result = ParserState.Invalid;
						goto IL_1DF;
					}
					requestHeaderState = InternetMessageFormatHeaderParser.HeaderFieldState.AfterCarriageReturn;
					if (++bytesConsumed == num2)
					{
						goto IL_1DF;
					}
					goto IL_166;
				}
				else if (++bytesConsumed == num2)
				{
					string @string = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentField.Name.Append(@string);
					goto IL_1DF;
				}
			}
			if (bytesConsumed > num3)
			{
				string string2 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentField.Name.Append(string2);
			}
			requestHeaderState = InternetMessageFormatHeaderParser.HeaderFieldState.Value;
			if (++bytesConsumed == num2)
			{
				goto IL_1DF;
			}
			IL_EE:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 13)
			{
				if (++bytesConsumed == num2)
				{
					string string3 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentField.Value.Append(string3);
					goto IL_1DF;
				}
			}
			if (bytesConsumed > num3)
			{
				string string4 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentField.Value.Append(string4);
			}
			requestHeaderState = InternetMessageFormatHeaderParser.HeaderFieldState.AfterCarriageReturn;
			if (++bytesConsumed == num2)
			{
				goto IL_1DF;
			}
			IL_166:
			if (buffer[bytesConsumed] != 10)
			{
				result = ParserState.Invalid;
				goto IL_1DF;
			}
			if (currentField.IsEmpty())
			{
				result = ParserState.Done;
				bytesConsumed++;
				goto IL_1DF;
			}
			requestHeaderState = InternetMessageFormatHeaderParser.HeaderFieldState.FoldingLine;
			if (++bytesConsumed == num2)
			{
				goto IL_1DF;
			}
			IL_196:
			if (buffer[bytesConsumed] != 32 && buffer[bytesConsumed] != 9)
			{
				currentField.CopyTo(headers);
				requestHeaderState = InternetMessageFormatHeaderParser.HeaderFieldState.Name;
				if (bytesConsumed != num2)
				{
					goto IL_42;
				}
			}
			else
			{
				currentField.Value.Append(' ');
				requestHeaderState = InternetMessageFormatHeaderParser.HeaderFieldState.Value;
				if (++bytesConsumed != num2)
				{
					goto IL_EE;
				}
			}
			IL_1DF:
			totalBytesConsumed += bytesConsumed - num;
			return result;
		}

		// Token: 0x0400011C RID: 284
		internal const int MinHeaderSize = 2;

		// Token: 0x0400011D RID: 285
		private int _totalBytesConsumed;

		// Token: 0x0400011E RID: 286
		private int _maxHeaderSize;

		// Token: 0x0400011F RID: 287
		private InternetMessageFormatHeaderParser.HeaderFieldState _headerState;

		// Token: 0x04000120 RID: 288
		private HttpHeaders _headers;

		// Token: 0x04000121 RID: 289
		private InternetMessageFormatHeaderParser.CurrentHeaderFieldStore _currentHeader;

		// Token: 0x0200005C RID: 92
		private enum HeaderFieldState
		{
			// Token: 0x04000123 RID: 291
			Name,
			// Token: 0x04000124 RID: 292
			Value,
			// Token: 0x04000125 RID: 293
			AfterCarriageReturn,
			// Token: 0x04000126 RID: 294
			FoldingLine
		}

		// Token: 0x0200005D RID: 93
		private class CurrentHeaderFieldStore
		{
			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000CAB3 File Offset: 0x0000ACB3
			public StringBuilder Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060002CA RID: 714 RVA: 0x0000CABB File Offset: 0x0000ACBB
			public StringBuilder Value
			{
				get
				{
					return this._value;
				}
			}

			// Token: 0x060002CB RID: 715 RVA: 0x0000CAC3 File Offset: 0x0000ACC3
			public void CopyTo(HttpHeaders headers)
			{
				headers.Add(this._name.ToString(), this._value.ToString().Trim(InternetMessageFormatHeaderParser.CurrentHeaderFieldStore._linearWhiteSpace));
				this.Clear();
			}

			// Token: 0x060002CC RID: 716 RVA: 0x0000CAF1 File Offset: 0x0000ACF1
			public bool IsEmpty()
			{
				return this._name.Length == 0 && this._value.Length == 0;
			}

			// Token: 0x060002CD RID: 717 RVA: 0x0000CB10 File Offset: 0x0000AD10
			private void Clear()
			{
				this._name.Clear();
				this._value.Clear();
			}

			// Token: 0x04000127 RID: 295
			private const int DefaultFieldNameAllocation = 128;

			// Token: 0x04000128 RID: 296
			private const int DefaultFieldValueAllocation = 2048;

			// Token: 0x04000129 RID: 297
			private static readonly char[] _linearWhiteSpace = new char[]
			{
				' ',
				'\t'
			};

			// Token: 0x0400012A RID: 298
			private readonly StringBuilder _name = new StringBuilder(128);

			// Token: 0x0400012B RID: 299
			private readonly StringBuilder _value = new StringBuilder(2048);
		}
	}
}
