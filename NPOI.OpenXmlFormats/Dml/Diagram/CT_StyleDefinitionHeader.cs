using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000085 RID: 133
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot("styleDefHdr", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[Serializable]
	public class CT_StyleDefinitionHeader
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x0000B4C8 File Offset: 0x000096C8
		public CT_StyleDefinitionHeader()
		{
			this.catLstField = new List<CT_SDCategory>();
			this.descField = new List<CT_SDDescription>();
			this.titleField = new List<CT_SDName>();
			this.minVerField = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
			this.resIdField = 0;
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0000B503 File Offset: 0x00009703
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0000B50B File Offset: 0x0000970B
		[XmlElement("title", Order = 0)]
		public List<CT_SDName> title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0000B514 File Offset: 0x00009714
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0000B51C File Offset: 0x0000971C
		[XmlElement("desc", Order = 1)]
		public List<CT_SDDescription> desc
		{
			get
			{
				return this.descField;
			}
			set
			{
				this.descField = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000B525 File Offset: 0x00009725
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0000B52D File Offset: 0x0000972D
		[XmlArray(Order = 2)]
		[XmlArrayItem("cat", IsNullable = false)]
		public List<CT_SDCategory> catLst
		{
			get
			{
				return this.catLstField;
			}
			set
			{
				this.catLstField = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0000B536 File Offset: 0x00009736
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0000B53E File Offset: 0x0000973E
		[XmlElement(Order = 3)]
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

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0000B547 File Offset: 0x00009747
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0000B54F File Offset: 0x0000974F
		[XmlAttribute]
		public string uniqueId
		{
			get
			{
				return this.uniqueIdField;
			}
			set
			{
				this.uniqueIdField = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000B558 File Offset: 0x00009758
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0000B560 File Offset: 0x00009760
		[XmlAttribute]
		[DefaultValue("http://schemas.openxmlformats.org/drawingml/2006/diagram")]
		public string minVer
		{
			get
			{
				return this.minVerField;
			}
			set
			{
				this.minVerField = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000B569 File Offset: 0x00009769
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0000B571 File Offset: 0x00009771
		[DefaultValue(0)]
		[XmlAttribute]
		public int resId
		{
			get
			{
				return this.resIdField;
			}
			set
			{
				this.resIdField = value;
			}
		}

		// Token: 0x0400030D RID: 781
		private List<CT_SDName> titleField;

		// Token: 0x0400030E RID: 782
		private List<CT_SDDescription> descField;

		// Token: 0x0400030F RID: 783
		private List<CT_SDCategory> catLstField;

		// Token: 0x04000310 RID: 784
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000311 RID: 785
		private string uniqueIdField;

		// Token: 0x04000312 RID: 786
		private string minVerField;

		// Token: 0x04000313 RID: 787
		private int resIdField;
	}
}
