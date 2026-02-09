using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200007F RID: 127
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot("styleDef", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_StyleDefinition
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x0000B288 File Offset: 0x00009488
		public CT_StyleDefinition()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.styleLblField = new List<CT_StyleLabel>();
			this.scene3dField = new CT_Scene3D();
			this.catLstField = new List<CT_SDCategory>();
			this.descField = new List<CT_SDDescription>();
			this.titleField = new List<CT_SDName>();
			this.uniqueIdField = "";
			this.minVerField = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0000B2F3 File Offset: 0x000094F3
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x0000B2FB File Offset: 0x000094FB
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

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0000B304 File Offset: 0x00009504
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x0000B30C File Offset: 0x0000950C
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

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0000B315 File Offset: 0x00009515
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x0000B31D File Offset: 0x0000951D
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

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0000B326 File Offset: 0x00009526
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0000B32E File Offset: 0x0000952E
		[XmlElement(Order = 3)]
		public CT_Scene3D scene3d
		{
			get
			{
				return this.scene3dField;
			}
			set
			{
				this.scene3dField = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0000B337 File Offset: 0x00009537
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0000B33F File Offset: 0x0000953F
		[XmlElement("styleLbl", Order = 4)]
		public List<CT_StyleLabel> styleLbl
		{
			get
			{
				return this.styleLblField;
			}
			set
			{
				this.styleLblField = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0000B348 File Offset: 0x00009548
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0000B350 File Offset: 0x00009550
		[XmlElement(Order = 5)]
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

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000B359 File Offset: 0x00009559
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0000B361 File Offset: 0x00009561
		[XmlAttribute]
		[DefaultValue("")]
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

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0000B36A File Offset: 0x0000956A
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0000B372 File Offset: 0x00009572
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

		// Token: 0x040002F7 RID: 759
		private List<CT_SDName> titleField;

		// Token: 0x040002F8 RID: 760
		private List<CT_SDDescription> descField;

		// Token: 0x040002F9 RID: 761
		private List<CT_SDCategory> catLstField;

		// Token: 0x040002FA RID: 762
		private CT_Scene3D scene3dField;

		// Token: 0x040002FB RID: 763
		private List<CT_StyleLabel> styleLblField;

		// Token: 0x040002FC RID: 764
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040002FD RID: 765
		private string uniqueIdField;

		// Token: 0x040002FE RID: 766
		private string minVerField;
	}
}
