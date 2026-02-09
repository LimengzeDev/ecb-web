using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200048F RID: 1167
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PersonType
	{
		// Token: 0x06002DE8 RID: 11752 RVA: 0x000773BB File Offset: 0x000755BB
		public CT_PersonType()
		{
			this.middleField = new List<string>();
			this.firstField = new List<string>();
			this.lastField = new List<string>();
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x000773E4 File Offset: 0x000755E4
		// (set) Token: 0x06002DEA RID: 11754 RVA: 0x000773EC File Offset: 0x000755EC
		[XmlElement("Last")]
		public List<string> Last
		{
			get
			{
				return this.lastField;
			}
			set
			{
				this.lastField = value;
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x000773F5 File Offset: 0x000755F5
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x000773FD File Offset: 0x000755FD
		[XmlElement("First")]
		public List<string> First
		{
			get
			{
				return this.firstField;
			}
			set
			{
				this.firstField = value;
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x00077406 File Offset: 0x00075606
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x0007740E File Offset: 0x0007560E
		[XmlElement("Middle")]
		public List<string> Middle
		{
			get
			{
				return this.middleField;
			}
			set
			{
				this.middleField = value;
			}
		}

		// Token: 0x04001D70 RID: 7536
		private List<string> lastField;

		// Token: 0x04001D71 RID: 7537
		private List<string> firstField;

		// Token: 0x04001D72 RID: 7538
		private List<string> middleField;
	}
}
