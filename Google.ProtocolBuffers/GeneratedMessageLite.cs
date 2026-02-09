using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public abstract class GeneratedMessageLite<TMessage, TBuilder> : AbstractMessageLite<TMessage, TBuilder> where TMessage : GeneratedMessageLite<TMessage, TBuilder> where TBuilder : GeneratedBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001F3 RID: 499
		protected abstract TMessage ThisMessage { get; }

		// Token: 0x060001F4 RID: 500 RVA: 0x000054BC File Offset: 0x000036BC
		public sealed override string ToString()
		{
			string result;
			using (StringWriter stringWriter = new StringWriter())
			{
				this.PrintTo(stringWriter);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000054FC File Offset: 0x000036FC
		protected static void PrintField<T>(string name, IList<T> value, TextWriter writer)
		{
			foreach (T t in value)
			{
				GeneratedMessageLite<TMessage, TBuilder>.PrintField(name, true, t, writer);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000554C File Offset: 0x0000374C
		protected static void PrintField(string name, bool hasValue, object value, TextWriter writer)
		{
			if (!hasValue)
			{
				return;
			}
			if (value is IMessageLite)
			{
				writer.WriteLine("{0} {{", name);
				((IMessageLite)value).PrintTo(writer);
				writer.WriteLine("}");
				return;
			}
			if (value is ByteString || value is string)
			{
				writer.Write("{0}: \"", name);
				if (value is string)
				{
					GeneratedMessageLite<TMessage, TBuilder>.EscapeBytes(Encoding.UTF8.GetBytes((string)value), writer);
				}
				else
				{
					GeneratedMessageLite<TMessage, TBuilder>.EscapeBytes((ByteString)value, writer);
				}
				writer.WriteLine("\"");
				return;
			}
			if (value is bool)
			{
				writer.WriteLine("{0}: {1}", name, ((bool)value) ? "true" : "false");
				return;
			}
			if (value is IEnumLite)
			{
				writer.WriteLine("{0}: {1}", name, ((IEnumLite)value).Name);
				return;
			}
			writer.WriteLine("{0}: {1}", name, ((IConvertible)value).ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00005644 File Offset: 0x00003844
		private static void EscapeBytes(IEnumerable<byte> input, TextWriter writer)
		{
			foreach (byte b in input)
			{
				byte b2 = b;
				if (b2 <= 34)
				{
					switch (b2)
					{
					case 7:
						writer.Write("\\a");
						continue;
					case 8:
						writer.Write("\\b");
						continue;
					case 9:
						writer.Write("\\t");
						continue;
					case 10:
						writer.Write("\\n");
						continue;
					case 11:
						writer.Write("\\v");
						continue;
					case 12:
						writer.Write("\\f");
						continue;
					case 13:
						writer.Write("\\r");
						continue;
					default:
						if (b2 == 34)
						{
							writer.Write("\\\"");
							continue;
						}
						break;
					}
				}
				else
				{
					if (b2 == 39)
					{
						writer.Write("\\'");
						continue;
					}
					if (b2 == 92)
					{
						writer.Write("\\\\");
						continue;
					}
				}
				if (b >= 32 && b < 128)
				{
					writer.Write((char)b);
				}
				else
				{
					writer.Write('\\');
					writer.Write((char)(48 + (b >> 6 & 3)));
					writer.Write((char)(48 + (b >> 3 & 7)));
					writer.Write((char)(48 + (b & 7)));
				}
			}
		}
	}
}
