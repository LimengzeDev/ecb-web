using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E7 RID: 1511
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_RelationTable
	{
		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06003D65 RID: 15717 RVA: 0x00090556 File Offset: 0x0008E756
		// (set) Token: 0x06003D66 RID: 15718 RVA: 0x0009055E File Offset: 0x0008E75E
		[XmlElement("rel")]
		public List<CT_Relation> rel
		{
			get
			{
				return this.relField;
			}
			set
			{
				this.relField = value;
			}
		}

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x06003D67 RID: 15719 RVA: 0x00090567 File Offset: 0x0008E767
		// (set) Token: 0x06003D68 RID: 15720 RVA: 0x0009056F File Offset: 0x0008E76F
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

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x06003D69 RID: 15721 RVA: 0x00090578 File Offset: 0x0008E778
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x040026B8 RID: 9912
		private List<CT_Relation> relField;

		// Token: 0x040026B9 RID: 9913
		private ST_Ext extField;
	}
}
