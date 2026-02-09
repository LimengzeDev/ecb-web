using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Formatting.Parsers;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000038 RID: 56
	public class FormUrlEncodedMediaTypeFormatter : MediaTypeFormatter
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x000082F8 File Offset: 0x000064F8
		public FormUrlEncodedMediaTypeFormatter()
		{
			base.SupportedMediaTypes.Add(MediaTypeConstants.ApplicationFormUrlEncodedMediaType);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00008326 File Offset: 0x00006526
		public static MediaTypeHeaderValue DefaultMediaType
		{
			get
			{
				return MediaTypeConstants.ApplicationFormUrlEncodedMediaType;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000832D File Offset: 0x0000652D
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00008335 File Offset: 0x00006535
		public int MaxDepth
		{
			get
			{
				return this._maxDepth;
			}
			set
			{
				if (value < 1)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				this._maxDepth = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00008359 File Offset: 0x00006559
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00008361 File Offset: 0x00006561
		public int ReadBufferSize
		{
			get
			{
				return this._readBufferSize;
			}
			set
			{
				if (value < 256)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 256);
				}
				this._readBufferSize = value;
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000838D File Offset: 0x0000658D
		public override bool CanReadType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			return type == typeof(FormDataCollection) || FormattingUtilities.IsJTokenType(type);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000083BD File Offset: 0x000065BD
		public override bool CanWriteType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			return false;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00008470 File Offset: 0x00006670
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (readStream == null)
			{
				throw Error.ArgumentNull("readStream");
			}
			return TaskHelpers.RunSynchronously<object>(delegate()
			{
				IEnumerable<KeyValuePair<string, string>> enumerable = FormUrlEncodedMediaTypeFormatter.ReadFormUrlEncoded(readStream, this.ReadBufferSize);
				if (type == typeof(FormDataCollection))
				{
					return new FormDataCollection(enumerable);
				}
				if (FormattingUtilities.IsJTokenType(type))
				{
					return FormUrlEncodedJson.Parse(enumerable, this._maxDepth);
				}
				throw Error.InvalidOperation(Resources.SerializerCannotSerializeType, new object[]
				{
					this.GetType().Name,
					type.Name
				});
			}, default(CancellationToken));
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000084E0 File Offset: 0x000066E0
		private static IEnumerable<KeyValuePair<string, string>> ReadFormUrlEncoded(Stream input, int bufferSize)
		{
			byte[] array = new byte[bufferSize];
			bool flag = false;
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			FormUrlEncodedParser formUrlEncodedParser = new FormUrlEncodedParser(list, long.MaxValue);
			int num2;
			for (;;)
			{
				int num;
				try
				{
					num = input.Read(array, 0, array.Length);
					if (num == 0)
					{
						flag = true;
					}
				}
				catch (Exception innerException)
				{
					throw Error.InvalidOperation(innerException, Resources.ErrorReadingFormUrlEncodedStream, new object[0]);
				}
				num2 = 0;
				ParserState parserState = formUrlEncodedParser.ParseBuffer(array, num, ref num2, flag);
				if (parserState != ParserState.NeedMoreData && parserState != ParserState.Done)
				{
					break;
				}
				if (flag)
				{
					return list;
				}
			}
			throw Error.InvalidOperation(Resources.FormUrlEncodedParseError, new object[]
			{
				num2
			});
		}

		// Token: 0x04000082 RID: 130
		private const int MinBufferSize = 256;

		// Token: 0x04000083 RID: 131
		private const int DefaultBufferSize = 32768;

		// Token: 0x04000084 RID: 132
		private int _readBufferSize = 32768;

		// Token: 0x04000085 RID: 133
		private int _maxDepth = 256;
	}
}
