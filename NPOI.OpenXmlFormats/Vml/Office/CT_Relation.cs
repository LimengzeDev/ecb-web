using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E8 RID: 1512
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Relation
	{
		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06003D6B RID: 15723 RVA: 0x0009058E File Offset: 0x0008E78E
		// (set) Token: 0x06003D6C RID: 15724 RVA: 0x00090596 File Offset: 0x0008E796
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

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x06003D6D RID: 15725 RVA: 0x0009059F File Offset: 0x0008E79F
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x06003D6E RID: 15726 RVA: 0x000905AD File Offset: 0x0008E7AD
		// (set) Token: 0x06003D6F RID: 15727 RVA: 0x000905B5 File Offset: 0x0008E7B5
		[XmlAttribute]
		public string idsrc
		{
			get
			{
				return this.idsrcField;
			}
			set
			{
				this.idsrcField = value;
			}
		}

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x06003D70 RID: 15728 RVA: 0x000905BE File Offset: 0x0008E7BE
		// (set) Token: 0x06003D71 RID: 15729 RVA: 0x000905C6 File Offset: 0x0008E7C6
		[XmlAttribute]
		public string iddest
		{
			get
			{
				return this.iddestField;
			}
			set
			{
				this.iddestField = value;
			}
		}

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x06003D72 RID: 15730 RVA: 0x000905CF File Offset: 0x0008E7CF
		// (set) Token: 0x06003D73 RID: 15731 RVA: 0x000905D7 File Offset: 0x0008E7D7
		[XmlAttribute]
		public string idcntr
		{
			get
			{
				return this.idcntrField;
			}
			set
			{
				this.idcntrField = value;
			}
		}

		// Token: 0x040026BA RID: 9914
		private ST_Ext extField;

		// Token: 0x040026BB RID: 9915
		private string idsrcField;

		// Token: 0x040026BC RID: 9916
		private string iddestField;

		// Token: 0x040026BD RID: 9917
		private string idcntrField;
	}
}
