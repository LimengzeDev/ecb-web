using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000551 RID: 1361
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CalcCell
	{
		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x00085CB1 File Offset: 0x00083EB1
		// (set) Token: 0x060035E7 RID: 13799 RVA: 0x00085CB9 File Offset: 0x00083EB9
		[XmlAttribute]
		public string r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060035E8 RID: 13800 RVA: 0x00085CC2 File Offset: 0x00083EC2
		// (set) Token: 0x060035E9 RID: 13801 RVA: 0x00085CCA File Offset: 0x00083ECA
		[XmlAttribute]
		[DefaultValue(0)]
		public int i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x060035EA RID: 13802 RVA: 0x00085CD3 File Offset: 0x00083ED3
		// (set) Token: 0x060035EB RID: 13803 RVA: 0x00085CDB File Offset: 0x00083EDB
		[XmlIgnore]
		public bool iSpecified
		{
			get
			{
				return this.iSpecifiedField;
			}
			set
			{
				this.iSpecifiedField = value;
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x060035EC RID: 13804 RVA: 0x00085CE4 File Offset: 0x00083EE4
		// (set) Token: 0x060035ED RID: 13805 RVA: 0x00085CEC File Offset: 0x00083EEC
		[DefaultValue(false)]
		[XmlAttribute]
		public bool s
		{
			get
			{
				return this.sField;
			}
			set
			{
				this.sField = value;
			}
		}

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x060035EE RID: 13806 RVA: 0x00085CF5 File Offset: 0x00083EF5
		// (set) Token: 0x060035EF RID: 13807 RVA: 0x00085CFD File Offset: 0x00083EFD
		[DefaultValue(false)]
		[XmlAttribute]
		public bool l
		{
			get
			{
				return this.lField;
			}
			set
			{
				this.lField = value;
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x060035F0 RID: 13808 RVA: 0x00085D06 File Offset: 0x00083F06
		// (set) Token: 0x060035F1 RID: 13809 RVA: 0x00085D0E File Offset: 0x00083F0E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x060035F2 RID: 13810 RVA: 0x00085D17 File Offset: 0x00083F17
		// (set) Token: 0x060035F3 RID: 13811 RVA: 0x00085D1F File Offset: 0x00083F1F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool a
		{
			get
			{
				return this.aField;
			}
			set
			{
				this.aField = value;
			}
		}

		// Token: 0x04002256 RID: 8790
		private string rField = "";

		// Token: 0x04002257 RID: 8791
		private int iField;

		// Token: 0x04002258 RID: 8792
		private bool sField;

		// Token: 0x04002259 RID: 8793
		private bool lField;

		// Token: 0x0400225A RID: 8794
		private bool tField;

		// Token: 0x0400225B RID: 8795
		private bool aField;

		// Token: 0x0400225C RID: 8796
		private bool iSpecifiedField;
	}
}
