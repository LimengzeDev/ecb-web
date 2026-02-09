using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F0 RID: 1520
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_ClipPath
	{
		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x06003DF0 RID: 15856 RVA: 0x00090A07 File Offset: 0x0008EC07
		// (set) Token: 0x06003DF1 RID: 15857 RVA: 0x00090A0F File Offset: 0x0008EC0F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x04002706 RID: 9990
		private string vField;
	}
}
