using System;
using System.Collections;
using System.Text;

namespace System.Web.Mail
{
	// Token: 0x0200011B RID: 283
	[Obsolete("The recommended alternative is System.Net.Mail.MailMessage. http://go.microsoft.com/fwlink/?linkid=14202")]
	public class MailMessage
	{
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x00030A00 File Offset: 0x0002EC00
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x00030A08 File Offset: 0x0002EC08
		public string From
		{
			get
			{
				return this.from;
			}
			set
			{
				this.from = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x00030A11 File Offset: 0x0002EC11
		// (set) Token: 0x0600115C RID: 4444 RVA: 0x00030A19 File Offset: 0x0002EC19
		public string To
		{
			get
			{
				return this.to;
			}
			set
			{
				this.to = value;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x00030A22 File Offset: 0x0002EC22
		// (set) Token: 0x0600115E RID: 4446 RVA: 0x00030A2A File Offset: 0x0002EC2A
		public string Cc
		{
			get
			{
				return this.cc;
			}
			set
			{
				this.cc = value;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x00030A33 File Offset: 0x0002EC33
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x00030A3B File Offset: 0x0002EC3B
		public string Bcc
		{
			get
			{
				return this.bcc;
			}
			set
			{
				this.bcc = value;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x00030A44 File Offset: 0x0002EC44
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x00030A4C File Offset: 0x0002EC4C
		public string Subject
		{
			get
			{
				return this.subject;
			}
			set
			{
				this.subject = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x00030A55 File Offset: 0x0002EC55
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x00030A5D File Offset: 0x0002EC5D
		public MailPriority Priority
		{
			get
			{
				return this.priority;
			}
			set
			{
				this.priority = value;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x00030A66 File Offset: 0x0002EC66
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x00030A6E File Offset: 0x0002EC6E
		public string UrlContentBase
		{
			get
			{
				return this.urlContentBase;
			}
			set
			{
				this.urlContentBase = value;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x00030A77 File Offset: 0x0002EC77
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x00030A7F File Offset: 0x0002EC7F
		public string UrlContentLocation
		{
			get
			{
				return this.urlContentLocation;
			}
			set
			{
				this.urlContentLocation = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x00030A88 File Offset: 0x0002EC88
		// (set) Token: 0x0600116A RID: 4458 RVA: 0x00030A90 File Offset: 0x0002EC90
		public string Body
		{
			get
			{
				return this.body;
			}
			set
			{
				this.body = value;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x00030A99 File Offset: 0x0002EC99
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x00030AA1 File Offset: 0x0002ECA1
		public MailFormat BodyFormat
		{
			get
			{
				return this.bodyFormat;
			}
			set
			{
				this.bodyFormat = value;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x00030AAA File Offset: 0x0002ECAA
		// (set) Token: 0x0600116E RID: 4462 RVA: 0x00030AB2 File Offset: 0x0002ECB2
		public Encoding BodyEncoding
		{
			get
			{
				return this.bodyEncoding;
			}
			set
			{
				this.bodyEncoding = value;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x00030ABB File Offset: 0x0002ECBB
		public IDictionary Headers
		{
			get
			{
				return this._headers;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x00030AC3 File Offset: 0x0002ECC3
		public IDictionary Fields
		{
			get
			{
				return this._fields;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x00030ACB File Offset: 0x0002ECCB
		public IList Attachments
		{
			get
			{
				return this._attachments;
			}
		}

		// Token: 0x040013CB RID: 5067
		private Hashtable _headers = new Hashtable();

		// Token: 0x040013CC RID: 5068
		private Hashtable _fields = new Hashtable();

		// Token: 0x040013CD RID: 5069
		private ArrayList _attachments = new ArrayList();

		// Token: 0x040013CE RID: 5070
		private string from;

		// Token: 0x040013CF RID: 5071
		private string to;

		// Token: 0x040013D0 RID: 5072
		private string cc;

		// Token: 0x040013D1 RID: 5073
		private string bcc;

		// Token: 0x040013D2 RID: 5074
		private string subject;

		// Token: 0x040013D3 RID: 5075
		private MailPriority priority;

		// Token: 0x040013D4 RID: 5076
		private string urlContentBase;

		// Token: 0x040013D5 RID: 5077
		private string urlContentLocation;

		// Token: 0x040013D6 RID: 5078
		private string body;

		// Token: 0x040013D7 RID: 5079
		private MailFormat bodyFormat;

		// Token: 0x040013D8 RID: 5080
		private Encoding bodyEncoding = Encoding.Default;
	}
}
