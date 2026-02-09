using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000082 RID: 130
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_StyleLabel
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x0000B3E5 File Offset: 0x000095E5
		public CT_StyleLabel()
		{
			this.txPrField = new CT_TextProps();
			this.scene3dField = new CT_Scene3D();
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000B403 File Offset: 0x00009603
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0000B40B File Offset: 0x0000960B
		[XmlElement(Order = 0)]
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

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0000B414 File Offset: 0x00009614
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0000B41C File Offset: 0x0000961C
		[XmlElement(Order = 1)]
		public CT_Shape3D sp3d
		{
			get
			{
				return this.sp3dField;
			}
			set
			{
				this.sp3dField = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0000B425 File Offset: 0x00009625
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0000B42D File Offset: 0x0000962D
		[XmlElement(Order = 2)]
		public CT_TextProps txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0000B436 File Offset: 0x00009636
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0000B43E File Offset: 0x0000963E
		[XmlElement(Order = 3)]
		public CT_ShapeStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0000B447 File Offset: 0x00009647
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0000B44F File Offset: 0x0000964F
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

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0000B458 File Offset: 0x00009658
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0000B460 File Offset: 0x00009660
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04000303 RID: 771
		private CT_Scene3D scene3dField;

		// Token: 0x04000304 RID: 772
		private CT_Shape3D sp3dField;

		// Token: 0x04000305 RID: 773
		private CT_TextProps txPrField;

		// Token: 0x04000306 RID: 774
		private CT_ShapeStyle styleField;

		// Token: 0x04000307 RID: 775
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000308 RID: 776
		private string nameField;
	}
}
