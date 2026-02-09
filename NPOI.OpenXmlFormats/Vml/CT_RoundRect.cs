using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C8 RID: 1480
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_RoundRect
	{
		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x06003BBA RID: 15290 RVA: 0x0008E9CB File Offset: 0x0008CBCB
		// (set) Token: 0x06003BBB RID: 15291 RVA: 0x0008E9D3 File Offset: 0x0008CBD3
		[XmlAttribute]
		public string arcsize
		{
			get
			{
				return this.arcsizeField;
			}
			set
			{
				this.arcsizeField = value;
			}
		}

		// Token: 0x0400259C RID: 9628
		private string arcsizeField;
	}
}
