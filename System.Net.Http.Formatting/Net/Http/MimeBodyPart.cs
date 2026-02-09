using System;
using System.Collections;
using System.IO;
using System.Net.Http.Formatting.Parsers;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200005E RID: 94
	internal class MimeBodyPart : IDisposable
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000CB78 File Offset: 0x0000AD78
		public MimeBodyPart(MultipartStreamProvider streamProvider, int maxBodyPartHeaderSize)
		{
			this._streamProvider = streamProvider;
			this.Segments = new ArrayList(2);
			this._headers = FormattingUtilities.CreateEmptyContentHeaders();
			this.HeaderParser = new InternetMessageFormatHeaderParser(this._headers, maxBodyPartHeaderSize);
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000CBB0 File Offset: 0x0000ADB0
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000CBB8 File Offset: 0x0000ADB8
		public InternetMessageFormatHeaderParser HeaderParser { get; private set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000CBC1 File Offset: 0x0000ADC1
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000CBC9 File Offset: 0x0000ADC9
		public HttpContent HttpContent { get; private set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000CBD2 File Offset: 0x0000ADD2
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000CBDA File Offset: 0x0000ADDA
		public ArrayList Segments { get; private set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000CBE3 File Offset: 0x0000ADE3
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000CBEB File Offset: 0x0000ADEB
		public bool IsComplete { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		public bool IsFinal { get; set; }

		// Token: 0x060002DB RID: 731 RVA: 0x0000CC08 File Offset: 0x0000AE08
		public Stream GetOutputStream(HttpContent parent)
		{
			if (this._outputStream == null)
			{
				try
				{
					this._outputStream = this._streamProvider.GetStream(parent, this._headers);
				}
				catch (Exception innerException)
				{
					throw Error.InvalidOperation(innerException, Resources.ReadAsMimeMultipartStreamProviderException, new object[]
					{
						this._streamProvider.GetType().Name
					});
				}
				if (this._outputStream == null)
				{
					throw Error.InvalidOperation(Resources.ReadAsMimeMultipartStreamProviderNull, new object[]
					{
						this._streamProvider.GetType().Name,
						MimeBodyPart._streamType.Name
					});
				}
				if (!this._outputStream.CanWrite)
				{
					throw Error.InvalidOperation(Resources.ReadAsMimeMultipartStreamProviderReadOnly, new object[]
					{
						this._streamProvider.GetType().Name,
						MimeBodyPart._streamType.Name
					});
				}
				this.HttpContent = new StreamContent(this._outputStream);
				this._headers.CopyTo(this.HttpContent.Headers);
			}
			return this._outputStream;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000CD1C File Offset: 0x0000AF1C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000CD2B File Offset: 0x0000AF2B
		protected void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.CleanupOutputStream();
				this.HttpContent = null;
				this.HeaderParser = null;
				this.Segments.Clear();
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000CD50 File Offset: 0x0000AF50
		private void CleanupOutputStream()
		{
			if (this._outputStream != null)
			{
				MemoryStream memoryStream = this._outputStream as MemoryStream;
				if (memoryStream != null)
				{
					memoryStream.Position = 0L;
				}
				else
				{
					this._outputStream.Close();
				}
				this._outputStream = null;
			}
		}

		// Token: 0x0400012C RID: 300
		private static readonly Type _streamType = typeof(Stream);

		// Token: 0x0400012D RID: 301
		private Stream _outputStream;

		// Token: 0x0400012E RID: 302
		private MultipartStreamProvider _streamProvider;

		// Token: 0x0400012F RID: 303
		private HttpContentHeaders _headers;
	}
}
