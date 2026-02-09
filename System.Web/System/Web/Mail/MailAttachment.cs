using System;
using System.IO;

namespace System.Web.Mail
{
	// Token: 0x0200011A RID: 282
	[Obsolete("The recommended alternative is System.Net.Mail.Attachment. http://go.microsoft.com/fwlink/?linkid=14202")]
	public class MailAttachment
	{
		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00030964 File Offset: 0x0002EB64
		public string Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0003096C File Offset: 0x0002EB6C
		public MailEncoding Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00030974 File Offset: 0x0002EB74
		public MailAttachment(string filename)
		{
			this._filename = filename;
			this._encoding = MailEncoding.Base64;
			this.VerifyFile();
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x00030990 File Offset: 0x0002EB90
		public MailAttachment(string filename, MailEncoding encoding)
		{
			this._filename = filename;
			this._encoding = encoding;
			this.VerifyFile();
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000309AC File Offset: 0x0002EBAC
		private void VerifyFile()
		{
			try
			{
				File.Open(this._filename, FileMode.Open, FileAccess.Read, FileShare.Read).Close();
			}
			catch
			{
				throw new HttpException(SR.GetString("Bad_attachment", new object[]
				{
					this._filename
				}));
			}
		}

		// Token: 0x040013C9 RID: 5065
		private string _filename;

		// Token: 0x040013CA RID: 5066
		private MailEncoding _encoding;
	}
}
