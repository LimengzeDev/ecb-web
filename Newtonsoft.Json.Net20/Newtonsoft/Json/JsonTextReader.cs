using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200002D RID: 45
	public class JsonTextReader : JsonReader, IJsonLineInfo
	{
		// Token: 0x060001FD RID: 509 RVA: 0x00009904 File Offset: 0x00007B04
		public JsonTextReader(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._reader = reader;
			this._buffer = new StringBuffer(4096);
			this._currentLineNumber = 1;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000993C File Offset: 0x00007B3C
		private void ParseString(char quote)
		{
			this.ReadStringIntoBuffer(quote);
			string text = this._buffer.ToString();
			this._buffer.Position = 0;
			if (text.StartsWith("/Date(", StringComparison.Ordinal) && text.EndsWith(")/", StringComparison.Ordinal))
			{
				this.ParseDate(text);
				return;
			}
			this.SetToken(JsonToken.String, text);
			this.QuoteChar = quote;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000099A8 File Offset: 0x00007BA8
		private void ReadStringIntoBuffer(char quote)
		{
			char c;
			for (;;)
			{
				c = this.MoveNext();
				char c2 = c;
				if (c2 <= '"')
				{
					if (c2 != '\0')
					{
						if (c2 != '"')
						{
							goto IL_311;
						}
					}
					else
					{
						if (this._end)
						{
							break;
						}
						this._buffer.Append('\0');
						continue;
					}
				}
				else if (c2 != '\'')
				{
					if (c2 != '\\')
					{
						goto IL_311;
					}
					if ((c = this.MoveNext()) == '\0' && this._end)
					{
						goto IL_2AE;
					}
					char c3 = c;
					if (c3 <= '\\')
					{
						if (c3 <= '\'')
						{
							if (c3 != '"' && c3 != '\'')
							{
								goto Block_10;
							}
						}
						else if (c3 != '/')
						{
							if (c3 != '\\')
							{
								goto Block_12;
							}
							this._buffer.Append('\\');
							continue;
						}
						this._buffer.Append(c);
						continue;
					}
					if (c3 <= 'f')
					{
						if (c3 == 'b')
						{
							this._buffer.Append('\b');
							continue;
						}
						if (c3 != 'f')
						{
							goto Block_15;
						}
						this._buffer.Append('\f');
						continue;
					}
					else
					{
						if (c3 != 'n')
						{
							switch (c3)
							{
							case 'r':
								this._buffer.Append('\r');
								continue;
							case 't':
								this._buffer.Append('\t');
								continue;
							case 'u':
							{
								char[] array = new char[4];
								for (int i = 0; i < array.Length; i++)
								{
									if ((c = this.MoveNext()) == '\0' && this._end)
									{
										goto IL_1E1;
									}
									array[i] = c;
								}
								char value = Convert.ToChar(int.Parse(new string(array), NumberStyles.HexNumber, NumberFormatInfo.InvariantInfo));
								this._buffer.Append(value);
								continue;
							}
							}
							goto Block_17;
						}
						this._buffer.Append('\n');
						continue;
					}
				}
				if (c == quote)
				{
					return;
				}
				this._buffer.Append(c);
				continue;
				IL_311:
				this._buffer.Append(c);
			}
			throw this.CreateJsonReaderException("Unterminated string. Expected delimiter: {0}. Line {1}, position {2}.", new object[]
			{
				quote,
				this._currentLineNumber,
				this._currentLinePosition
			});
			Block_10:
			Block_12:
			Block_15:
			Block_17:
			goto IL_25A;
			IL_1E1:
			throw this.CreateJsonReaderException("Unexpected end while parsing unicode character. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
			IL_25A:
			throw this.CreateJsonReaderException("Bad JSON escape sequence: {0}. Line {1}, position {2}.", new object[]
			{
				"\\" + c,
				this._currentLineNumber,
				this._currentLinePosition
			});
			IL_2AE:
			throw this.CreateJsonReaderException("Unterminated string. Expected delimiter: {0}. Line {1}, position {2}.", new object[]
			{
				quote,
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00009CDC File Offset: 0x00007EDC
		private JsonReaderException CreateJsonReaderException(string format, params object[] args)
		{
			string message = format.FormatWith(CultureInfo.InvariantCulture, args);
			return new JsonReaderException(message, null, this._currentLineNumber, this._currentLinePosition);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00009D10 File Offset: 0x00007F10
		private void ParseDate(string text)
		{
			string text2 = text.Substring(6, text.Length - 8);
			DateTimeKind dateTimeKind = DateTimeKind.Utc;
			int num = text2.IndexOf('+', 1);
			if (num == -1)
			{
				num = text2.IndexOf('-', 1);
			}
			if (num != -1)
			{
				dateTimeKind = DateTimeKind.Local;
				text2 = text2.Substring(0, num);
			}
			long javaScriptTicks = long.Parse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture);
			DateTime dateTime = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
			DateTime dateTime2;
			switch (dateTimeKind)
			{
			case DateTimeKind.Unspecified:
				dateTime2 = DateTime.SpecifyKind(dateTime.ToLocalTime(), DateTimeKind.Unspecified);
				goto IL_95;
			case DateTimeKind.Local:
				dateTime2 = dateTime.ToLocalTime();
				goto IL_95;
			}
			dateTime2 = dateTime;
			IL_95:
			this.SetToken(JsonToken.Date, dateTime2);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00009DC8 File Offset: 0x00007FC8
		private char MoveNext()
		{
			int num = this._reader.Read();
			int num2 = num;
			if (num2 != -1)
			{
				if (num2 != 10)
				{
					if (num2 != 13)
					{
						this._currentLinePosition++;
					}
					else
					{
						if (this._reader.Peek() == 10)
						{
							this._reader.Read();
						}
						this._currentLineNumber++;
						this._currentLinePosition = 0;
					}
				}
				else
				{
					this._currentLineNumber++;
					this._currentLinePosition = 0;
				}
				return (char)num;
			}
			this._end = true;
			return '\0';
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00009E70 File Offset: 0x00008070
		private bool HasNext()
		{
			return this._reader.Peek() != -1;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00009E84 File Offset: 0x00008084
		private int PeekNext()
		{
			return this._reader.Peek();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00009E94 File Offset: 0x00008094
		public override bool Read()
		{
			char c;
			for (;;)
			{
				char? lastChar = this._lastChar;
				int? num = (lastChar != null) ? new int?((int)lastChar.GetValueOrDefault()) : null;
				if (num != null)
				{
					c = this._lastChar.Value;
					this._lastChar = null;
				}
				else
				{
					c = this.MoveNext();
				}
				if (c == '\0' && this._end)
				{
					break;
				}
				switch (base.CurrentState)
				{
				case JsonReader.State.Start:
				case JsonReader.State.Property:
				case JsonReader.State.ArrayStart:
				case JsonReader.State.Array:
				case JsonReader.State.ConstructorStart:
				case JsonReader.State.Constructor:
					goto IL_B5;
				case JsonReader.State.Complete:
				case JsonReader.State.Closed:
				case JsonReader.State.Error:
					continue;
				case JsonReader.State.ObjectStart:
				case JsonReader.State.Object:
					goto IL_BD;
				case JsonReader.State.PostValue:
					if (this.ParsePostValue(c))
					{
						return true;
					}
					continue;
				}
				goto Block_4;
			}
			return false;
			Block_4:
			throw this.CreateJsonReaderException("Unexpected state: {0}. Line {1}, position {2}.", new object[]
			{
				base.CurrentState,
				this._currentLineNumber,
				this._currentLinePosition
			});
			IL_B5:
			return this.ParseValue(c);
			IL_BD:
			return this.ParseObject(c);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00009FC8 File Offset: 0x000081C8
		public override byte[] ReadAsBytes()
		{
			char c;
			for (;;)
			{
				char? lastChar = this._lastChar;
				int? num = (lastChar != null) ? new int?((int)lastChar.GetValueOrDefault()) : null;
				if (num != null)
				{
					c = this._lastChar.Value;
					this._lastChar = null;
				}
				else
				{
					c = this.MoveNext();
				}
				if (c == '\0' && this._end)
				{
					break;
				}
				switch (base.CurrentState)
				{
				case JsonReader.State.Start:
				case JsonReader.State.Property:
				case JsonReader.State.ArrayStart:
				case JsonReader.State.Array:
				case JsonReader.State.PostValue:
				case JsonReader.State.ConstructorStart:
				case JsonReader.State.Constructor:
					for (;;)
					{
						char c2 = c;
						if (c2 <= '"')
						{
							switch (c2)
							{
							case '\t':
							case '\n':
							case '\r':
								break;
							case '\v':
							case '\f':
								goto IL_1A1;
							default:
								switch (c2)
								{
								case ' ':
									break;
								case '!':
									goto IL_1A1;
								case '"':
									goto IL_150;
								default:
									goto IL_1A1;
								}
								break;
							}
						}
						else
						{
							if (c2 == '\'')
							{
								goto IL_150;
							}
							if (c2 != ',')
							{
								if (c2 != 'n')
								{
									goto IL_1A1;
								}
								goto IL_18E;
							}
							else
							{
								base.SetStateBasedOnCurrent();
							}
						}
						IL_1F6:
						if ((c = this.MoveNext()) == '\0' && this._end)
						{
							break;
						}
						continue;
						IL_1A1:
						if (!char.IsWhiteSpace(c))
						{
							goto Block_11;
						}
						goto IL_1F6;
					}
					continue;
				}
				goto Block_4;
			}
			throw this.CreateJsonReaderException("Unexpected end when reading bytes: Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
			Block_4:
			goto IL_213;
			IL_150:
			this.ReadStringIntoBuffer(c);
			byte[] array = Convert.FromBase64CharArray(this._buffer.GetInternalBuffer(), 0, this._buffer.Position);
			this._buffer.Position = 0;
			this.SetToken(JsonToken.Bytes, array);
			return array;
			IL_18E:
			this.ParseNull();
			return null;
			Block_11:
			throw this.CreateJsonReaderException("Unexpected character encountered while parsing value: {0}. Line {1}, position {2}.", new object[]
			{
				c,
				this._currentLineNumber,
				this._currentLinePosition
			});
			IL_213:
			throw this.CreateJsonReaderException("Unexpected state: {0}. Line {1}, position {2}.", new object[]
			{
				base.CurrentState,
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000A23C File Offset: 0x0000843C
		private bool ParsePostValue(char currentChar)
		{
			for (;;)
			{
				char c = currentChar;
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
						goto IL_97;
					default:
						if (c != ' ')
						{
							if (c != ')')
							{
								goto IL_97;
							}
							goto IL_7D;
						}
						break;
					}
				}
				else if (c <= '/')
				{
					if (c == ',')
					{
						goto IL_8F;
					}
					if (c != '/')
					{
						goto IL_97;
					}
					goto IL_87;
				}
				else
				{
					if (c == ']')
					{
						goto IL_73;
					}
					if (c == '}')
					{
						break;
					}
					goto IL_97;
				}
				IL_E7:
				if ((currentChar = this.MoveNext()) == '\0' && this._end)
				{
					return false;
				}
				continue;
				IL_97:
				if (!char.IsWhiteSpace(currentChar))
				{
					goto Block_9;
				}
				goto IL_E7;
			}
			base.SetToken(JsonToken.EndObject);
			return true;
			IL_73:
			base.SetToken(JsonToken.EndArray);
			return true;
			IL_7D:
			base.SetToken(JsonToken.EndConstructor);
			return true;
			IL_87:
			this.ParseComment();
			return true;
			IL_8F:
			base.SetStateBasedOnCurrent();
			return false;
			Block_9:
			throw this.CreateJsonReaderException("After parsing a value an unexpected character was encoutered: {0}. Line {1}, position {2}.", new object[]
			{
				currentChar,
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A350 File Offset: 0x00008550
		private bool ParseObject(char currentChar)
		{
			for (;;)
			{
				char c = currentChar;
				if (c <= ' ')
				{
					switch (c)
					{
					case '\t':
					case '\n':
					case '\r':
						break;
					case '\v':
					case '\f':
						goto IL_56;
					default:
						if (c != ' ')
						{
							goto IL_56;
						}
						break;
					}
				}
				else
				{
					if (c == '/')
					{
						goto IL_4E;
					}
					if (c == '}')
					{
						break;
					}
					goto IL_56;
				}
				IL_69:
				if ((currentChar = this.MoveNext()) == '\0' && this._end)
				{
					return false;
				}
				continue;
				IL_56:
				if (!char.IsWhiteSpace(currentChar))
				{
					goto Block_5;
				}
				goto IL_69;
			}
			base.SetToken(JsonToken.EndObject);
			return true;
			IL_4E:
			this.ParseComment();
			return true;
			Block_5:
			return this.ParseProperty(currentChar);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A3E0 File Offset: 0x000085E0
		private bool ParseProperty(char firstChar)
		{
			char c = firstChar;
			char c2;
			if (this.ValidIdentifierChar(c))
			{
				c2 = '\0';
				c = this.ParseUnquotedProperty(c);
			}
			else
			{
				if (c != '"' && c != '\'')
				{
					throw this.CreateJsonReaderException("Invalid property identifier character: {0}. Line {1}, position {2}.", new object[]
					{
						c,
						this._currentLineNumber,
						this._currentLinePosition
					});
				}
				c2 = c;
				this.ReadStringIntoBuffer(c2);
				c = this.MoveNext();
			}
			if (c != ':')
			{
				c = this.MoveNext();
				this.EatWhitespace(c, false, out c);
				if (c != ':')
				{
					throw this.CreateJsonReaderException("Invalid character after parsing property name. Expected ':' but got: {0}. Line {1}, position {2}.", new object[]
					{
						c,
						this._currentLineNumber,
						this._currentLinePosition
					});
				}
			}
			this.SetToken(JsonToken.PropertyName, this._buffer.ToString());
			this.QuoteChar = c2;
			this._buffer.Position = 0;
			return true;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A508 File Offset: 0x00008708
		private bool ValidIdentifierChar(char value)
		{
			return char.IsLetterOrDigit(value) || value == '_' || value == '$';
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A524 File Offset: 0x00008724
		private char ParseUnquotedProperty(char firstChar)
		{
			this._buffer.Append(firstChar);
			char c;
			while ((c = this.MoveNext()) != '\0' || !this._end)
			{
				if (char.IsWhiteSpace(c) || c == ':')
				{
					return c;
				}
				if (!this.ValidIdentifierChar(c))
				{
					throw this.CreateJsonReaderException("Invalid JavaScript property identifier character: {0}. Line {1}, position {2}.", new object[]
					{
						c,
						this._currentLineNumber,
						this._currentLinePosition
					});
				}
				this._buffer.Append(c);
			}
			throw this.CreateJsonReaderException("Unexpected end when parsing unquoted property name. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A60C File Offset: 0x0000880C
		private bool ParseValue(char currentChar)
		{
			for (;;)
			{
				char c = currentChar;
				if (c <= 'N')
				{
					if (c <= '"')
					{
						switch (c)
						{
						case '\t':
						case '\n':
						case '\r':
							break;
						case '\v':
						case '\f':
							goto IL_234;
						default:
							switch (c)
							{
							case ' ':
								break;
							case '!':
								goto IL_234;
							case '"':
								goto IL_E8;
							default:
								goto IL_234;
							}
							break;
						}
					}
					else
					{
						switch (c)
						{
						case '\'':
							goto IL_E8;
						case '(':
						case '*':
						case '+':
						case '.':
							goto IL_234;
						case ')':
							goto IL_22A;
						case ',':
							goto IL_220;
						case '-':
							goto IL_1C9;
						case '/':
							goto IL_1EA;
						default:
							if (c == 'I')
							{
								goto IL_1C1;
							}
							if (c != 'N')
							{
								goto IL_234;
							}
							goto IL_1B9;
						}
					}
				}
				else if (c <= 'f')
				{
					switch (c)
					{
					case '[':
						goto IL_203;
					case '\\':
						goto IL_234;
					case ']':
						goto IL_216;
					default:
						if (c != 'f')
						{
							goto IL_234;
						}
						goto IL_F9;
					}
				}
				else
				{
					if (c == 'n')
					{
						goto IL_101;
					}
					switch (c)
					{
					case 't':
						goto IL_F1;
					case 'u':
						goto IL_1F2;
					default:
						switch (c)
						{
						case '{':
							goto IL_1FA;
						case '|':
							goto IL_234;
						case '}':
							goto IL_20C;
						default:
							goto IL_234;
						}
						break;
					}
				}
				IL_2AD:
				if ((currentChar = this.MoveNext()) == '\0' && this._end)
				{
					return false;
				}
				continue;
				IL_234:
				if (!char.IsWhiteSpace(currentChar))
				{
					goto Block_17;
				}
				goto IL_2AD;
			}
			IL_E8:
			this.ParseString(currentChar);
			return true;
			IL_F1:
			this.ParseTrue();
			return true;
			IL_F9:
			this.ParseFalse();
			return true;
			IL_101:
			if (this.HasNext())
			{
				char c2 = (char)this.PeekNext();
				if (c2 == 'u')
				{
					this.ParseNull();
				}
				else
				{
					if (c2 != 'e')
					{
						throw this.CreateJsonReaderException("Unexpected character encountered while parsing value: {0}. Line {1}, position {2}.", new object[]
						{
							currentChar,
							this._currentLineNumber,
							this._currentLinePosition
						});
					}
					this.ParseConstructor();
				}
				return true;
			}
			throw this.CreateJsonReaderException("Unexpected end. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
			IL_1B9:
			this.ParseNumberNaN();
			return true;
			IL_1C1:
			this.ParseNumberPositiveInfinity();
			return true;
			IL_1C9:
			if (this.PeekNext() == 73)
			{
				this.ParseNumberNegativeInfinity();
			}
			else
			{
				this.ParseNumber(currentChar);
			}
			return true;
			IL_1EA:
			this.ParseComment();
			return true;
			IL_1F2:
			this.ParseUndefined();
			return true;
			IL_1FA:
			base.SetToken(JsonToken.StartObject);
			return true;
			IL_203:
			base.SetToken(JsonToken.StartArray);
			return true;
			IL_20C:
			base.SetToken(JsonToken.EndObject);
			return true;
			IL_216:
			base.SetToken(JsonToken.EndArray);
			return true;
			IL_220:
			base.SetToken(JsonToken.Undefined);
			return true;
			IL_22A:
			base.SetToken(JsonToken.EndConstructor);
			return true;
			Block_17:
			if (char.IsNumber(currentChar) || currentChar == '-' || currentChar == '.')
			{
				this.ParseNumber(currentChar);
				return true;
			}
			throw this.CreateJsonReaderException("Unexpected character encountered while parsing value: {0}. Line {1}, position {2}.", new object[]
			{
				currentChar,
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A8E4 File Offset: 0x00008AE4
		private bool EatWhitespace(char initialChar, bool oneOrMore, out char finalChar)
		{
			bool flag = false;
			char c = initialChar;
			while (c == ' ' || char.IsWhiteSpace(c))
			{
				flag = true;
				c = this.MoveNext();
			}
			finalChar = c;
			return !oneOrMore || flag;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A920 File Offset: 0x00008B20
		private void ParseConstructor()
		{
			if (this.MatchValue('n', "new", true))
			{
				char c = this.MoveNext();
				if (this.EatWhitespace(c, true, out c))
				{
					while (char.IsLetter(c))
					{
						this._buffer.Append(c);
						c = this.MoveNext();
					}
					this.EatWhitespace(c, false, out c);
					if (c != '(')
					{
						throw this.CreateJsonReaderException("Unexpected character while parsing constructor: {0}. Line {1}, position {2}.", new object[]
						{
							c,
							this._currentLineNumber,
							this._currentLinePosition
						});
					}
					string value = this._buffer.ToString();
					this._buffer.Position = 0;
					this.SetToken(JsonToken.StartConstructor, value);
				}
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		private void ParseNumber(char firstChar)
		{
			char c = firstChar;
			bool flag = firstChar == '0';
			bool flag2 = false;
			do
			{
				if (this.IsSeperator(c))
				{
					flag2 = true;
					this._lastChar = new char?(c);
				}
				else
				{
					this._buffer.Append(c);
				}
			}
			while (!flag2 && ((c = this.MoveNext()) != '\0' || !this._end));
			string text = this._buffer.ToString();
			object value;
			JsonToken newToken;
			if (text.IndexOf(".", StringComparison.OrdinalIgnoreCase) != -1 || text.IndexOf("e", StringComparison.OrdinalIgnoreCase) != -1)
			{
				value = Convert.ToDouble(text, CultureInfo.InvariantCulture);
				newToken = JsonToken.Float;
			}
			else if (flag)
			{
				value = (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text, 16) : Convert.ToInt64(text, 8));
				newToken = JsonToken.Integer;
			}
			else
			{
				value = Convert.ToInt64(text, CultureInfo.InvariantCulture);
				newToken = JsonToken.Integer;
			}
			this._buffer.Position = 0;
			this.SetToken(newToken, value);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000AB04 File Offset: 0x00008D04
		private void ParseComment()
		{
			char c = this.MoveNext();
			if (c == '*')
			{
				while ((c = this.MoveNext()) != '\0' || !this._end)
				{
					if (c == '*')
					{
						if ((c = this.MoveNext()) != '\0' || !this._end)
						{
							if (c == '/')
							{
								IL_B5:
								this.SetToken(JsonToken.Comment, this._buffer.ToString());
								this._buffer.Position = 0;
								return;
							}
							this._buffer.Append('*');
							this._buffer.Append(c);
						}
					}
					else
					{
						this._buffer.Append(c);
					}
				}
				goto IL_B5;
			}
			throw this.CreateJsonReaderException("Error parsing comment. Expected: *. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		private bool MatchValue(char firstChar, string value)
		{
			char c = firstChar;
			int num = 0;
			while (c == value[num])
			{
				num++;
				if (num >= value.Length || ((c = this.MoveNext()) == '\0' && this._end))
				{
					break;
				}
			}
			return num == value.Length;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000AC38 File Offset: 0x00008E38
		private bool MatchValue(char firstChar, string value, bool noTrailingNonSeperatorCharacters)
		{
			bool flag = this.MatchValue(firstChar, value);
			if (!noTrailingNonSeperatorCharacters)
			{
				return flag;
			}
			int num = this.PeekNext();
			char c = (num != -1) ? ((char)num) : '\0';
			return flag && (c == '\0' || this.IsSeperator(c));
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000AC94 File Offset: 0x00008E94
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
					goto IL_A1;
				default:
					if (c != ' ')
					{
						if (c != ')')
						{
							goto IL_A1;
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
						goto IL_A1;
					}
					return this.HasNext() && this.PeekNext() == 42;
				}
			}
			else if (c != ']' && c != '}')
			{
				goto IL_A1;
			}
			return true;
			IL_A1:
			if (char.IsWhiteSpace(c))
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000AD54 File Offset: 0x00008F54
		private void ParseTrue()
		{
			if (this.MatchValue('t', JsonConvert.True, true))
			{
				this.SetToken(JsonToken.Boolean, true);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing boolean value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000ADC0 File Offset: 0x00008FC0
		private void ParseNull()
		{
			if (this.MatchValue('n', JsonConvert.Null, true))
			{
				base.SetToken(JsonToken.Null);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing null value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000AE24 File Offset: 0x00009024
		private void ParseUndefined()
		{
			if (this.MatchValue('u', JsonConvert.Undefined, true))
			{
				base.SetToken(JsonToken.Undefined);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing undefined value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000AE88 File Offset: 0x00009088
		private void ParseFalse()
		{
			if (this.MatchValue('f', JsonConvert.False, true))
			{
				this.SetToken(JsonToken.Boolean, false);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing boolean value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000AEF4 File Offset: 0x000090F4
		private void ParseNumberNegativeInfinity()
		{
			if (this.MatchValue('-', JsonConvert.NegativeInfinity, true))
			{
				this.SetToken(JsonToken.Float, double.NegativeInfinity);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing negative infinity value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000AF68 File Offset: 0x00009168
		private void ParseNumberPositiveInfinity()
		{
			if (this.MatchValue('I', JsonConvert.PositiveInfinity, true))
			{
				this.SetToken(JsonToken.Float, double.PositiveInfinity);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing positive infinity value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000AFDC File Offset: 0x000091DC
		private void ParseNumberNaN()
		{
			if (this.MatchValue('N', JsonConvert.NaN, true))
			{
				this.SetToken(JsonToken.Float, double.NaN);
				return;
			}
			throw this.CreateJsonReaderException("Error parsing NaN value. Line {0}, position {1}.", new object[]
			{
				this._currentLineNumber,
				this._currentLinePosition
			});
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B050 File Offset: 0x00009250
		public override void Close()
		{
			base.Close();
			if (this._reader != null)
			{
				this._reader.Close();
			}
			if (this._buffer != null)
			{
				this._buffer.Clear();
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000B084 File Offset: 0x00009284
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000B088 File Offset: 0x00009288
		public int LineNumber
		{
			get
			{
				if (base.CurrentState == JsonReader.State.Start)
				{
					return 0;
				}
				return this._currentLineNumber;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000B0A0 File Offset: 0x000092A0
		public int LinePosition
		{
			get
			{
				return this._currentLinePosition;
			}
		}

		// Token: 0x04000099 RID: 153
		private const int LineFeedValue = 10;

		// Token: 0x0400009A RID: 154
		private const int CarriageReturnValue = 13;

		// Token: 0x0400009B RID: 155
		private readonly TextReader _reader;

		// Token: 0x0400009C RID: 156
		private readonly StringBuffer _buffer;

		// Token: 0x0400009D RID: 157
		private char? _lastChar;

		// Token: 0x0400009E RID: 158
		private int _currentLinePosition;

		// Token: 0x0400009F RID: 159
		private int _currentLineNumber;

		// Token: 0x040000A0 RID: 160
		private bool _end;
	}
}
