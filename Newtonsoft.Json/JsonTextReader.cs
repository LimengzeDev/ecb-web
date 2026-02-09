using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200006A RID: 106
	public class JsonTextReader : JsonReader, IJsonLineInfo
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x0000EC71 File Offset: 0x0000CE71
		public JsonTextReader(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._reader = reader;
			this._lineNumber = 1;
			this._chars = new char[4097];
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000ECA5 File Offset: 0x0000CEA5
		internal void SetCharBuffer(char[] chars)
		{
			this._chars = chars;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000ECAE File Offset: 0x0000CEAE
		private StringBuffer GetBuffer()
		{
			if (this._buffer == null)
			{
				this._buffer = new StringBuffer(4096);
			}
			else
			{
				this._buffer.Position = 0;
			}
			return this._buffer;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000ECDC File Offset: 0x0000CEDC
		private void OnNewLine(int pos)
		{
			this._lineNumber++;
			this._lineStartPos = pos - 1;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000ECF8 File Offset: 0x0000CEF8
		private void ParseString(char quote)
		{
			this._charPos++;
			this.ShiftBufferIfNeeded();
			this.ReadStringIntoBuffer(quote);
			if (this._readType == ReadType.ReadAsBytes)
			{
				byte[] value;
				if (this._stringReference.Length == 0)
				{
					value = new byte[0];
				}
				else
				{
					value = Convert.FromBase64CharArray(this._stringReference.Chars, this._stringReference.StartIndex, this._stringReference.Length);
				}
				base.SetToken(JsonToken.Bytes, value);
				return;
			}
			if (this._readType == ReadType.ReadAsString)
			{
				string value2 = this._stringReference.ToString();
				base.SetToken(JsonToken.String, value2);
				this.QuoteChar = quote;
				return;
			}
			string text = this._stringReference.ToString();
			if (this._dateParseHandling != DateParseHandling.None && text.Length > 0)
			{
				if (text[0] == '/')
				{
					if (text.StartsWith("/Date(", StringComparison.Ordinal) && text.EndsWith(")/", StringComparison.Ordinal))
					{
						this.ParseDateMicrosoft(text);
						return;
					}
				}
				else if (char.IsDigit(text[0]) && text.Length >= 19 && text.Length <= 40 && this.ParseDateIso(text))
				{
					return;
				}
			}
			base.SetToken(JsonToken.String, text);
			this.QuoteChar = quote;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000EE2C File Offset: 0x0000D02C
		private bool ParseDateIso(string text)
		{
			DateTime dateTime;
			if (this._readType == ReadType.ReadAsDateTimeOffset || (this._readType == ReadType.Read && this._dateParseHandling == DateParseHandling.DateTimeOffset))
			{
				DateTimeOffset dateTimeOffset;
				if (DateTimeOffset.TryParseExact(text, "yyyy-MM-ddTHH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTimeOffset))
				{
					base.SetToken(JsonToken.Date, dateTimeOffset);
					return true;
				}
			}
			else if (DateTime.TryParseExact(text, "yyyy-MM-ddTHH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime))
			{
				dateTime = JsonConvert.EnsureDateTime(dateTime, base.DateTimeZoneHandling);
				base.SetToken(JsonToken.Date, dateTime);
				return true;
			}
			return false;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		private void ParseDateMicrosoft(string text)
		{
			string text2 = text.Substring(6, text.Length - 8);
			DateTimeKind dateTimeKind = DateTimeKind.Utc;
			int num = text2.IndexOf('+', 1);
			if (num == -1)
			{
				num = text2.IndexOf('-', 1);
			}
			TimeSpan timeSpan = TimeSpan.Zero;
			if (num != -1)
			{
				dateTimeKind = DateTimeKind.Local;
				timeSpan = JsonTextReader.ReadOffset(text2.Substring(num));
				text2 = text2.Substring(0, num);
			}
			long javaScriptTicks = long.Parse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture);
			DateTime dateTime = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
			if (this._readType == ReadType.ReadAsDateTimeOffset || (this._readType == ReadType.Read && this._dateParseHandling == DateParseHandling.DateTimeOffset))
			{
				base.SetToken(JsonToken.Date, new DateTimeOffset(dateTime.Add(timeSpan).Ticks, timeSpan));
				return;
			}
			DateTime dateTime2;
			switch (dateTimeKind)
			{
			case DateTimeKind.Unspecified:
				dateTime2 = DateTime.SpecifyKind(dateTime.ToLocalTime(), DateTimeKind.Unspecified);
				goto IL_DA;
			case DateTimeKind.Local:
				dateTime2 = dateTime.ToLocalTime();
				goto IL_DA;
			}
			dateTime2 = dateTime;
			IL_DA:
			dateTime2 = JsonConvert.EnsureDateTime(dateTime2, base.DateTimeZoneHandling);
			base.SetToken(JsonToken.Date, dateTime2);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000EFB9 File Offset: 0x0000D1B9
		private static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count)
		{
			Buffer.BlockCopy(src, srcOffset * 2, dst, dstOffset * 2, count * 2);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000EFCC File Offset: 0x0000D1CC
		private void ShiftBufferIfNeeded()
		{
			int num = this._chars.Length;
			if ((double)(num - this._charPos) <= (double)num * 0.1)
			{
				int num2 = this._charsUsed - this._charPos;
				if (num2 > 0)
				{
					JsonTextReader.BlockCopyChars(this._chars, this._charPos, this._chars, 0, num2);
				}
				this._lineStartPos -= this._charPos;
				this._charPos = 0;
				this._charsUsed = num2;
				this._chars[this._charsUsed] = '\0';
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000F053 File Offset: 0x0000D253
		private int ReadData(bool append)
		{
			return this.ReadData(append, 0);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000F060 File Offset: 0x0000D260
		private int ReadData(bool append, int charsRequired)
		{
			if (this._isEndOfFile)
			{
				return 0;
			}
			if (this._charsUsed + charsRequired >= this._chars.Length - 1)
			{
				if (append)
				{
					int num = Math.Max(this._chars.Length * 2, this._charsUsed + charsRequired + 1);
					char[] array = new char[num];
					JsonTextReader.BlockCopyChars(this._chars, 0, array, 0, this._chars.Length);
					this._chars = array;
				}
				else
				{
					int num2 = this._charsUsed - this._charPos;
					if (num2 + charsRequired + 1 >= this._chars.Length)
					{
						char[] array2 = new char[num2 + charsRequired + 1];
						if (num2 > 0)
						{
							JsonTextReader.BlockCopyChars(this._chars, this._charPos, array2, 0, num2);
						}
						this._chars = array2;
					}
					else if (num2 > 0)
					{
						JsonTextReader.BlockCopyChars(this._chars, this._charPos, this._chars, 0, num2);
					}
					this._lineStartPos -= this._charPos;
					this._charPos = 0;
					this._charsUsed = num2;
				}
			}
			int count = this._chars.Length - this._charsUsed - 1;
			int num3 = this._reader.Read(this._chars, this._charsUsed, count);
			this._charsUsed += num3;
			if (num3 == 0)
			{
				this._isEndOfFile = true;
			}
			this._chars[this._charsUsed] = '\0';
			return num3;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000F1B3 File Offset: 0x0000D3B3
		private bool EnsureChars(int relativePosition, bool append)
		{
			return this._charPos + relativePosition < this._charsUsed || this.ReadChars(relativePosition, append);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
		private bool ReadChars(int relativePosition, bool append)
		{
			if (this._isEndOfFile)
			{
				return false;
			}
			int num = this._charPos + relativePosition - this._charsUsed + 1;
			int num2 = 0;
			do
			{
				int num3 = this.ReadData(append, num - num2);
				if (num3 == 0)
				{
					break;
				}
				num2 += num3;
			}
			while (num2 < num);
			return num2 >= num;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000F218 File Offset: 0x0000D418
		private static TimeSpan ReadOffset(string offsetText)
		{
			bool flag = offsetText[0] == '-';
			int num = int.Parse(offsetText.Substring(1, 2), NumberStyles.Integer, CultureInfo.InvariantCulture);
			int num2 = 0;
			if (offsetText.Length >= 5)
			{
				num2 = int.Parse(offsetText.Substring(3, 2), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			TimeSpan result = TimeSpan.FromHours((double)num) + TimeSpan.FromMinutes((double)num2);
			if (flag)
			{
				result = result.Negate();
			}
			return result;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000F284 File Offset: 0x0000D484
		[DebuggerStepThrough]
		public override bool Read()
		{
			this._readType = ReadType.Read;
			if (!this.ReadInternal())
			{
				base.SetToken(JsonToken.None);
				return false;
			}
			return true;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000F29F File Offset: 0x0000D49F
		public override byte[] ReadAsBytes()
		{
			return base.ReadAsBytesInternal();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000F2A7 File Offset: 0x0000D4A7
		public override decimal? ReadAsDecimal()
		{
			return base.ReadAsDecimalInternal();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000F2AF File Offset: 0x0000D4AF
		public override int? ReadAsInt32()
		{
			return base.ReadAsInt32Internal();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000F2B7 File Offset: 0x0000D4B7
		public override string ReadAsString()
		{
			return base.ReadAsStringInternal();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000F2BF File Offset: 0x0000D4BF
		public override DateTime? ReadAsDateTime()
		{
			return base.ReadAsDateTimeInternal();
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000F2C7 File Offset: 0x0000D4C7
		public override DateTimeOffset? ReadAsDateTimeOffset()
		{
			return base.ReadAsDateTimeOffsetInternal();
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
		internal override bool ReadInternal()
		{
			for (;;)
			{
				switch (this._currentState)
				{
				case JsonReader.State.Start:
				case JsonReader.State.Property:
				case JsonReader.State.ArrayStart:
				case JsonReader.State.Array:
				case JsonReader.State.ConstructorStart:
				case JsonReader.State.Constructor:
					goto IL_43;
				case JsonReader.State.Complete:
				case JsonReader.State.Closed:
				case JsonReader.State.Error:
					continue;
				case JsonReader.State.ObjectStart:
				case JsonReader.State.Object:
					goto IL_4A;
				case JsonReader.State.PostValue:
					if (this.ParsePostValue())
					{
						return true;
					}
					continue;
				case JsonReader.State.Finished:
					goto IL_5B;
				}
				break;
			}
			throw JsonReaderException.Create(this, "Unexpected state: {0}.".FormatWith(CultureInfo.InvariantCulture, base.CurrentState));
			IL_43:
			return this.ParseValue();
			IL_4A:
			return this.ParseObject();
			IL_5B:
			if (!this.EnsureChars(0, false))
			{
				return false;
			}
			this.EatWhitespace(false);
			if (this._isEndOfFile)
			{
				return false;
			}
			if (this._chars[this._charPos] == '/')
			{
				this.ParseComment();
				return true;
			}
			throw JsonReaderException.Create(this, "Additional text encountered after finished reading JSON content: {0}.".FormatWith(CultureInfo.InvariantCulture, this._chars[this._charPos]));
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		private void ReadStringIntoBuffer(char quote)
		{
			int num = this._charPos;
			int charPos = this._charPos;
			int num2 = this._charPos;
			StringBuffer stringBuffer = null;
			char c2;
			for (;;)
			{
				char c = this._chars[num++];
				if (c <= '\r')
				{
					if (c != '\0')
					{
						if (c != '\n')
						{
							if (c == '\r')
							{
								this._charPos = num - 1;
								this.ProcessCarriageReturn(true);
								num = this._charPos;
							}
						}
						else
						{
							this._charPos = num - 1;
							this.ProcessLineFeed();
							num = this._charPos;
						}
					}
					else if (this._charsUsed == num - 1)
					{
						num--;
						if (this.ReadData(true) == 0)
						{
							break;
						}
					}
				}
				else if (c != '"' && c != '\'')
				{
					if (c == '\\')
					{
						this._charPos = num;
						if (!this.EnsureChars(0, true))
						{
							goto Block_10;
						}
						int writeToPosition = num - 1;
						c2 = this._chars[num];
						char c3 = c2;
						char c4;
						if (c3 <= '\\')
						{
							if (c3 <= '\'')
							{
								if (c3 != '"' && c3 != '\'')
								{
									goto Block_14;
								}
							}
							else if (c3 != '/')
							{
								if (c3 != '\\')
								{
									goto Block_16;
								}
								num++;
								c4 = '\\';
								goto IL_2BF;
							}
							c4 = c2;
							num++;
						}
						else if (c3 <= 'f')
						{
							if (c3 != 'b')
							{
								if (c3 != 'f')
								{
									goto Block_19;
								}
								num++;
								c4 = '\f';
							}
							else
							{
								num++;
								c4 = '\b';
							}
						}
						else
						{
							if (c3 != 'n')
							{
								switch (c3)
								{
								case 'r':
									num++;
									c4 = '\r';
									goto IL_2BF;
								case 't':
									num++;
									c4 = '\t';
									goto IL_2BF;
								case 'u':
									num++;
									this._charPos = num;
									c4 = this.ParseUnicode();
									if (StringUtils.IsLowSurrogate(c4))
									{
										c4 = '�';
									}
									else if (StringUtils.IsHighSurrogate(c4))
									{
										bool flag;
										do
										{
											flag = false;
											if (this.EnsureChars(2, true) && this._chars[this._charPos] == '\\' && this._chars[this._charPos + 1] == 'u')
											{
												char writeChar = c4;
												this._charPos += 2;
												c4 = this.ParseUnicode();
												if (!StringUtils.IsLowSurrogate(c4))
												{
													if (StringUtils.IsHighSurrogate(c4))
													{
														writeChar = '�';
														flag = true;
													}
													else
													{
														writeChar = '�';
													}
												}
												if (stringBuffer == null)
												{
													stringBuffer = this.GetBuffer();
												}
												this.WriteCharToBuffer(stringBuffer, writeChar, num2, writeToPosition);
												num2 = this._charPos;
											}
											else
											{
												c4 = '�';
											}
										}
										while (flag);
									}
									num = this._charPos;
									goto IL_2BF;
								}
								goto Block_21;
							}
							num++;
							c4 = '\n';
						}
						IL_2BF:
						if (stringBuffer == null)
						{
							stringBuffer = this.GetBuffer();
						}
						this.WriteCharToBuffer(stringBuffer, c4, num2, writeToPosition);
						num2 = num;
					}
				}
				else if (this._chars[num - 1] == quote)
				{
					goto Block_30;
				}
			}
			this._charPos = num;
			throw JsonReaderException.Create(this, "Unterminated string. Expected delimiter: {0}.".FormatWith(CultureInfo.InvariantCulture, quote));
			Block_10:
			this._charPos = num;
			throw JsonReaderException.Create(this, "Unterminated string. Expected delimiter: {0}.".FormatWith(CultureInfo.InvariantCulture, quote));
			Block_14:
			Block_16:
			Block_19:
			Block_21:
			num++;
			this._charPos = num;
			throw JsonReaderException.Create(this, "Bad JSON escape sequence: {0}.".FormatWith(CultureInfo.InvariantCulture, "\\" + c2));
			Block_30:
			num--;
			if (charPos == num2)
			{
				this._stringReference = new StringReference(this._chars, charPos, num - charPos);
			}
			else
			{
				if (stringBuffer == null)
				{
					stringBuffer = this.GetBuffer();
				}
				if (num > num2)
				{
					stringBuffer.Append(this._chars, num2, num - num2);
				}
				this._stringReference = new StringReference(stringBuffer.GetInternalBuffer(), 0, stringBuffer.Position);
			}
			num++;
			this._charPos = num;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000F748 File Offset: 0x0000D948
		private void WriteCharToBuffer(StringBuffer buffer, char writeChar, int lastWritePosition, int writeToPosition)
		{
			if (writeToPosition > lastWritePosition)
			{
				buffer.Append(this._chars, lastWritePosition, writeToPosition - lastWritePosition);
			}
			buffer.Append(writeChar);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000F768 File Offset: 0x0000D968
		private char ParseUnicode()
		{
			if (this.EnsureChars(4, true))
			{
				string s = new string(this._chars, this._charPos, 4);
				char c = Convert.ToChar(int.Parse(s, NumberStyles.HexNumber, NumberFormatInfo.InvariantInfo));
				char result = c;
				this._charPos += 4;
				return result;
			}
			throw JsonReaderException.Create(this, "Unexpected end while parsing unicode character.");
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
		private void ReadNumberIntoBuffer()
		{
			int num = this._charPos;
			for (;;)
			{
				char c = this._chars[num++];
				if (c <= 'F')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '+':
						case '-':
						case '.':
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
						case 'A':
						case 'B':
						case 'C':
						case 'D':
						case 'E':
						case 'F':
							continue;
						}
						break;
					}
					if (this._charsUsed == num - 1)
					{
						num--;
						this._charPos = num;
						if (this.ReadData(true) == 0)
						{
							return;
						}
					}
				}
				else if (c != 'X')
				{
					switch (c)
					{
					case 'a':
					case 'b':
					case 'c':
					case 'd':
					case 'e':
					case 'f':
						break;
					default:
						if (c != 'x')
						{
							goto Block_6;
						}
						break;
					}
				}
			}
			Block_6:
			this._charPos = num - 1;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000F8D5 File Offset: 0x0000DAD5
		private void ClearRecentString()
		{
			if (this._buffer != null)
			{
				this._buffer.Position = 0;
			}
			this._stringReference = default(StringReference);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		private bool ParsePostValue()
		{
			char c;
			for (;;)
			{
				c = this._chars[this._charPos];
				char c2 = c;
				if (c2 <= ')')
				{
					if (c2 <= '\r')
					{
						if (c2 != '\0')
						{
							switch (c2)
							{
							case '\t':
								break;
							case '\n':
								this.ProcessLineFeed();
								continue;
							case '\v':
							case '\f':
								goto IL_145;
							case '\r':
								this.ProcessCarriageReturn(false);
								continue;
							default:
								goto IL_145;
							}
						}
						else
						{
							if (this._charsUsed != this._charPos)
							{
								this._charPos++;
								continue;
							}
							if (this.ReadData(false) == 0)
							{
								break;
							}
							continue;
						}
					}
					else if (c2 != ' ')
					{
						if (c2 != ')')
						{
							goto IL_145;
						}
						goto IL_E5;
					}
					this._charPos++;
					continue;
				}
				if (c2 <= '/')
				{
					if (c2 == ',')
					{
						goto IL_105;
					}
					if (c2 == '/')
					{
						goto IL_FD;
					}
				}
				else
				{
					if (c2 == ']')
					{
						goto IL_CD;
					}
					if (c2 == '}')
					{
						goto IL_B5;
					}
				}
				IL_145:
				if (!char.IsWhiteSpace(c))
				{
					goto IL_160;
				}
				this._charPos++;
			}
			this._currentState = JsonReader.State.Finished;
			return false;
			IL_B5:
			this._charPos++;
			base.SetToken(JsonToken.EndObject);
			return true;
			IL_CD:
			this._charPos++;
			base.SetToken(JsonToken.EndArray);
			return true;
			IL_E5:
			this._charPos++;
			base.SetToken(JsonToken.EndConstructor);
			return true;
			IL_FD:
			this.ParseComment();
			return true;
			IL_105:
			this._charPos++;
			base.SetStateBasedOnCurrent();
			return false;
			IL_160:
			throw JsonReaderException.Create(this, "After parsing a value an unexpected character was encountered: {0}.".FormatWith(CultureInfo.InvariantCulture, c));
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000FA80 File Offset: 0x0000DC80
		private bool ParseObject()
		{
			for (;;)
			{
				char c = this._chars[this._charPos];
				char c2 = c;
				if (c2 <= '\r')
				{
					if (c2 != '\0')
					{
						switch (c2)
						{
						case '\t':
							break;
						case '\n':
							this.ProcessLineFeed();
							continue;
						case '\v':
						case '\f':
							goto IL_BF;
						case '\r':
							this.ProcessCarriageReturn(false);
							continue;
						default:
							goto IL_BF;
						}
					}
					else
					{
						if (this._charsUsed != this._charPos)
						{
							this._charPos++;
							continue;
						}
						if (this.ReadData(false) == 0)
						{
							break;
						}
						continue;
					}
				}
				else if (c2 != ' ')
				{
					if (c2 == '/')
					{
						goto IL_8D;
					}
					if (c2 != '}')
					{
						goto IL_BF;
					}
					goto IL_75;
				}
				this._charPos++;
				continue;
				IL_BF:
				if (!char.IsWhiteSpace(c))
				{
					goto IL_DA;
				}
				this._charPos++;
			}
			return false;
			IL_75:
			base.SetToken(JsonToken.EndObject);
			this._charPos++;
			return true;
			IL_8D:
			this.ParseComment();
			return true;
			IL_DA:
			return this.ParseProperty();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000FB70 File Offset: 0x0000DD70
		private bool ParseProperty()
		{
			char c = this._chars[this._charPos];
			char c2;
			if (c == '"' || c == '\'')
			{
				this._charPos++;
				c2 = c;
				this.ShiftBufferIfNeeded();
				this.ReadStringIntoBuffer(c2);
			}
			else
			{
				if (!this.ValidIdentifierChar(c))
				{
					throw JsonReaderException.Create(this, "Invalid property identifier character: {0}.".FormatWith(CultureInfo.InvariantCulture, this._chars[this._charPos]));
				}
				c2 = '\0';
				this.ShiftBufferIfNeeded();
				this.ParseUnquotedProperty();
			}
			string value = this._stringReference.ToString();
			this.EatWhitespace(false);
			if (this._chars[this._charPos] != ':')
			{
				throw JsonReaderException.Create(this, "Invalid character after parsing property name. Expected ':' but got: {0}.".FormatWith(CultureInfo.InvariantCulture, this._chars[this._charPos]));
			}
			this._charPos++;
			base.SetToken(JsonToken.PropertyName, value);
			this.QuoteChar = c2;
			this.ClearRecentString();
			return true;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000FC6C File Offset: 0x0000DE6C
		private bool ValidIdentifierChar(char value)
		{
			return char.IsLetterOrDigit(value) || value == '_' || value == '$';
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000FC84 File Offset: 0x0000DE84
		private void ParseUnquotedProperty()
		{
			int charPos = this._charPos;
			char c2;
			for (;;)
			{
				char c = this._chars[this._charPos];
				if (c == '\0')
				{
					if (this._charsUsed != this._charPos)
					{
						goto IL_3C;
					}
					if (this.ReadData(true) == 0)
					{
						break;
					}
				}
				else
				{
					c2 = this._chars[this._charPos];
					if (!this.ValidIdentifierChar(c2))
					{
						goto IL_7E;
					}
					this._charPos++;
				}
			}
			throw JsonReaderException.Create(this, "Unexpected end while parsing unquoted property name.");
			IL_3C:
			this._stringReference = new StringReference(this._chars, charPos, this._charPos - charPos);
			return;
			IL_7E:
			if (char.IsWhiteSpace(c2) || c2 == ':')
			{
				this._stringReference = new StringReference(this._chars, charPos, this._charPos - charPos);
				return;
			}
			throw JsonReaderException.Create(this, "Invalid JavaScript property identifier character: {0}.".FormatWith(CultureInfo.InvariantCulture, c2));
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000FD54 File Offset: 0x0000DF54
		private bool ParseValue()
		{
			char c;
			for (;;)
			{
				c = this._chars[this._charPos];
				char c2 = c;
				if (c2 <= 'I')
				{
					if (c2 <= '\r')
					{
						if (c2 != '\0')
						{
							switch (c2)
							{
							case '\t':
								break;
							case '\n':
								this.ProcessLineFeed();
								continue;
							case '\v':
							case '\f':
								goto IL_272;
							case '\r':
								this.ProcessCarriageReturn(false);
								continue;
							default:
								goto IL_272;
							}
						}
						else
						{
							if (this._charsUsed != this._charPos)
							{
								this._charPos++;
								continue;
							}
							if (this.ReadData(false) == 0)
							{
								break;
							}
							continue;
						}
					}
					else
					{
						switch (c2)
						{
						case ' ':
							break;
						case '!':
							goto IL_272;
						case '"':
							goto IL_110;
						default:
							switch (c2)
							{
							case '\'':
								goto IL_110;
							case '(':
							case '*':
							case '+':
							case '.':
								goto IL_272;
							case ')':
								goto IL_230;
							case ',':
								goto IL_226;
							case '-':
								goto IL_1A3;
							case '/':
								goto IL_1D0;
							default:
								if (c2 != 'I')
								{
									goto IL_272;
								}
								goto IL_19B;
							}
							break;
						}
					}
					this._charPos++;
					continue;
				}
				if (c2 <= 'f')
				{
					if (c2 == 'N')
					{
						goto IL_193;
					}
					switch (c2)
					{
					case '[':
						goto IL_1F7;
					case '\\':
						break;
					case ']':
						goto IL_20E;
					default:
						if (c2 == 'f')
						{
							goto IL_121;
						}
						break;
					}
				}
				else
				{
					if (c2 == 'n')
					{
						goto IL_129;
					}
					switch (c2)
					{
					case 't':
						goto IL_119;
					case 'u':
						goto IL_1D8;
					default:
						if (c2 == '{')
						{
							goto IL_1E0;
						}
						break;
					}
				}
				IL_272:
				if (!char.IsWhiteSpace(c))
				{
					goto IL_28D;
				}
				this._charPos++;
			}
			return false;
			IL_110:
			this.ParseString(c);
			return true;
			IL_119:
			this.ParseTrue();
			return true;
			IL_121:
			this.ParseFalse();
			return true;
			IL_129:
			if (this.EnsureChars(1, true))
			{
				char c3 = this._chars[this._charPos + 1];
				if (c3 == 'u')
				{
					this.ParseNull();
				}
				else
				{
					if (c3 != 'e')
					{
						throw JsonReaderException.Create(this, "Unexpected character encountered while parsing value: {0}.".FormatWith(CultureInfo.InvariantCulture, this._chars[this._charPos]));
					}
					this.ParseConstructor();
				}
				return true;
			}
			throw JsonReaderException.Create(this, "Unexpected end.");
			IL_193:
			this.ParseNumberNaN();
			return true;
			IL_19B:
			this.ParseNumberPositiveInfinity();
			return true;
			IL_1A3:
			if (this.EnsureChars(1, true) && this._chars[this._charPos + 1] == 'I')
			{
				this.ParseNumberNegativeInfinity();
			}
			else
			{
				this.ParseNumber();
			}
			return true;
			IL_1D0:
			this.ParseComment();
			return true;
			IL_1D8:
			this.ParseUndefined();
			return true;
			IL_1E0:
			this._charPos++;
			base.SetToken(JsonToken.StartObject);
			return true;
			IL_1F7:
			this._charPos++;
			base.SetToken(JsonToken.StartArray);
			return true;
			IL_20E:
			this._charPos++;
			base.SetToken(JsonToken.EndArray);
			return true;
			IL_226:
			base.SetToken(JsonToken.Undefined);
			return true;
			IL_230:
			this._charPos++;
			base.SetToken(JsonToken.EndConstructor);
			return true;
			IL_28D:
			if (char.IsNumber(c) || c == '-' || c == '.')
			{
				this.ParseNumber();
				return true;
			}
			throw JsonReaderException.Create(this, "Unexpected character encountered while parsing value: {0}.".FormatWith(CultureInfo.InvariantCulture, c));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00010023 File Offset: 0x0000E223
		private void ProcessLineFeed()
		{
			this._charPos++;
			this.OnNewLine(this._charPos);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00010040 File Offset: 0x0000E240
		private void ProcessCarriageReturn(bool append)
		{
			this._charPos++;
			if (this.EnsureChars(1, append) && this._chars[this._charPos] == '\n')
			{
				this._charPos++;
			}
			this.OnNewLine(this._charPos);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00010090 File Offset: 0x0000E290
		private bool EatWhitespace(bool oneOrMore)
		{
			bool flag = false;
			bool flag2 = false;
			while (!flag)
			{
				char c = this._chars[this._charPos];
				char c2 = c;
				if (c2 != '\0')
				{
					if (c2 != '\n')
					{
						if (c2 != '\r')
						{
							if (c == ' ' || char.IsWhiteSpace(c))
							{
								flag2 = true;
								this._charPos++;
							}
							else
							{
								flag = true;
							}
						}
						else
						{
							this.ProcessCarriageReturn(false);
						}
					}
					else
					{
						this.ProcessLineFeed();
					}
				}
				else if (this._charsUsed == this._charPos)
				{
					if (this.ReadData(false) == 0)
					{
						flag = true;
					}
				}
				else
				{
					this._charPos++;
				}
			}
			return !oneOrMore || flag2;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001012C File Offset: 0x0000E32C
		private void ParseConstructor()
		{
			if (this.MatchValueWithTrailingSeperator("new"))
			{
				this.EatWhitespace(false);
				int charPos = this._charPos;
				char c;
				for (;;)
				{
					c = this._chars[this._charPos];
					if (c == '\0')
					{
						if (this._charsUsed != this._charPos)
						{
							goto IL_53;
						}
						if (this.ReadData(true) == 0)
						{
							break;
						}
					}
					else
					{
						if (!char.IsLetterOrDigit(c))
						{
							goto IL_85;
						}
						this._charPos++;
					}
				}
				throw JsonReaderException.Create(this, "Unexpected end while parsing constructor.");
				IL_53:
				int charPos2 = this._charPos;
				this._charPos++;
				goto IL_F7;
				IL_85:
				if (c == '\r')
				{
					charPos2 = this._charPos;
					this.ProcessCarriageReturn(true);
				}
				else if (c == '\n')
				{
					charPos2 = this._charPos;
					this.ProcessLineFeed();
				}
				else if (char.IsWhiteSpace(c))
				{
					charPos2 = this._charPos;
					this._charPos++;
				}
				else
				{
					if (c != '(')
					{
						throw JsonReaderException.Create(this, "Unexpected character while parsing constructor: {0}.".FormatWith(CultureInfo.InvariantCulture, c));
					}
					charPos2 = this._charPos;
				}
				IL_F7:
				this._stringReference = new StringReference(this._chars, charPos, charPos2 - charPos);
				string value = this._stringReference.ToString();
				this.EatWhitespace(false);
				if (this._chars[this._charPos] != '(')
				{
					throw JsonReaderException.Create(this, "Unexpected character while parsing constructor: {0}.".FormatWith(CultureInfo.InvariantCulture, this._chars[this._charPos]));
				}
				this._charPos++;
				this.ClearRecentString();
				base.SetToken(JsonToken.StartConstructor, value);
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000102B4 File Offset: 0x0000E4B4
		private void ParseNumber()
		{
			this.ShiftBufferIfNeeded();
			char c = this._chars[this._charPos];
			int charPos = this._charPos;
			this.ReadNumberIntoBuffer();
			this._stringReference = new StringReference(this._chars, charPos, this._charPos - charPos);
			bool flag = char.IsDigit(c) && this._stringReference.Length == 1;
			bool flag2 = c == '0' && this._stringReference.Length > 1 && this._stringReference.Chars[this._stringReference.StartIndex + 1] != '.' && this._stringReference.Chars[this._stringReference.StartIndex + 1] != 'e' && this._stringReference.Chars[this._stringReference.StartIndex + 1] != 'E';
			object value;
			JsonToken newToken;
			if (this._readType == ReadType.ReadAsInt32)
			{
				if (flag)
				{
					value = (int)(c - '0');
				}
				else if (flag2)
				{
					string text = this._stringReference.ToString();
					int num = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt32(text, 16) : Convert.ToInt32(text, 8);
					value = num;
				}
				else
				{
					string value2 = this._stringReference.ToString();
					value = Convert.ToInt32(value2, CultureInfo.InvariantCulture);
				}
				newToken = JsonToken.Integer;
			}
			else if (this._readType == ReadType.ReadAsDecimal)
			{
				if (flag)
				{
					value = c - 48m;
				}
				else if (flag2)
				{
					string text2 = this._stringReference.ToString();
					long value3 = text2.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text2, 16) : Convert.ToInt64(text2, 8);
					value = Convert.ToDecimal(value3);
				}
				else
				{
					string s = this._stringReference.ToString();
					value = decimal.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.InvariantCulture);
				}
				newToken = JsonToken.Float;
			}
			else if (flag)
			{
				value = (long)((ulong)c - 48UL);
				newToken = JsonToken.Integer;
			}
			else if (flag2)
			{
				string text3 = this._stringReference.ToString();
				value = (text3.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text3, 16) : Convert.ToInt64(text3, 8));
				newToken = JsonToken.Integer;
			}
			else
			{
				string text4 = this._stringReference.ToString();
				if (text4.IndexOf('.') != -1 || text4.IndexOf('E') != -1 || text4.IndexOf('e') != -1)
				{
					value = Convert.ToDouble(text4, CultureInfo.InvariantCulture);
					newToken = JsonToken.Float;
				}
				else
				{
					try
					{
						value = Convert.ToInt64(text4, CultureInfo.InvariantCulture);
					}
					catch (OverflowException ex)
					{
						throw JsonReaderException.Create(this, "JSON integer {0} is too large or small for an Int64.".FormatWith(CultureInfo.InvariantCulture, text4), ex);
					}
					newToken = JsonToken.Integer;
				}
			}
			this.ClearRecentString();
			base.SetToken(newToken, value);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000105B4 File Offset: 0x0000E7B4
		private void ParseComment()
		{
			this._charPos++;
			if (!this.EnsureChars(1, false) || this._chars[this._charPos] != '*')
			{
				throw JsonReaderException.Create(this, "Error parsing comment. Expected: *, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._chars[this._charPos]));
			}
			this._charPos++;
			int charPos = this._charPos;
			bool flag = false;
			while (!flag)
			{
				char c = this._chars[this._charPos];
				if (c <= '\n')
				{
					if (c != '\0')
					{
						if (c == '\n')
						{
							this.ProcessLineFeed();
							continue;
						}
					}
					else
					{
						if (this._charsUsed != this._charPos)
						{
							this._charPos++;
							continue;
						}
						if (this.ReadData(true) == 0)
						{
							throw JsonReaderException.Create(this, "Unexpected end while parsing comment.");
						}
						continue;
					}
				}
				else
				{
					if (c == '\r')
					{
						this.ProcessCarriageReturn(true);
						continue;
					}
					if (c == '*')
					{
						this._charPos++;
						if (this.EnsureChars(0, true) && this._chars[this._charPos] == '/')
						{
							this._stringReference = new StringReference(this._chars, charPos, this._charPos - charPos - 1);
							this._charPos++;
							flag = true;
							continue;
						}
						continue;
					}
				}
				this._charPos++;
			}
			base.SetToken(JsonToken.Comment, this._stringReference.ToString());
			this.ClearRecentString();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00010734 File Offset: 0x0000E934
		private bool MatchValue(string value)
		{
			if (!this.EnsureChars(value.Length - 1, true))
			{
				return false;
			}
			for (int i = 0; i < value.Length; i++)
			{
				if (this._chars[this._charPos + i] != value[i])
				{
					return false;
				}
			}
			this._charPos += value.Length;
			return true;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00010794 File Offset: 0x0000E994
		private bool MatchValueWithTrailingSeperator(string value)
		{
			return this.MatchValue(value) && (!this.EnsureChars(0, false) || this.IsSeperator(this._chars[this._charPos]) || this._chars[this._charPos] == '\0');
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000107E4 File Offset: 0x0000E9E4
		private bool IsSeperator(char c)
		{
			if (c <= ')')
			{
				switch (c)
				{
				case '\t':
				case '\n':
				case '\r':
					break;
				case '\v':
				case '\f':
					goto IL_85;
				default:
					if (c != ' ')
					{
						if (c != ')')
						{
							goto IL_85;
						}
						if (base.CurrentState == JsonReader.State.Constructor || base.CurrentState == JsonReader.State.ConstructorStart)
						{
							return true;
						}
						return false;
					}
					break;
				}
				return true;
			}
			if (c <= '/')
			{
				if (c != ',')
				{
					if (c != '/')
					{
						goto IL_85;
					}
					return this.EnsureChars(1, false) && this._chars[this._charPos + 1] == '*';
				}
			}
			else if (c != ']' && c != '}')
			{
				goto IL_85;
			}
			return true;
			IL_85:
			if (char.IsWhiteSpace(c))
			{
				return true;
			}
			return false;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00010881 File Offset: 0x0000EA81
		private void ParseTrue()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.True))
			{
				base.SetToken(JsonToken.Boolean, true);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing boolean value.");
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000108AA File Offset: 0x0000EAAA
		private void ParseNull()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.Null))
			{
				base.SetToken(JsonToken.Null);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing null value.");
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000108CD File Offset: 0x0000EACD
		private void ParseUndefined()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.Undefined))
			{
				base.SetToken(JsonToken.Undefined);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing undefined value.");
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000108F0 File Offset: 0x0000EAF0
		private void ParseFalse()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.False))
			{
				base.SetToken(JsonToken.Boolean, false);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing boolean value.");
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00010919 File Offset: 0x0000EB19
		private void ParseNumberNegativeInfinity()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.NegativeInfinity))
			{
				base.SetToken(JsonToken.Float, double.NegativeInfinity);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing negative infinity value.");
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00010949 File Offset: 0x0000EB49
		private void ParseNumberPositiveInfinity()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.PositiveInfinity))
			{
				base.SetToken(JsonToken.Float, double.PositiveInfinity);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing positive infinity value.");
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00010979 File Offset: 0x0000EB79
		private void ParseNumberNaN()
		{
			if (this.MatchValueWithTrailingSeperator(JsonConvert.NaN))
			{
				base.SetToken(JsonToken.Float, double.NaN);
				return;
			}
			throw JsonReaderException.Create(this, "Error parsing NaN value.");
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000109A9 File Offset: 0x0000EBA9
		public override void Close()
		{
			base.Close();
			if (base.CloseInput && this._reader != null)
			{
				this._reader.Close();
			}
			if (this._buffer != null)
			{
				this._buffer.Clear();
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000109DF File Offset: 0x0000EBDF
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000109E2 File Offset: 0x0000EBE2
		public int LineNumber
		{
			get
			{
				if (base.CurrentState == JsonReader.State.Start && this.LinePosition == 0)
				{
					return 0;
				}
				return this._lineNumber;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000109FC File Offset: 0x0000EBFC
		public int LinePosition
		{
			get
			{
				return this._charPos - this._lineStartPos;
			}
		}

		// Token: 0x0400015B RID: 347
		private const char UnicodeReplacementChar = '�';

		// Token: 0x0400015C RID: 348
		private readonly TextReader _reader;

		// Token: 0x0400015D RID: 349
		private char[] _chars;

		// Token: 0x0400015E RID: 350
		private int _charsUsed;

		// Token: 0x0400015F RID: 351
		private int _charPos;

		// Token: 0x04000160 RID: 352
		private int _lineStartPos;

		// Token: 0x04000161 RID: 353
		private int _lineNumber;

		// Token: 0x04000162 RID: 354
		private bool _isEndOfFile;

		// Token: 0x04000163 RID: 355
		private StringBuffer _buffer;

		// Token: 0x04000164 RID: 356
		private StringReference _stringReference;
	}
}
