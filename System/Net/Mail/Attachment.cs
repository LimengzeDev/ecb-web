using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000257 RID: 599
	public class Attachment : AttachmentBase
	{
		// Token: 0x060016C9 RID: 5833 RVA: 0x00075878 File Offset: 0x00073A78
		internal Attachment()
		{
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x00075890 File Offset: 0x00073A90
		public Attachment(string fileName) : base(fileName)
		{
			this.Name = AttachmentBase.ShortNameFromFile(fileName);
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x000758B5 File Offset: 0x00073AB5
		public Attachment(string fileName, string mediaType) : base(fileName, mediaType)
		{
			this.Name = AttachmentBase.ShortNameFromFile(fileName);
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x000758DC File Offset: 0x00073ADC
		public Attachment(string fileName, ContentType contentType) : base(fileName, contentType)
		{
			if (contentType.Name == null || contentType.Name == string.Empty)
			{
				this.Name = AttachmentBase.ShortNameFromFile(fileName);
			}
			else
			{
				this.Name = contentType.Name;
			}
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x00075935 File Offset: 0x00073B35
		public Attachment(Stream contentStream, string name) : base(contentStream, null, null)
		{
			this.Name = name;
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x00075957 File Offset: 0x00073B57
		public Attachment(Stream contentStream, string name, string mediaType) : base(contentStream, null, mediaType)
		{
			this.Name = name;
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x00075979 File Offset: 0x00073B79
		public Attachment(Stream contentStream, ContentType contentType) : base(contentStream, contentType)
		{
			this.Name = contentType.Name;
			base.MimePart.ContentDisposition = new ContentDisposition();
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x000759A0 File Offset: 0x00073BA0
		internal void SetContentTypeName(bool allowUnicode)
		{
			if (!allowUnicode && this.name != null && this.name.Length != 0 && !MimeBasePart.IsAscii(this.name, false))
			{
				Encoding encoding = this.NameEncoding;
				if (encoding == null)
				{
					encoding = Encoding.GetEncoding("utf-8");
				}
				base.MimePart.ContentType.Name = MimeBasePart.EncodeHeaderValue(this.name, encoding, MimeBasePart.ShouldUseBase64Encoding(encoding));
				return;
			}
			base.MimePart.ContentType.Name = this.name;
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00075A21 File Offset: 0x00073C21
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x00075A2C File Offset: 0x00073C2C
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				Encoding encoding = MimeBasePart.DecodeEncoding(value);
				if (encoding != null)
				{
					this.nameEncoding = encoding;
					this.name = MimeBasePart.DecodeHeaderValue(value);
					base.MimePart.ContentType.Name = value;
					return;
				}
				this.name = value;
				this.SetContentTypeName(true);
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00075A76 File Offset: 0x00073C76
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x00075A7E File Offset: 0x00073C7E
		public Encoding NameEncoding
		{
			get
			{
				return this.nameEncoding;
			}
			set
			{
				this.nameEncoding = value;
				if (this.name != null && this.name != string.Empty)
				{
					this.SetContentTypeName(true);
				}
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00075AA8 File Offset: 0x00073CA8
		public ContentDisposition ContentDisposition
		{
			get
			{
				return base.MimePart.ContentDisposition;
			}
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x00075AB5 File Offset: 0x00073CB5
		internal override void PrepareForSending(bool allowUnicode)
		{
			if (this.name != null && this.name != string.Empty)
			{
				this.SetContentTypeName(allowUnicode);
			}
			base.PrepareForSending(allowUnicode);
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00075AE0 File Offset: 0x00073CE0
		public static Attachment CreateAttachmentFromString(string content, string name)
		{
			Attachment attachment = new Attachment();
			attachment.SetContentFromString(content, null, string.Empty);
			attachment.Name = name;
			return attachment;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x00075B08 File Offset: 0x00073D08
		public static Attachment CreateAttachmentFromString(string content, string name, Encoding contentEncoding, string mediaType)
		{
			Attachment attachment = new Attachment();
			attachment.SetContentFromString(content, contentEncoding, mediaType);
			attachment.Name = name;
			return attachment;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x00075B2C File Offset: 0x00073D2C
		public static Attachment CreateAttachmentFromString(string content, ContentType contentType)
		{
			Attachment attachment = new Attachment();
			attachment.SetContentFromString(content, contentType);
			attachment.Name = contentType.Name;
			return attachment;
		}

		// Token: 0x04001754 RID: 5972
		private string name;

		// Token: 0x04001755 RID: 5973
		private Encoding nameEncoding;
	}
}
