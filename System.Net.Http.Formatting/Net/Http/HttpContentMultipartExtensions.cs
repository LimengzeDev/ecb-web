using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http.Formatting.Parsers;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200004C RID: 76
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContentMultipartExtensions
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000AB65 File Offset: 0x00008D65
		public static bool IsMimeMultipartContent(this HttpContent content)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			return MimeMultipartBodyPartParser.IsMimeMultipartContent(content);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000AB7C File Offset: 0x00008D7C
		public static bool IsMimeMultipartContent(this HttpContent content, string subtype)
		{
			if (string.IsNullOrWhiteSpace(subtype))
			{
				throw Error.ArgumentNull("subtype");
			}
			return content.IsMimeMultipartContent() && content.Headers.ContentType.MediaType.Equals("multipart/" + subtype, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000ABCA File Offset: 0x00008DCA
		public static Task<MultipartMemoryStreamProvider> ReadAsMultipartAsync(this HttpContent content)
		{
			return content.ReadAsMultipartAsync(new MultipartMemoryStreamProvider(), 32768);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000ABDC File Offset: 0x00008DDC
		public static Task<T> ReadAsMultipartAsync<T>(this HttpContent content, T streamProvider) where T : MultipartStreamProvider
		{
			return content.ReadAsMultipartAsync(streamProvider, 32768);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		public static Task<T> ReadAsMultipartAsync<T>(this HttpContent content, T streamProvider, int bufferSize) where T : MultipartStreamProvider
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			if (streamProvider == null)
			{
				throw Error.ArgumentNull("streamProvider");
			}
			if (bufferSize < 256)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("bufferSize", bufferSize, 256);
			}
			MimeMultipartBodyPartParser parser = null;
			bool runSynchronously = true;
			return content.ReadAsStreamAsync().Then(delegate(Stream stream)
			{
				TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
				parser = new MimeMultipartBodyPartParser(content, streamProvider);
				byte[] data = new byte[bufferSize];
				HttpContentMultipartExtensions.MultipartAsyncContext context = new HttpContentMultipartExtensions.MultipartAsyncContext(content, stream, taskCompletionSource, parser, data, streamProvider.Contents);
				HttpContentMultipartExtensions.MultipartReadAsync(context);
				return taskCompletionSource.Task.Then(delegate()
				{
					T streamProvider2 = streamProvider;
					return streamProvider.ExecutePostProcessingAsync().ToTask(default(CancellationToken), streamProvider2);
				}, default(CancellationToken), false);
			}, default(CancellationToken), false).Finally(delegate()
			{
				if (parser != null)
				{
					parser.Dispose();
				}
			}, runSynchronously);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000AD8C File Offset: 0x00008F8C
		private static void MultipartReadAsync(HttpContentMultipartExtensions.MultipartAsyncContext context)
		{
			IAsyncResult asyncResult = null;
			try
			{
				asyncResult = context.ContentStream.BeginRead(context.Data, 0, context.Data.Length, HttpContentMultipartExtensions._onMultipartReadAsyncComplete, context);
				if (asyncResult.CompletedSynchronously)
				{
					HttpContentMultipartExtensions.MultipartReadAsyncComplete(asyncResult);
				}
			}
			catch (Exception ex)
			{
				Exception exception = (asyncResult != null && asyncResult.CompletedSynchronously) ? ex : new IOException(Resources.ReadAsMimeMultipartErrorReading, ex);
				context.TaskCompletionSource.TrySetException(exception);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000AE08 File Offset: 0x00009008
		private static void OnMultipartReadAsyncComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			HttpContentMultipartExtensions.MultipartAsyncContext multipartAsyncContext = (HttpContentMultipartExtensions.MultipartAsyncContext)result.AsyncState;
			try
			{
				HttpContentMultipartExtensions.MultipartReadAsyncComplete(result);
			}
			catch (Exception exception)
			{
				multipartAsyncContext.TaskCompletionSource.TrySetException(exception);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000AE54 File Offset: 0x00009054
		private static void MultipartReadAsyncComplete(IAsyncResult result)
		{
			HttpContentMultipartExtensions.MultipartAsyncContext multipartAsyncContext = (HttpContentMultipartExtensions.MultipartAsyncContext)result.AsyncState;
			int bytesRead = 0;
			try
			{
				bytesRead = multipartAsyncContext.ContentStream.EndRead(result);
			}
			catch (Exception innerException)
			{
				multipartAsyncContext.TaskCompletionSource.TrySetException(new IOException(Resources.ReadAsMimeMultipartErrorReading, innerException));
			}
			IEnumerable<MimeBodyPart> enumerable = multipartAsyncContext.MimeParser.ParseBuffer(multipartAsyncContext.Data, bytesRead);
			multipartAsyncContext.PartsEnumerator = enumerable.GetEnumerator();
			HttpContentMultipartExtensions.MoveNextPart(multipartAsyncContext);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000AED0 File Offset: 0x000090D0
		private static void MultipartWriteSegmentAsync(HttpContentMultipartExtensions.MultipartAsyncContext context)
		{
			Stream outputStream = context.PartsEnumerator.Current.GetOutputStream(context.Parent);
			ArraySegment<byte> arraySegment = (ArraySegment<byte>)context.SegmentsEnumerator.Current;
			try
			{
				IAsyncResult asyncResult = outputStream.BeginWrite(arraySegment.Array, arraySegment.Offset, arraySegment.Count, HttpContentMultipartExtensions._onMultipartWriteSegmentAsyncComplete, context);
				if (asyncResult.CompletedSynchronously)
				{
					HttpContentMultipartExtensions.MultipartWriteSegmentAsyncComplete(asyncResult);
				}
			}
			catch (Exception innerException)
			{
				context.PartsEnumerator.Current.Dispose();
				context.TaskCompletionSource.TrySetException(new IOException(Resources.ReadAsMimeMultipartErrorWriting, innerException));
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000AF74 File Offset: 0x00009174
		private static void OnMultipartWriteSegmentAsyncComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			HttpContentMultipartExtensions.MultipartWriteSegmentAsyncComplete(result);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000AF88 File Offset: 0x00009188
		private static void MultipartWriteSegmentAsyncComplete(IAsyncResult result)
		{
			HttpContentMultipartExtensions.MultipartAsyncContext multipartAsyncContext = (HttpContentMultipartExtensions.MultipartAsyncContext)result.AsyncState;
			MimeBodyPart mimeBodyPart = multipartAsyncContext.PartsEnumerator.Current;
			try
			{
				Stream outputStream = multipartAsyncContext.PartsEnumerator.Current.GetOutputStream(multipartAsyncContext.Parent);
				outputStream.EndWrite(result);
			}
			catch (Exception innerException)
			{
				mimeBodyPart.Dispose();
				multipartAsyncContext.TaskCompletionSource.TrySetException(new IOException(Resources.ReadAsMimeMultipartErrorWriting, innerException));
			}
			if (!HttpContentMultipartExtensions.MoveNextSegment(multipartAsyncContext))
			{
				HttpContentMultipartExtensions.MoveNextPart(multipartAsyncContext);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000B00C File Offset: 0x0000920C
		private static void MoveNextPart(HttpContentMultipartExtensions.MultipartAsyncContext context)
		{
			try
			{
				while (context.PartsEnumerator.MoveNext())
				{
					context.SegmentsEnumerator = context.PartsEnumerator.Current.Segments.GetEnumerator();
					if (HttpContentMultipartExtensions.MoveNextSegment(context))
					{
						return;
					}
				}
			}
			catch (Exception exception)
			{
				context.TaskCompletionSource.TrySetException(exception);
				return;
			}
			HttpContentMultipartExtensions.MultipartReadAsync(context);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000B078 File Offset: 0x00009278
		private static bool MoveNextSegment(HttpContentMultipartExtensions.MultipartAsyncContext context)
		{
			try
			{
				if (context.SegmentsEnumerator.MoveNext())
				{
					HttpContentMultipartExtensions.MultipartWriteSegmentAsync(context);
					return true;
				}
				if (HttpContentMultipartExtensions.CheckPartCompletion(context.PartsEnumerator.Current, context.Result))
				{
					context.TaskCompletionSource.TrySetResult(true);
					return true;
				}
			}
			catch (Exception exception)
			{
				context.TaskCompletionSource.TrySetException(exception);
				return true;
			}
			return false;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000B0EC File Offset: 0x000092EC
		private static bool CheckPartCompletion(MimeBodyPart part, ICollection<HttpContent> result)
		{
			if (part.IsComplete)
			{
				if (part.HttpContent != null)
				{
					result.Add(part.HttpContent);
				}
				bool isFinal = part.IsFinal;
				part.Dispose();
				return isFinal;
			}
			return false;
		}

		// Token: 0x040000C6 RID: 198
		private const int MinBufferSize = 256;

		// Token: 0x040000C7 RID: 199
		private const int DefaultBufferSize = 32768;

		// Token: 0x040000C8 RID: 200
		private static readonly AsyncCallback _onMultipartReadAsyncComplete = new AsyncCallback(HttpContentMultipartExtensions.OnMultipartReadAsyncComplete);

		// Token: 0x040000C9 RID: 201
		private static readonly AsyncCallback _onMultipartWriteSegmentAsyncComplete = new AsyncCallback(HttpContentMultipartExtensions.OnMultipartWriteSegmentAsyncComplete);

		// Token: 0x0200004D RID: 77
		private class MultipartAsyncContext
		{
			// Token: 0x0600027E RID: 638 RVA: 0x0000B149 File Offset: 0x00009349
			public MultipartAsyncContext(HttpContent parent, Stream contentStream, TaskCompletionSource<bool> taskCompletionSource, MimeMultipartBodyPartParser mimeParser, byte[] data, ICollection<HttpContent> result)
			{
				this.Parent = parent;
				this.ContentStream = contentStream;
				this.Result = result;
				this.TaskCompletionSource = taskCompletionSource;
				this.MimeParser = mimeParser;
				this.Data = data;
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x0600027F RID: 639 RVA: 0x0000B17E File Offset: 0x0000937E
			// (set) Token: 0x06000280 RID: 640 RVA: 0x0000B186 File Offset: 0x00009386
			public HttpContent Parent { get; private set; }

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000281 RID: 641 RVA: 0x0000B18F File Offset: 0x0000938F
			// (set) Token: 0x06000282 RID: 642 RVA: 0x0000B197 File Offset: 0x00009397
			public Stream ContentStream { get; private set; }

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x06000283 RID: 643 RVA: 0x0000B1A0 File Offset: 0x000093A0
			// (set) Token: 0x06000284 RID: 644 RVA: 0x0000B1A8 File Offset: 0x000093A8
			public ICollection<HttpContent> Result { get; private set; }

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000285 RID: 645 RVA: 0x0000B1B1 File Offset: 0x000093B1
			// (set) Token: 0x06000286 RID: 646 RVA: 0x0000B1B9 File Offset: 0x000093B9
			public TaskCompletionSource<bool> TaskCompletionSource { get; private set; }

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000287 RID: 647 RVA: 0x0000B1C2 File Offset: 0x000093C2
			// (set) Token: 0x06000288 RID: 648 RVA: 0x0000B1CA File Offset: 0x000093CA
			public byte[] Data { get; private set; }

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000289 RID: 649 RVA: 0x0000B1D3 File Offset: 0x000093D3
			// (set) Token: 0x0600028A RID: 650 RVA: 0x0000B1DB File Offset: 0x000093DB
			public MimeMultipartBodyPartParser MimeParser { get; private set; }

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x0600028B RID: 651 RVA: 0x0000B1E4 File Offset: 0x000093E4
			// (set) Token: 0x0600028C RID: 652 RVA: 0x0000B1EC File Offset: 0x000093EC
			public IEnumerator<MimeBodyPart> PartsEnumerator { get; set; }

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600028D RID: 653 RVA: 0x0000B1F5 File Offset: 0x000093F5
			// (set) Token: 0x0600028E RID: 654 RVA: 0x0000B1FD File Offset: 0x000093FD
			public IEnumerator SegmentsEnumerator { get; set; }
		}
	}
}
