using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B0 RID: 176
	public static class TextFormat
	{
		// Token: 0x06000BAA RID: 2986 RVA: 0x0001C29C File Offset: 0x0001A49C
		public static void Print(IMessage message, TextWriter output)
		{
			TextGenerator generator = new TextGenerator(output, "\n");
			TextFormat.Print(message, generator);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0001C2BC File Offset: 0x0001A4BC
		public static void Print(UnknownFieldSet fields, TextWriter output)
		{
			TextGenerator generator = new TextGenerator(output, "\n");
			TextFormat.PrintUnknownFields(fields, generator);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0001C2DC File Offset: 0x0001A4DC
		public static string PrintToString(IMessage message)
		{
			StringWriter stringWriter = new StringWriter();
			TextFormat.Print(message, stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0001C2FC File Offset: 0x0001A4FC
		public static string PrintToString(UnknownFieldSet fields)
		{
			StringWriter stringWriter = new StringWriter();
			TextFormat.Print(fields, stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0001C31C File Offset: 0x0001A51C
		private static void Print(IMessage message, TextGenerator generator)
		{
			foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in message.AllFields)
			{
				TextFormat.PrintField(keyValuePair.Key, keyValuePair.Value, generator);
			}
			TextFormat.PrintUnknownFields(message.UnknownFields, generator);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0001C384 File Offset: 0x0001A584
		internal static void PrintField(FieldDescriptor field, object value, TextGenerator generator)
		{
			if (field.IsRepeated)
			{
				using (IEnumerator enumerator = ((IEnumerable)value).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object value2 = enumerator.Current;
						TextFormat.PrintSingleField(field, value2, generator);
					}
					return;
				}
			}
			TextFormat.PrintSingleField(field, value, generator);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0001C3EC File Offset: 0x0001A5EC
		private static void PrintSingleField(FieldDescriptor field, object value, TextGenerator generator)
		{
			if (field.IsExtension)
			{
				generator.Print("[");
				if (field.ContainingType.Options.MessageSetWireFormat && field.FieldType == FieldType.Message && field.IsOptional && field.ExtensionScope == field.MessageType)
				{
					generator.Print(field.MessageType.FullName);
				}
				else
				{
					generator.Print(field.FullName);
				}
				generator.Print("]");
			}
			else if (field.FieldType == FieldType.Group)
			{
				generator.Print(field.MessageType.Name);
			}
			else
			{
				generator.Print(field.Name);
			}
			if (field.MappedType == MappedType.Message)
			{
				generator.Print(" {\n");
				generator.Indent();
			}
			else
			{
				generator.Print(": ");
			}
			TextFormat.PrintFieldValue(field, value, generator);
			if (field.MappedType == MappedType.Message)
			{
				generator.Outdent();
				generator.Print("}");
			}
			generator.Print("\n");
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0001C4EC File Offset: 0x0001A6EC
		private static void PrintFieldValue(FieldDescriptor field, object value, TextGenerator generator)
		{
			switch (field.FieldType)
			{
			case FieldType.Double:
				generator.Print(((double)value).ToString("r", CultureInfo.InvariantCulture));
				return;
			case FieldType.Float:
				generator.Print(((float)value).ToString("r", CultureInfo.InvariantCulture));
				return;
			case FieldType.Int64:
			case FieldType.UInt64:
			case FieldType.Int32:
			case FieldType.Fixed64:
			case FieldType.Fixed32:
			case FieldType.UInt32:
			case FieldType.SFixed32:
			case FieldType.SFixed64:
			case FieldType.SInt32:
			case FieldType.SInt64:
				generator.Print(((IConvertible)value).ToString(CultureInfo.InvariantCulture));
				return;
			case FieldType.Bool:
				generator.Print(((bool)value) ? "true" : "false");
				return;
			case FieldType.String:
				generator.Print("\"");
				generator.Print(TextFormat.EscapeText((string)value));
				generator.Print("\"");
				return;
			case FieldType.Group:
			case FieldType.Message:
				if (value is IMessageLite && !(value is IMessage))
				{
					throw new NotSupportedException("Lite messages are not supported.");
				}
				TextFormat.Print((IMessage)value, generator);
				return;
			case FieldType.Bytes:
				generator.Print("\"");
				generator.Print(TextFormat.EscapeBytes((ByteString)value));
				generator.Print("\"");
				return;
			case FieldType.Enum:
				if (value is IEnumLite && !(value is EnumValueDescriptor))
				{
					throw new NotSupportedException("Lite enumerations are not supported.");
				}
				generator.Print(((EnumValueDescriptor)value).Name);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0001C664 File Offset: 0x0001A864
		private static void PrintUnknownFields(UnknownFieldSet unknownFields, TextGenerator generator)
		{
			foreach (KeyValuePair<int, UnknownField> keyValuePair in unknownFields.FieldDictionary)
			{
				string text = keyValuePair.Key.ToString() + ": ";
				UnknownField value = keyValuePair.Value;
				foreach (ulong num in value.VarintList)
				{
					generator.Print(text);
					generator.Print(num.ToString());
					generator.Print("\n");
				}
				foreach (uint num2 in value.Fixed32List)
				{
					generator.Print(text);
					generator.Print(string.Format("0x{0:x8}", num2));
					generator.Print("\n");
				}
				foreach (ulong num3 in value.Fixed64List)
				{
					generator.Print(text);
					generator.Print(string.Format("0x{0:x16}", num3));
					generator.Print("\n");
				}
				foreach (ByteString input in value.LengthDelimitedList)
				{
					generator.Print(keyValuePair.Key.ToString());
					generator.Print(": \"");
					generator.Print(TextFormat.EscapeBytes(input));
					generator.Print("\"\n");
				}
				foreach (UnknownFieldSet unknownFields2 in value.GroupList)
				{
					generator.Print(keyValuePair.Key.ToString());
					generator.Print(" {\n");
					generator.Indent();
					TextFormat.PrintUnknownFields(unknownFields2, generator);
					generator.Outdent();
					generator.Print("}\n");
				}
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001C930 File Offset: 0x0001AB30
		[CLSCompliant(false)]
		public static ulong ParseUInt64(string text)
		{
			return (ulong)TextFormat.ParseInteger(text, false, true);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0001C93A File Offset: 0x0001AB3A
		public static long ParseInt64(string text)
		{
			return TextFormat.ParseInteger(text, true, true);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0001C944 File Offset: 0x0001AB44
		[CLSCompliant(false)]
		public static uint ParseUInt32(string text)
		{
			return (uint)TextFormat.ParseInteger(text, false, false);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0001C94F File Offset: 0x0001AB4F
		public static int ParseInt32(string text)
		{
			return (int)TextFormat.ParseInteger(text, true, false);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0001C95C File Offset: 0x0001AB5C
		public static float ParseFloat(string text)
		{
			switch (text)
			{
			case "-inf":
			case "-infinity":
			case "-inff":
			case "-infinityf":
				return float.NegativeInfinity;
			case "inf":
			case "infinity":
			case "inff":
			case "infinityf":
				return float.PositiveInfinity;
			case "nan":
			case "nanf":
				return float.NaN;
			}
			return float.Parse(text, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0001CA64 File Offset: 0x0001AC64
		public static double ParseDouble(string text)
		{
			if (text != null)
			{
				if (text == "-inf" || text == "-infinity")
				{
					return double.NegativeInfinity;
				}
				if (text == "inf" || text == "infinity")
				{
					return double.PositiveInfinity;
				}
				if (text == "nan")
				{
					return double.NaN;
				}
			}
			return double.Parse(text, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0001CAE4 File Offset: 0x0001ACE4
		private static long ParseInteger(string text, bool isSigned, bool isLong)
		{
			string text2 = text;
			bool flag = false;
			if (text.StartsWith("-"))
			{
				if (!isSigned)
				{
					throw new FormatException("Number must be positive: " + text2);
				}
				flag = true;
				text = text.Substring(1);
			}
			int num = 10;
			if (text.StartsWith("0x"))
			{
				num = 16;
				text = text.Substring(2);
			}
			else if (text.StartsWith("0"))
			{
				num = 8;
			}
			ulong num2;
			try
			{
				num2 = ((num == 10) ? ulong.Parse(text) : Convert.ToUInt64(text, num));
			}
			catch (OverflowException)
			{
				string str = string.Format("{0}-bit {1}signed integer", isLong ? 64 : 32, isSigned ? "" : "un");
				throw new FormatException("Number out of range for " + str + ": " + text2);
			}
			if (flag)
			{
				ulong num3 = isLong ? 9223372036854775808UL : ((ulong)int.MinValue);
				if (num2 > num3)
				{
					string str2 = string.Format("{0}-bit signed integer", isLong ? 64 : 32);
					throw new FormatException("Number out of range for " + str2 + ": " + text2);
				}
				return (long)(-(long)num2);
			}
			else
			{
				ulong num4 = isSigned ? (isLong ? 9223372036854775807UL : 2147483647UL) : (isLong ? ulong.MaxValue : ((ulong)-1));
				if (num2 > num4)
				{
					string str3 = string.Format("{0}-bit {1}signed integer", isLong ? 64 : 32, isSigned ? "" : "un");
					throw new FormatException("Number out of range for " + str3 + ": " + text2);
				}
				return (long)num2;
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0001CC78 File Offset: 0x0001AE78
		private static bool IsOctal(char c)
		{
			return '0' <= c && c <= '7';
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0001CC89 File Offset: 0x0001AE89
		private static bool IsHex(char c)
		{
			return ('0' <= c && c <= '9') || ('a' <= c && c <= 'f') || ('A' <= c && c <= 'F');
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0001CCB0 File Offset: 0x0001AEB0
		private static int ParseDigit(char c)
		{
			if ('0' <= c && c <= '9')
			{
				return (int)(c - '0');
			}
			if ('a' <= c && c <= 'z')
			{
				return (int)(c - 'a' + '\n');
			}
			return (int)(c - 'A' + '\n');
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0001CCDA File Offset: 0x0001AEDA
		public static string UnescapeText(string input)
		{
			return TextFormat.UnescapeBytes(input).ToStringUtf8();
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0001CCE7 File Offset: 0x0001AEE7
		public static string EscapeText(string input)
		{
			return TextFormat.EscapeBytes(ByteString.CopyFromUtf8(input));
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0001CCF4 File Offset: 0x0001AEF4
		public static string EscapeBytes(ByteString input)
		{
			StringBuilder stringBuilder = new StringBuilder(input.Length);
			foreach (byte b in input)
			{
				byte b2 = b;
				if (b2 <= 34)
				{
					switch (b2)
					{
					case 7:
						stringBuilder.Append("\\a");
						continue;
					case 8:
						stringBuilder.Append("\\b");
						continue;
					case 9:
						stringBuilder.Append("\\t");
						continue;
					case 10:
						stringBuilder.Append("\\n");
						continue;
					case 11:
						stringBuilder.Append("\\v");
						continue;
					case 12:
						stringBuilder.Append("\\f");
						continue;
					case 13:
						stringBuilder.Append("\\r");
						continue;
					default:
						if (b2 == 34)
						{
							stringBuilder.Append("\\\"");
							continue;
						}
						break;
					}
				}
				else
				{
					if (b2 == 39)
					{
						stringBuilder.Append("\\'");
						continue;
					}
					if (b2 == 92)
					{
						stringBuilder.Append("\\\\");
						continue;
					}
				}
				if (b >= 32 && b < 128)
				{
					stringBuilder.Append((char)b);
				}
				else
				{
					stringBuilder.Append('\\');
					stringBuilder.Append((char)(48 + (b >> 6 & 3)));
					stringBuilder.Append((char)(48 + (b >> 3 & 7)));
					stringBuilder.Append((char)(48 + (b & 7)));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0001CE90 File Offset: 0x0001B090
		public static ByteString UnescapeBytes(string input)
		{
			byte[] array = new byte[input.Length];
			int count = 0;
			for (int i = 0; i < input.Length; i++)
			{
				char c = input[i];
				if (c > '\u007f' || c < ' ')
				{
					throw new FormatException("Escaped string must only contain ASCII");
				}
				if (c != '\\')
				{
					array[count++] = (byte)c;
				}
				else
				{
					if (i + 1 >= input.Length)
					{
						throw new FormatException("Invalid escape sequence: '\\' at end of string.");
					}
					i++;
					c = input[i];
					if (c < '0' || c > '7')
					{
						char c2 = c;
						if (c2 <= '\\')
						{
							if (c2 == '"')
							{
								array[count++] = 34;
								goto IL_28A;
							}
							if (c2 == '\'')
							{
								array[count++] = 39;
								goto IL_28A;
							}
							if (c2 == '\\')
							{
								array[count++] = 92;
								goto IL_28A;
							}
						}
						else if (c2 <= 'f')
						{
							switch (c2)
							{
							case 'a':
								array[count++] = 7;
								goto IL_28A;
							case 'b':
								array[count++] = 8;
								goto IL_28A;
							default:
								if (c2 == 'f')
								{
									array[count++] = 12;
									goto IL_28A;
								}
								break;
							}
						}
						else
						{
							if (c2 == 'n')
							{
								array[count++] = 10;
								goto IL_28A;
							}
							switch (c2)
							{
							case 'r':
								array[count++] = 13;
								goto IL_28A;
							case 't':
								array[count++] = 9;
								goto IL_28A;
							case 'v':
								array[count++] = 11;
								goto IL_28A;
							case 'x':
								if (i + 1 < input.Length && TextFormat.IsHex(input[i + 1]))
								{
									i++;
									int num = TextFormat.ParseDigit(input[i]);
									if (i + 1 < input.Length && TextFormat.IsHex(input[i + 1]))
									{
										i++;
										num = num * 16 + TextFormat.ParseDigit(input[i]);
									}
									array[count++] = (byte)num;
									goto IL_28A;
								}
								throw new FormatException("Invalid escape sequence: '\\x' with no digits");
							}
						}
						throw new FormatException("Invalid escape sequence: '\\" + c + "'");
					}
					int num2 = TextFormat.ParseDigit(c);
					if (i + 1 < input.Length && TextFormat.IsOctal(input[i + 1]))
					{
						i++;
						num2 = num2 * 8 + TextFormat.ParseDigit(input[i]);
					}
					if (i + 1 < input.Length && TextFormat.IsOctal(input[i + 1]))
					{
						i++;
						num2 = num2 * 8 + TextFormat.ParseDigit(input[i]);
					}
					array[count++] = (byte)num2;
				}
				IL_28A:;
			}
			return ByteString.CopyFrom(array, 0, count);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0001D13F File Offset: 0x0001B33F
		public static void Merge(string text, IBuilder builder)
		{
			TextFormat.Merge(text, ExtensionRegistry.Empty, builder);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0001D14D File Offset: 0x0001B34D
		public static void Merge(TextReader reader, IBuilder builder)
		{
			TextFormat.Merge(reader, ExtensionRegistry.Empty, builder);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0001D15B File Offset: 0x0001B35B
		public static void Merge(TextReader reader, ExtensionRegistry registry, IBuilder builder)
		{
			TextFormat.Merge(reader.ReadToEnd(), registry, builder);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0001D16C File Offset: 0x0001B36C
		public static void Merge(string text, ExtensionRegistry registry, IBuilder builder)
		{
			TextTokenizer textTokenizer = new TextTokenizer(text);
			while (!textTokenizer.AtEnd)
			{
				TextFormat.MergeField(textTokenizer, registry, builder);
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0001D194 File Offset: 0x0001B394
		private static void MergeField(TextTokenizer tokenizer, ExtensionRegistry extensionRegistry, IBuilder builder)
		{
			MessageDescriptor descriptorForType = builder.DescriptorForType;
			ExtensionInfo extensionInfo = null;
			FieldDescriptor fieldDescriptor;
			if (tokenizer.TryConsume("["))
			{
				StringBuilder stringBuilder = new StringBuilder(tokenizer.ConsumeIdentifier());
				while (tokenizer.TryConsume("."))
				{
					stringBuilder.Append(".");
					stringBuilder.Append(tokenizer.ConsumeIdentifier());
				}
				extensionInfo = extensionRegistry.FindByName(descriptorForType, stringBuilder.ToString());
				if (extensionInfo == null)
				{
					throw tokenizer.CreateFormatExceptionPreviousToken("Extension \"" + stringBuilder + "\" not found in the ExtensionRegistry.");
				}
				if (extensionInfo.Descriptor.ContainingType != descriptorForType)
				{
					throw tokenizer.CreateFormatExceptionPreviousToken(string.Concat(new object[]
					{
						"Extension \"",
						stringBuilder,
						"\" does not extend message type \"",
						descriptorForType.FullName,
						"\"."
					}));
				}
				tokenizer.Consume("]");
				fieldDescriptor = extensionInfo.Descriptor;
			}
			else
			{
				string text = tokenizer.ConsumeIdentifier();
				fieldDescriptor = descriptorForType.FindDescriptor<FieldDescriptor>(text);
				if (fieldDescriptor == null)
				{
					string name = text.ToLower(CultureInfo.InvariantCulture);
					fieldDescriptor = descriptorForType.FindDescriptor<FieldDescriptor>(name);
					if (fieldDescriptor != null && fieldDescriptor.FieldType != FieldType.Group)
					{
						fieldDescriptor = null;
					}
				}
				if (fieldDescriptor != null && fieldDescriptor.FieldType == FieldType.Group && fieldDescriptor.MessageType.Name != text)
				{
					fieldDescriptor = null;
				}
				if (fieldDescriptor == null)
				{
					throw tokenizer.CreateFormatExceptionPreviousToken(string.Concat(new string[]
					{
						"Message type \"",
						descriptorForType.FullName,
						"\" has no field named \"",
						text,
						"\"."
					}));
				}
			}
			object obj = null;
			if (fieldDescriptor.MappedType == MappedType.Message)
			{
				tokenizer.TryConsume(":");
				string text2;
				if (tokenizer.TryConsume("<"))
				{
					text2 = ">";
				}
				else
				{
					tokenizer.Consume("{");
					text2 = "}";
				}
				IBuilder builder2;
				if (extensionInfo == null)
				{
					builder2 = builder.CreateBuilderForField(fieldDescriptor);
				}
				else
				{
					builder2 = (extensionInfo.DefaultInstance.WeakCreateBuilderForType() as IBuilder);
					if (builder2 == null)
					{
						throw new NotSupportedException("Lite messages are not supported.");
					}
				}
				while (!tokenizer.TryConsume(text2))
				{
					if (tokenizer.AtEnd)
					{
						throw tokenizer.CreateFormatException("Expected \"" + text2 + "\".");
					}
					TextFormat.MergeField(tokenizer, extensionRegistry, builder2);
				}
				obj = builder2.WeakBuild();
			}
			else
			{
				tokenizer.Consume(":");
				switch (fieldDescriptor.FieldType)
				{
				case FieldType.Double:
					obj = tokenizer.ConsumeDouble();
					break;
				case FieldType.Float:
					obj = tokenizer.ConsumeFloat();
					break;
				case FieldType.Int64:
				case FieldType.SFixed64:
				case FieldType.SInt64:
					obj = tokenizer.ConsumeInt64();
					break;
				case FieldType.UInt64:
				case FieldType.Fixed64:
					obj = tokenizer.ConsumeUInt64();
					break;
				case FieldType.Int32:
				case FieldType.SFixed32:
				case FieldType.SInt32:
					obj = tokenizer.ConsumeInt32();
					break;
				case FieldType.Fixed32:
				case FieldType.UInt32:
					obj = tokenizer.ConsumeUInt32();
					break;
				case FieldType.Bool:
					obj = tokenizer.ConsumeBoolean();
					break;
				case FieldType.String:
					obj = tokenizer.ConsumeString();
					break;
				case FieldType.Group:
				case FieldType.Message:
					throw new InvalidOperationException("Can't get here.");
				case FieldType.Bytes:
					obj = tokenizer.ConsumeByteString();
					break;
				case FieldType.Enum:
				{
					EnumDescriptor enumType = fieldDescriptor.EnumType;
					if (tokenizer.LookingAtInteger())
					{
						int num = tokenizer.ConsumeInt32();
						obj = enumType.FindValueByNumber(num);
						if (obj == null)
						{
							throw tokenizer.CreateFormatExceptionPreviousToken(string.Concat(new object[]
							{
								"Enum type \"",
								enumType.FullName,
								"\" has no value with number ",
								num,
								"."
							}));
						}
					}
					else
					{
						string text3 = tokenizer.ConsumeIdentifier();
						obj = enumType.FindValueByName(text3);
						if (obj == null)
						{
							throw tokenizer.CreateFormatExceptionPreviousToken(string.Concat(new string[]
							{
								"Enum type \"",
								enumType.FullName,
								"\" has no value named \"",
								text3,
								"\"."
							}));
						}
					}
					break;
				}
				}
			}
			if (fieldDescriptor.IsRepeated)
			{
				builder.WeakAddRepeatedField(fieldDescriptor, obj);
				return;
			}
			builder.SetField(fieldDescriptor, obj);
		}
	}
}
