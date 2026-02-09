using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200024C RID: 588
	[GeneratedCode("System.Xml", "4.8.3761.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://tempuri.org/")]
	[DebuggerStepThrough]
	[Serializable]
	public class MOBody
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x001590FD File Offset: 0x001572FD
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x00159105 File Offset: 0x00157305
		public string total_num
		{
			get
			{
				return this.total_numField;
			}
			set
			{
				this.total_numField = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x0015910E File Offset: 0x0015730E
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x00159116 File Offset: 0x00157316
		public string this_num
		{
			get
			{
				return this.this_numField;
			}
			set
			{
				this.this_numField = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x0015911F File Offset: 0x0015731F
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x00159127 File Offset: 0x00157327
		public string recvtel
		{
			get
			{
				return this.recvtelField;
			}
			set
			{
				this.recvtelField = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x00159130 File Offset: 0x00157330
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x00159138 File Offset: 0x00157338
		public string sender
		{
			get
			{
				return this.senderField;
			}
			set
			{
				this.senderField = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x00159141 File Offset: 0x00157341
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x00159149 File Offset: 0x00157349
		public string content
		{
			get
			{
				return this.contentField;
			}
			set
			{
				this.contentField = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x00159152 File Offset: 0x00157352
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x0015915A File Offset: 0x0015735A
		public string recdate
		{
			get
			{
				return this.recdateField;
			}
			set
			{
				this.recdateField = value;
			}
		}

		// Token: 0x040020D8 RID: 8408
		private string total_numField;

		// Token: 0x040020D9 RID: 8409
		private string this_numField;

		// Token: 0x040020DA RID: 8410
		private string recvtelField;

		// Token: 0x040020DB RID: 8411
		private string senderField;

		// Token: 0x040020DC RID: 8412
		private string contentField;

		// Token: 0x040020DD RID: 8413
		private string recdateField;
	}
}
