using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005DA RID: 1498
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_ColorMenu
	{
		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x0008F60B File Offset: 0x0008D80B
		// (set) Token: 0x06003CC3 RID: 15555 RVA: 0x0008F613 File Offset: 0x0008D813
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

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x0008F61C File Offset: 0x0008D81C
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x0008F62A File Offset: 0x0008D82A
		// (set) Token: 0x06003CC6 RID: 15558 RVA: 0x0008F632 File Offset: 0x0008D832
		[XmlAttribute]
		public string strokecolor
		{
			get
			{
				return this.strokecolorField;
			}
			set
			{
				this.strokecolorField = value;
			}
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x0008F63B File Offset: 0x0008D83B
		// (set) Token: 0x06003CC8 RID: 15560 RVA: 0x0008F643 File Offset: 0x0008D843
		[XmlAttribute]
		public string fillcolor
		{
			get
			{
				return this.fillcolorField;
			}
			set
			{
				this.fillcolorField = value;
			}
		}

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x0008F64C File Offset: 0x0008D84C
		// (set) Token: 0x06003CCA RID: 15562 RVA: 0x0008F654 File Offset: 0x0008D854
		[XmlAttribute]
		public string shadowcolor
		{
			get
			{
				return this.shadowcolorField;
			}
			set
			{
				this.shadowcolorField = value;
			}
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06003CCB RID: 15563 RVA: 0x0008F65D File Offset: 0x0008D85D
		// (set) Token: 0x06003CCC RID: 15564 RVA: 0x0008F665 File Offset: 0x0008D865
		[XmlAttribute]
		public string extrusioncolor
		{
			get
			{
				return this.extrusioncolorField;
			}
			set
			{
				this.extrusioncolorField = value;
			}
		}

		// Token: 0x0400266E RID: 9838
		private ST_Ext extField;

		// Token: 0x0400266F RID: 9839
		private string strokecolorField;

		// Token: 0x04002670 RID: 9840
		private string fillcolorField;

		// Token: 0x04002671 RID: 9841
		private string shadowcolorField;

		// Token: 0x04002672 RID: 9842
		private string extrusioncolorField;
	}
}
