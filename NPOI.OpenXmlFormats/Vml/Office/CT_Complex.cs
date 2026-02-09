using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005EE RID: 1518
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Complex
	{
		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x000906EF File Offset: 0x0008E8EF
		// (set) Token: 0x06003D95 RID: 15765 RVA: 0x000906F7 File Offset: 0x0008E8F7
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public ST_Ext ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06003D96 RID: 15766 RVA: 0x00090700 File Offset: 0x0008E900
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x040026DA RID: 9946
		private ST_Ext extField;
	}
}
