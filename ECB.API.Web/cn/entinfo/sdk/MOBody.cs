using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000091 RID: 145
	[XmlType(Namespace = "http://tempuri.org/")]
	[DesignerCategory("code")]
	[GeneratedCode("System.Xml", "4.8.3761.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class MOBody
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0008EE20 File Offset: 0x0008D020
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0008EE38 File Offset: 0x0008D038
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0008EE44 File Offset: 0x0008D044
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0008EE5C File Offset: 0x0008D05C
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0008EE68 File Offset: 0x0008D068
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0008EE80 File Offset: 0x0008D080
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0008EE8C File Offset: 0x0008D08C
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0008EEA4 File Offset: 0x0008D0A4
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0008EEB0 File Offset: 0x0008D0B0
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x0008EEC8 File Offset: 0x0008D0C8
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x0008EED4 File Offset: 0x0008D0D4
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x0008EEEC File Offset: 0x0008D0EC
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

		// Token: 0x0400034F RID: 847
		private string total_numField;

		// Token: 0x04000350 RID: 848
		private string this_numField;

		// Token: 0x04000351 RID: 849
		private string recvtelField;

		// Token: 0x04000352 RID: 850
		private string senderField;

		// Token: 0x04000353 RID: 851
		private string contentField;

		// Token: 0x04000354 RID: 852
		private string recdateField;
	}
}
