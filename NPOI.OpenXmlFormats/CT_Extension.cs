using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000555 RID: 1365
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Extension
	{
		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x00085FD9 File Offset: 0x000841D9
		// (set) Token: 0x06003639 RID: 13881 RVA: 0x00085FE1 File Offset: 0x000841E1
		[XmlAnyElement]
		public XmlElement Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x00085FEA File Offset: 0x000841EA
		// (set) Token: 0x0600363B RID: 13883 RVA: 0x00085FF2 File Offset: 0x000841F2
		[XmlAttribute(DataType = "token")]
		public string uri
		{
			get
			{
				return this.uriField;
			}
			set
			{
				this.uriField = value;
			}
		}

		// Token: 0x0400227D RID: 8829
		private XmlElement anyField;

		// Token: 0x0400227E RID: 8830
		private string uriField;
	}
}
