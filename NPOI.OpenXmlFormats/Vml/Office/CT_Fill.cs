using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F1 RID: 1521
	[DesignerCategory("code")]
	[XmlRoot("CT_Fill", Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[XmlType(TypeName = "CT_Fill", Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_Fill
	{
		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x00090A20 File Offset: 0x0008EC20
		// (set) Token: 0x06003DF4 RID: 15860 RVA: 0x00090A28 File Offset: 0x0008EC28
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

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06003DF5 RID: 15861 RVA: 0x00090A31 File Offset: 0x0008EC31
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x00090A3F File Offset: 0x0008EC3F
		// (set) Token: 0x06003DF7 RID: 15863 RVA: 0x00090A47 File Offset: 0x0008EC47
		[XmlAttribute]
		public ST_FillType1 type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x00090A50 File Offset: 0x0008EC50
		// (set) Token: 0x06003DF9 RID: 15865 RVA: 0x00090A58 File Offset: 0x0008EC58
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x04002707 RID: 9991
		private ST_Ext extField;

		// Token: 0x04002708 RID: 9992
		private ST_FillType1 typeField;

		// Token: 0x04002709 RID: 9993
		private bool typeFieldSpecified;
	}
}
