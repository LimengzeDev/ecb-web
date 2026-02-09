using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D9 RID: 1497
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_ColorMru
	{
		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x0008F5D3 File Offset: 0x0008D7D3
		// (set) Token: 0x06003CBD RID: 15549 RVA: 0x0008F5DB File Offset: 0x0008D7DB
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

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x0008F5E4 File Offset: 0x0008D7E4
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06003CBF RID: 15551 RVA: 0x0008F5F2 File Offset: 0x0008D7F2
		// (set) Token: 0x06003CC0 RID: 15552 RVA: 0x0008F5FA File Offset: 0x0008D7FA
		[XmlAttribute]
		public string colors
		{
			get
			{
				return this.colorsField;
			}
			set
			{
				this.colorsField = value;
			}
		}

		// Token: 0x0400266C RID: 9836
		private ST_Ext extField;

		// Token: 0x0400266D RID: 9837
		private string colorsField;
	}
}
