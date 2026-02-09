using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000478 RID: 1144
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/customXml", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/customXml")]
	[Serializable]
	public class CT_DatastoreSchemaRef
	{
		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06002D03 RID: 11523 RVA: 0x00076671 File Offset: 0x00074871
		// (set) Token: 0x06002D04 RID: 11524 RVA: 0x00076679 File Offset: 0x00074879
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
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

		// Token: 0x04001CB6 RID: 7350
		private string uriField;
	}
}
