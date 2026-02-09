using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000490 RID: 1168
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_NameOrCorporateType
	{
		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x00077417 File Offset: 0x00075617
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x0007741F File Offset: 0x0007561F
		[XmlElement("Corporate", typeof(string))]
		[XmlElement("NameList", typeof(CT_NameListType))]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x04001D73 RID: 7539
		private object itemField;
	}
}
