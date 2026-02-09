using System;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http.Internal;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000034 RID: 52
	public abstract class BufferedMediaTypeFormatter : MediaTypeFormatter
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00007811 File Offset: 0x00005A11
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00007819 File Offset: 0x00005A19
		public int BufferSize
		{
			get
			{
				return this._bufferSizeInBytes;
			}
			set
			{
				if (value < 0)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 0);
				}
				this._bufferSizeInBytes = value;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00007840 File Offset: 0x00005A40
		public virtual void WriteToStream(Type type, object value, Stream writeStream, HttpContent content)
		{
			throw Error.NotSupported(Resources.MediaTypeFormatterCannotWriteSync, new object[]
			{
				base.GetType().Name
			});
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00007870 File Offset: 0x00005A70
		public virtual object ReadFromStream(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			throw Error.NotSupported(Resources.MediaTypeFormatterCannotReadSync, new object[]
			{
				base.GetType().Name
			});
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00007908 File Offset: 0x00005B08
		public sealed override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (writeStream == null)
			{
				throw Error.ArgumentNull("writeStream");
			}
			return TaskHelpers.RunSynchronously(delegate()
			{
				using (Stream bufferStream = BufferedMediaTypeFormatter.GetBufferStream(writeStream, this._bufferSizeInBytes))
				{
					this.WriteToStream(type, value, bufferStream, content);
				}
			}, default(CancellationToken));
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007A34 File Offset: 0x00005C34
		public sealed override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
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
				HttpContentHeaders httpContentHeaders = (content == null) ? null : content.Headers;
				if (httpContentHeaders != null && httpContentHeaders.ContentLength == 0L)
				{
					return MediaTypeFormatter.GetDefaultValueForType(type);
				}
				object result;
				using (Stream bufferStream = BufferedMediaTypeFormatter.GetBufferStream(readStream, this._bufferSizeInBytes))
				{
					result = this.ReadFromStream(type, bufferStream, content, formatterLogger);
				}
				return result;
			}, default(CancellationToken));
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007AB4 File Offset: 0x00005CB4
		private static Stream GetBufferStream(Stream innerStream, int bufferSize)
		{
			Stream stream = new NonClosingDelegatingStream(innerStream);
			return new BufferedStream(stream, bufferSize);
		}

		// Token: 0x0400007B RID: 123
		private const int MinBufferSize = 0;

		// Token: 0x0400007C RID: 124
		private const int DefaultBufferSize = 16384;

		// Token: 0x0400007D RID: 125
		private int _bufferSizeInBytes = 16384;
	}
}
