using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000046 RID: 70
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot("dataModel", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DataModel
	{
		// Token: 0x06000301 RID: 769 RVA: 0x00009C82 File Offset: 0x00007E82
		public CT_DataModel()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.wholeField = new CT_WholeE2oFormatting();
			this.bgField = new CT_BackgroundFormatting();
			this.cxnLstField = new List<CT_Cxn>();
			this.ptLstField = new List<CT_Pt>();
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00009CC1 File Offset: 0x00007EC1
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00009CC9 File Offset: 0x00007EC9
		[XmlArray(Order = 0)]
		[XmlArrayItem("pt", IsNullable = false)]
		public List<CT_Pt> ptLst
		{
			get
			{
				return this.ptLstField;
			}
			set
			{
				this.ptLstField = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00009CD2 File Offset: 0x00007ED2
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00009CDA File Offset: 0x00007EDA
		[XmlArray(Order = 1)]
		[XmlArrayItem("cxn", IsNullable = false)]
		public List<CT_Cxn> cxnLst
		{
			get
			{
				return this.cxnLstField;
			}
			set
			{
				this.cxnLstField = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00009CE3 File Offset: 0x00007EE3
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00009CEB File Offset: 0x00007EEB
		[XmlElement(Order = 2)]
		public CT_BackgroundFormatting bg
		{
			get
			{
				return this.bgField;
			}
			set
			{
				this.bgField = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00009CF4 File Offset: 0x00007EF4
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00009CFC File Offset: 0x00007EFC
		[XmlElement(Order = 3)]
		public CT_WholeE2oFormatting whole
		{
			get
			{
				return this.wholeField;
			}
			set
			{
				this.wholeField = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00009D05 File Offset: 0x00007F05
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00009D0D File Offset: 0x00007F0D
		[XmlElement(Order = 4)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04000155 RID: 341
		private List<CT_Pt> ptLstField;

		// Token: 0x04000156 RID: 342
		private List<CT_Cxn> cxnLstField;

		// Token: 0x04000157 RID: 343
		private CT_BackgroundFormatting bgField;

		// Token: 0x04000158 RID: 344
		private CT_WholeE2oFormatting wholeField;

		// Token: 0x04000159 RID: 345
		private CT_OfficeArtExtensionList extLstField;
	}
}
