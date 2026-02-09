using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005CF RID: 1487
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_Skew
	{
		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06003BF4 RID: 15348 RVA: 0x0008EBBC File Offset: 0x0008CDBC
		// (set) Token: 0x06003BF5 RID: 15349 RVA: 0x0008EBC4 File Offset: 0x0008CDC4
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

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x06003BF6 RID: 15350 RVA: 0x0008EBCD File Offset: 0x0008CDCD
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x0008EBDB File Offset: 0x0008CDDB
		// (set) Token: 0x06003BF8 RID: 15352 RVA: 0x0008EBE3 File Offset: 0x0008CDE3
		[XmlAttribute]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06003BF9 RID: 15353 RVA: 0x0008EBEC File Offset: 0x0008CDEC
		// (set) Token: 0x06003BFA RID: 15354 RVA: 0x0008EBF4 File Offset: 0x0008CDF4
		[XmlAttribute]
		public ST_TrueFalse on
		{
			get
			{
				return this.onField;
			}
			set
			{
				this.onField = value;
			}
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x06003BFB RID: 15355 RVA: 0x0008EBFD File Offset: 0x0008CDFD
		// (set) Token: 0x06003BFC RID: 15356 RVA: 0x0008EC05 File Offset: 0x0008CE05
		[XmlIgnore]
		public bool onSpecified
		{
			get
			{
				return this.onFieldSpecified;
			}
			set
			{
				this.onFieldSpecified = value;
			}
		}

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x06003BFD RID: 15357 RVA: 0x0008EC0E File Offset: 0x0008CE0E
		// (set) Token: 0x06003BFE RID: 15358 RVA: 0x0008EC16 File Offset: 0x0008CE16
		[XmlAttribute]
		public string offset
		{
			get
			{
				return this.offsetField;
			}
			set
			{
				this.offsetField = value;
			}
		}

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x06003BFF RID: 15359 RVA: 0x0008EC1F File Offset: 0x0008CE1F
		// (set) Token: 0x06003C00 RID: 15360 RVA: 0x0008EC27 File Offset: 0x0008CE27
		[XmlAttribute]
		public string origin
		{
			get
			{
				return this.originField;
			}
			set
			{
				this.originField = value;
			}
		}

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x06003C01 RID: 15361 RVA: 0x0008EC30 File Offset: 0x0008CE30
		// (set) Token: 0x06003C02 RID: 15362 RVA: 0x0008EC38 File Offset: 0x0008CE38
		[XmlAttribute]
		public string matrix
		{
			get
			{
				return this.matrixField;
			}
			set
			{
				this.matrixField = value;
			}
		}

		// Token: 0x040025F3 RID: 9715
		private ST_Ext extField;

		// Token: 0x040025F4 RID: 9716
		private string idField;

		// Token: 0x040025F5 RID: 9717
		private ST_TrueFalse onField;

		// Token: 0x040025F6 RID: 9718
		private bool onFieldSpecified;

		// Token: 0x040025F7 RID: 9719
		private string offsetField;

		// Token: 0x040025F8 RID: 9720
		private string originField;

		// Token: 0x040025F9 RID: 9721
		private string matrixField;
	}
}
