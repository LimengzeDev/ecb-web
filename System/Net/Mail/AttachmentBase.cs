using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000256 RID: 598
	public abstract class AttachmentBase : IDisposable
	{
		// Token: 0x060016AF RID: 5807 RVA: 0x000752A1 File Offset: 0x000734A1
		internal AttachmentBase()
		{
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x000752B4 File Offset: 0x000734B4
		protected AttachmentBase(string fileName)
		{
			this.SetContentFromFile(fileName, string.Empty);
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x000752D3 File Offset: 0x000734D3
		protected AttachmentBase(string fileName, string mediaType)
		{
			this.SetContentFromFile(fileName, mediaType);
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x000752EE File Offset: 0x000734EE
		protected AttachmentBase(string fileName, ContentType contentType)
		{
			this.SetContentFromFile(fileName, contentType);
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00075309 File Offset: 0x00073509
		protected AttachmentBase(Stream contentStream)
		{
			this.part.SetContent(contentStream);
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00075328 File Offset: 0x00073528
		protected AttachmentBase(Stream contentStream, string mediaType)
		{
			this.part.SetContent(contentStream, null, mediaType);
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x00075349 File Offset: 0x00073549
		internal AttachmentBase(Stream contentStream, string name, string mediaType)
		{
			this.part.SetContent(contentStream, name, mediaType);
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0007536A File Offset: 0x0007356A
		protected AttachmentBase(Stream contentStream, ContentType contentType)
		{
			this.part.SetContent(contentStream, contentType);
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x0007538A File Offset: 0x0007358A
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x00075393 File Offset: 0x00073593
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				this.part.Dispose();
			}
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x000753B4 File Offset: 0x000735B4
		internal static string ShortNameFromFile(string fileName)
		{
			int num = fileName.LastIndexOfAny(new char[]
			{
				'\\',
				':'
			}, fileName.Length - 1, fileName.Length);
			string result;
			if (num > 0)
			{
				result = fileName.Substring(num + 1, fileName.Length - num - 1);
			}
			else
			{
				result = fileName;
			}
			return result;
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x00075404 File Offset: 0x00073604
		internal void SetContentFromFile(string fileName, ContentType contentType)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (fileName == string.Empty)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"fileName"
				}), "fileName");
			}
			Stream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			this.part.SetContent(stream, contentType);
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x00075468 File Offset: 0x00073668
		internal void SetContentFromFile(string fileName, string mediaType)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (fileName == string.Empty)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"fileName"
				}), "fileName");
			}
			Stream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			this.part.SetContent(stream, null, mediaType);
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x000754CC File Offset: 0x000736CC
		internal void SetContentFromString(string contentString, ContentType contentType)
		{
			if (contentString == null)
			{
				throw new ArgumentNullException("content");
			}
			if (this.part.Stream != null)
			{
				this.part.Stream.Close();
			}
			Encoding encoding;
			if (contentType != null && contentType.CharSet != null)
			{
				encoding = Encoding.GetEncoding(contentType.CharSet);
			}
			else if (MimeBasePart.IsAscii(contentString, false))
			{
				encoding = Encoding.ASCII;
			}
			else
			{
				encoding = Encoding.GetEncoding("utf-8");
			}
			byte[] bytes = encoding.GetBytes(contentString);
			this.part.SetContent(new MemoryStream(bytes), contentType);
			if (MimeBasePart.ShouldUseBase64Encoding(encoding))
			{
				this.part.TransferEncoding = TransferEncoding.Base64;
				return;
			}
			this.part.TransferEncoding = TransferEncoding.QuotedPrintable;
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00075574 File Offset: 0x00073774
		internal void SetContentFromString(string contentString, Encoding encoding, string mediaType)
		{
			if (contentString == null)
			{
				throw new ArgumentNullException("content");
			}
			if (this.part.Stream != null)
			{
				this.part.Stream.Close();
			}
			if (mediaType == null || mediaType == string.Empty)
			{
				mediaType = "text/plain";
			}
			int num = 0;
			try
			{
				string text = MailBnfHelper.ReadToken(mediaType, ref num, null);
				if (text.Length == 0 || num >= mediaType.Length || mediaType[num++] != '/')
				{
					throw new ArgumentException(SR.GetString("MediaTypeInvalid"), "mediaType");
				}
				text = MailBnfHelper.ReadToken(mediaType, ref num, null);
				if (text.Length == 0 || num < mediaType.Length)
				{
					throw new ArgumentException(SR.GetString("MediaTypeInvalid"), "mediaType");
				}
			}
			catch (FormatException)
			{
				throw new ArgumentException(SR.GetString("MediaTypeInvalid"), "mediaType");
			}
			ContentType contentType = new ContentType(mediaType);
			if (encoding == null)
			{
				if (MimeBasePart.IsAscii(contentString, false))
				{
					encoding = Encoding.ASCII;
				}
				else
				{
					encoding = Encoding.GetEncoding("utf-8");
				}
			}
			contentType.CharSet = encoding.BodyName;
			byte[] bytes = encoding.GetBytes(contentString);
			this.part.SetContent(new MemoryStream(bytes), contentType);
			if (MimeBasePart.ShouldUseBase64Encoding(encoding))
			{
				this.part.TransferEncoding = TransferEncoding.Base64;
				return;
			}
			this.part.TransferEncoding = TransferEncoding.QuotedPrintable;
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x000756CC File Offset: 0x000738CC
		internal virtual void PrepareForSending(bool allowUnicode)
		{
			this.part.ResetStream();
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x000756D9 File Offset: 0x000738D9
		public Stream ContentStream
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return this.part.Stream;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x00075700 File Offset: 0x00073900
		// (set) Token: 0x060016C1 RID: 5825 RVA: 0x00075778 File Offset: 0x00073978
		public string ContentId
		{
			get
			{
				string text = this.part.ContentID;
				if (string.IsNullOrEmpty(text))
				{
					text = Guid.NewGuid().ToString();
					this.ContentId = text;
					return text;
				}
				if (text.Length >= 2 && text[0] == '<' && text[text.Length - 1] == '>')
				{
					return text.Substring(1, text.Length - 2);
				}
				return text;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.part.ContentID = null;
					return;
				}
				if (value.IndexOfAny(new char[]
				{
					'<',
					'>'
				}) != -1)
				{
					throw new ArgumentException(SR.GetString("MailHeaderInvalidCID"), "value");
				}
				this.part.ContentID = "<" + value + ">";
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x000757E3 File Offset: 0x000739E3
		// (set) Token: 0x060016C3 RID: 5827 RVA: 0x000757F0 File Offset: 0x000739F0
		public ContentType ContentType
		{
			get
			{
				return this.part.ContentType;
			}
			set
			{
				this.part.ContentType = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x000757FE File Offset: 0x000739FE
		// (set) Token: 0x060016C5 RID: 5829 RVA: 0x0007580B File Offset: 0x00073A0B
		public TransferEncoding TransferEncoding
		{
			get
			{
				return this.part.TransferEncoding;
			}
			set
			{
				this.part.TransferEncoding = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0007581C File Offset: 0x00073A1C
		// (set) Token: 0x060016C7 RID: 5831 RVA: 0x00075841 File Offset: 0x00073A41
		internal Uri ContentLocation
		{
			get
			{
				Uri result;
				if (!Uri.TryCreate(this.part.ContentLocation, UriKind.RelativeOrAbsolute, out result))
				{
					return null;
				}
				return result;
			}
			set
			{
				this.part.ContentLocation = ((value == null) ? null : (value.IsAbsoluteUri ? value.AbsoluteUri : value.OriginalString));
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x00075870 File Offset: 0x00073A70
		internal MimePart MimePart
		{
			get
			{
				return this.part;
			}
		}

		// Token: 0x04001752 RID: 5970
		internal bool disposed;

		// Token: 0x04001753 RID: 5971
		private MimePart part = new MimePart();
	}
}
