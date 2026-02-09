using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000048 RID: 72
	public class MultipartContent : HttpContent, IEnumerable<HttpContent>, IEnumerable
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FBED File Offset: 0x0000DDED
		public MultipartContent() : this("mixed", MultipartContent.GetDefaultBoundary())
		{
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000FBFF File Offset: 0x0000DDFF
		public MultipartContent(string subtype) : this(subtype, MultipartContent.GetDefaultBoundary())
		{
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000FC10 File Offset: 0x0000DE10
		public MultipartContent(string subtype, string boundary)
		{
			if (string.IsNullOrWhiteSpace(subtype))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "subtype");
			}
			MultipartContent.ValidateBoundary(boundary);
			this.boundary = boundary;
			string text = boundary;
			if (!text.StartsWith("\"", StringComparison.Ordinal))
			{
				text = "\"" + text + "\"";
			}
			MediaTypeHeaderValue mediaTypeHeaderValue = new MediaTypeHeaderValue("multipart/" + subtype);
			mediaTypeHeaderValue.Parameters.Add(new NameValueHeaderValue("boundary", text));
			base.Headers.ContentType = mediaTypeHeaderValue;
			this.nestedContent = new List<HttpContent>();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000FCA8 File Offset: 0x0000DEA8
		private static void ValidateBoundary(string boundary)
		{
			if (string.IsNullOrWhiteSpace(boundary))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "boundary");
			}
			if (boundary.Length > 70)
			{
				throw new ArgumentOutOfRangeException("boundary", boundary, string.Format(CultureInfo.InvariantCulture, SR.net_http_content_field_too_long, new object[]
				{
					70
				}));
			}
			if (boundary.EndsWith(" ", StringComparison.Ordinal))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					boundary
				}), "boundary");
			}
			string text = "'()+_,-./:=? ";
			foreach (char c in boundary)
			{
				if (('0' > c || c > '9') && ('a' > c || c > 'z') && ('A' > c || c > 'Z') && text.IndexOf(c) < 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
					{
						boundary
					}), "boundary");
				}
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000FDB4 File Offset: 0x0000DFB4
		private static string GetDefaultBoundary()
		{
			return Guid.NewGuid().ToString();
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000FDD4 File Offset: 0x0000DFD4
		public virtual void Add(HttpContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.nestedContent.Add(content);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000FDF0 File Offset: 0x0000DFF0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				foreach (HttpContent httpContent in this.nestedContent)
				{
					httpContent.Dispose();
				}
				this.nestedContent.Clear();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000FE58 File Offset: 0x0000E058
		public IEnumerator<HttpContent> GetEnumerator()
		{
			return this.nestedContent.GetEnumerator();
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000FE6A File Offset: 0x0000E06A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.nestedContent.GetEnumerator();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000FE7C File Offset: 0x0000E07C
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			this.tcs = taskCompletionSource;
			this.outputStream = stream;
			this.nextContentIndex = 0;
			MultipartContent.EncodeStringToStreamAsync(this.outputStream, "--" + this.boundary + "\r\n").ContinueWithStandard(new Action<Task>(this.WriteNextContentHeadersAsync));
			return taskCompletionSource.Task;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		private void WriteNextContentHeadersAsync(Task task)
		{
			if (task.IsFaulted)
			{
				this.HandleAsyncException("WriteNextContentHeadersAsync", task.Exception.GetBaseException());
				return;
			}
			try
			{
				if (this.nextContentIndex >= this.nestedContent.Count)
				{
					this.WriteTerminatingBoundaryAsync();
				}
				else
				{
					string value = "\r\n--" + this.boundary + "\r\n";
					StringBuilder stringBuilder = new StringBuilder();
					if (this.nextContentIndex != 0)
					{
						stringBuilder.Append(value);
					}
					HttpContent httpContent = this.nestedContent[this.nextContentIndex];
					foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in httpContent.Headers)
					{
						stringBuilder.Append(keyValuePair.Key + ": " + string.Join(", ", keyValuePair.Value) + "\r\n");
					}
					stringBuilder.Append("\r\n");
					MultipartContent.EncodeStringToStreamAsync(this.outputStream, stringBuilder.ToString()).ContinueWithStandard(new Action<Task>(this.WriteNextContentAsync));
				}
			}
			catch (Exception ex)
			{
				this.HandleAsyncException("WriteNextContentHeadersAsync", ex);
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00010020 File Offset: 0x0000E220
		private void WriteNextContentAsync(Task task)
		{
			if (task.IsFaulted)
			{
				this.HandleAsyncException("WriteNextContentAsync", task.Exception.GetBaseException());
				return;
			}
			try
			{
				HttpContent httpContent = this.nestedContent[this.nextContentIndex];
				this.nextContentIndex++;
				httpContent.CopyToAsync(this.outputStream).ContinueWithStandard(new Action<Task>(this.WriteNextContentHeadersAsync));
			}
			catch (Exception ex)
			{
				this.HandleAsyncException("WriteNextContentAsync", ex);
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000100E8 File Offset: 0x0000E2E8
		private void WriteTerminatingBoundaryAsync()
		{
			try
			{
				MultipartContent.EncodeStringToStreamAsync(this.outputStream, "\r\n--" + this.boundary + "--\r\n").ContinueWithStandard(delegate(Task task)
				{
					if (task.IsFaulted)
					{
						this.HandleAsyncException("WriteTerminatingBoundaryAsync", task.Exception.GetBaseException());
						return;
					}
					TaskCompletionSource<object> taskCompletionSource = this.CleanupAsync();
					taskCompletionSource.TrySetResult(null);
				});
			}
			catch (Exception ex)
			{
				this.HandleAsyncException("WriteTerminatingBoundaryAsync", ex);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00010150 File Offset: 0x0000E350
		private static Task EncodeStringToStreamAsync(Stream stream, string input)
		{
			byte[] bytes = HttpRuleParser.DefaultHttpEncoding.GetBytes(input);
			return Task.Factory.FromAsync<byte[], int, int>(new Func<byte[], int, int, AsyncCallback, object, IAsyncResult>(stream.BeginWrite), new Action<IAsyncResult>(stream.EndWrite), bytes, 0, bytes.Length, null);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00010194 File Offset: 0x0000E394
		private TaskCompletionSource<object> CleanupAsync()
		{
			TaskCompletionSource<object> result = this.tcs;
			this.outputStream = null;
			this.nextContentIndex = 0;
			this.tcs = null;
			return result;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000101C0 File Offset: 0x0000E3C0
		private void HandleAsyncException(string method, Exception ex)
		{
			if (Logging.On)
			{
				Logging.Exception(Logging.Http, this, method, ex);
			}
			TaskCompletionSource<object> taskCompletionSource = this.CleanupAsync();
			taskCompletionSource.TrySetException(ex);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000101F0 File Offset: 0x0000E3F0
		protected internal override bool TryComputeLength(out long length)
		{
			long num = 0L;
			long num2 = (long)MultipartContent.GetEncodedLength("\r\n--" + this.boundary + "\r\n");
			num += (long)MultipartContent.GetEncodedLength("--" + this.boundary + "\r\n");
			bool flag = true;
			foreach (HttpContent httpContent in this.nestedContent)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					num += num2;
				}
				foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in httpContent.Headers)
				{
					num += (long)MultipartContent.GetEncodedLength(keyValuePair.Key + ": " + string.Join(", ", keyValuePair.Value) + "\r\n");
				}
				num += (long)"\r\n".Length;
				long num3 = 0L;
				if (!httpContent.TryComputeLength(out num3))
				{
					length = 0L;
					return false;
				}
				num += num3;
			}
			num += (long)MultipartContent.GetEncodedLength("\r\n--" + this.boundary + "--\r\n");
			length = num;
			return true;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00010348 File Offset: 0x0000E548
		private static int GetEncodedLength(string input)
		{
			return HttpRuleParser.DefaultHttpEncoding.GetByteCount(input);
		}

		// Token: 0x04000132 RID: 306
		private const string crlf = "\r\n";

		// Token: 0x04000133 RID: 307
		private List<HttpContent> nestedContent;

		// Token: 0x04000134 RID: 308
		private string boundary;

		// Token: 0x04000135 RID: 309
		private int nextContentIndex;

		// Token: 0x04000136 RID: 310
		private Stream outputStream;

		// Token: 0x04000137 RID: 311
		private TaskCompletionSource<object> tcs;
	}
}
