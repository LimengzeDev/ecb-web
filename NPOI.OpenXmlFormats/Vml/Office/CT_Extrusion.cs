using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D1 RID: 1489
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_Extrusion
	{
		// Token: 0x06003C04 RID: 15364 RVA: 0x0008EC49 File Offset: 0x0008CE49
		public CT_Extrusion()
		{
			this.typeField = ST_ExtrusionType.parallel;
			this.renderField = ST_ExtrusionRender.solid;
			this.planeField = ST_ExtrusionPlane.XY;
		}

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x06003C05 RID: 15365 RVA: 0x0008EC66 File Offset: 0x0008CE66
		// (set) Token: 0x06003C06 RID: 15366 RVA: 0x0008EC6E File Offset: 0x0008CE6E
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

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x06003C07 RID: 15367 RVA: 0x0008EC77 File Offset: 0x0008CE77
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x06003C08 RID: 15368 RVA: 0x0008EC85 File Offset: 0x0008CE85
		// (set) Token: 0x06003C09 RID: 15369 RVA: 0x0008EC8D File Offset: 0x0008CE8D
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

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x06003C0A RID: 15370 RVA: 0x0008EC96 File Offset: 0x0008CE96
		// (set) Token: 0x06003C0B RID: 15371 RVA: 0x0008EC9E File Offset: 0x0008CE9E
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

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06003C0C RID: 15372 RVA: 0x0008ECA7 File Offset: 0x0008CEA7
		// (set) Token: 0x06003C0D RID: 15373 RVA: 0x0008ECAF File Offset: 0x0008CEAF
		[DefaultValue(ST_ExtrusionType.parallel)]
		[XmlAttribute]
		public ST_ExtrusionType type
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

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06003C0E RID: 15374 RVA: 0x0008ECB8 File Offset: 0x0008CEB8
		// (set) Token: 0x06003C0F RID: 15375 RVA: 0x0008ECC0 File Offset: 0x0008CEC0
		[XmlAttribute]
		[DefaultValue(ST_ExtrusionRender.solid)]
		public ST_ExtrusionRender render
		{
			get
			{
				return this.renderField;
			}
			set
			{
				this.renderField = value;
			}
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x0008ECC9 File Offset: 0x0008CEC9
		// (set) Token: 0x06003C11 RID: 15377 RVA: 0x0008ECD1 File Offset: 0x0008CED1
		[XmlAttribute]
		public string viewpointorigin
		{
			get
			{
				return this.viewpointoriginField;
			}
			set
			{
				this.viewpointoriginField = value;
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06003C12 RID: 15378 RVA: 0x0008ECDA File Offset: 0x0008CEDA
		// (set) Token: 0x06003C13 RID: 15379 RVA: 0x0008ECE2 File Offset: 0x0008CEE2
		[XmlAttribute]
		public string viewpoint
		{
			get
			{
				return this.viewpointField;
			}
			set
			{
				this.viewpointField = value;
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06003C14 RID: 15380 RVA: 0x0008ECEB File Offset: 0x0008CEEB
		// (set) Token: 0x06003C15 RID: 15381 RVA: 0x0008ECF3 File Offset: 0x0008CEF3
		[DefaultValue(ST_ExtrusionPlane.XY)]
		[XmlAttribute]
		public ST_ExtrusionPlane plane
		{
			get
			{
				return this.planeField;
			}
			set
			{
				this.planeField = value;
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06003C16 RID: 15382 RVA: 0x0008ECFC File Offset: 0x0008CEFC
		// (set) Token: 0x06003C17 RID: 15383 RVA: 0x0008ED04 File Offset: 0x0008CF04
		[XmlAttribute]
		public float skewangle
		{
			get
			{
				return this.skewangleField;
			}
			set
			{
				this.skewangleField = value;
			}
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06003C18 RID: 15384 RVA: 0x0008ED0D File Offset: 0x0008CF0D
		// (set) Token: 0x06003C19 RID: 15385 RVA: 0x0008ED15 File Offset: 0x0008CF15
		[XmlIgnore]
		public bool skewangleSpecified
		{
			get
			{
				return this.skewangleFieldSpecified;
			}
			set
			{
				this.skewangleFieldSpecified = value;
			}
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06003C1A RID: 15386 RVA: 0x0008ED1E File Offset: 0x0008CF1E
		// (set) Token: 0x06003C1B RID: 15387 RVA: 0x0008ED26 File Offset: 0x0008CF26
		[XmlAttribute]
		public string skewamt
		{
			get
			{
				return this.skewamtField;
			}
			set
			{
				this.skewamtField = value;
			}
		}

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x06003C1C RID: 15388 RVA: 0x0008ED2F File Offset: 0x0008CF2F
		// (set) Token: 0x06003C1D RID: 15389 RVA: 0x0008ED37 File Offset: 0x0008CF37
		[XmlAttribute]
		public string foredepth
		{
			get
			{
				return this.foredepthField;
			}
			set
			{
				this.foredepthField = value;
			}
		}

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x06003C1E RID: 15390 RVA: 0x0008ED40 File Offset: 0x0008CF40
		// (set) Token: 0x06003C1F RID: 15391 RVA: 0x0008ED48 File Offset: 0x0008CF48
		[XmlAttribute]
		public string backdepth
		{
			get
			{
				return this.backdepthField;
			}
			set
			{
				this.backdepthField = value;
			}
		}

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x06003C20 RID: 15392 RVA: 0x0008ED51 File Offset: 0x0008CF51
		// (set) Token: 0x06003C21 RID: 15393 RVA: 0x0008ED59 File Offset: 0x0008CF59
		[XmlAttribute]
		public string orientation
		{
			get
			{
				return this.orientationField;
			}
			set
			{
				this.orientationField = value;
			}
		}

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x06003C22 RID: 15394 RVA: 0x0008ED62 File Offset: 0x0008CF62
		// (set) Token: 0x06003C23 RID: 15395 RVA: 0x0008ED6A File Offset: 0x0008CF6A
		[XmlAttribute]
		public float orientationangle
		{
			get
			{
				return this.orientationangleField;
			}
			set
			{
				this.orientationangleField = value;
			}
		}

		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x06003C24 RID: 15396 RVA: 0x0008ED73 File Offset: 0x0008CF73
		// (set) Token: 0x06003C25 RID: 15397 RVA: 0x0008ED7B File Offset: 0x0008CF7B
		[XmlIgnore]
		public bool orientationangleSpecified
		{
			get
			{
				return this.orientationangleFieldSpecified;
			}
			set
			{
				this.orientationangleFieldSpecified = value;
			}
		}

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x06003C26 RID: 15398 RVA: 0x0008ED84 File Offset: 0x0008CF84
		// (set) Token: 0x06003C27 RID: 15399 RVA: 0x0008ED8C File Offset: 0x0008CF8C
		[XmlAttribute]
		public ST_TrueFalse lockrotationcenter
		{
			get
			{
				return this.lockrotationcenterField;
			}
			set
			{
				this.lockrotationcenterField = value;
			}
		}

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x06003C28 RID: 15400 RVA: 0x0008ED95 File Offset: 0x0008CF95
		// (set) Token: 0x06003C29 RID: 15401 RVA: 0x0008ED9D File Offset: 0x0008CF9D
		[XmlIgnore]
		public bool lockrotationcenterSpecified
		{
			get
			{
				return this.lockrotationcenterFieldSpecified;
			}
			set
			{
				this.lockrotationcenterFieldSpecified = value;
			}
		}

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x06003C2A RID: 15402 RVA: 0x0008EDA6 File Offset: 0x0008CFA6
		// (set) Token: 0x06003C2B RID: 15403 RVA: 0x0008EDAE File Offset: 0x0008CFAE
		[XmlAttribute]
		public ST_TrueFalse autorotationcenter
		{
			get
			{
				return this.autorotationcenterField;
			}
			set
			{
				this.autorotationcenterField = value;
			}
		}

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x06003C2C RID: 15404 RVA: 0x0008EDB7 File Offset: 0x0008CFB7
		// (set) Token: 0x06003C2D RID: 15405 RVA: 0x0008EDBF File Offset: 0x0008CFBF
		[XmlIgnore]
		public bool autorotationcenterSpecified
		{
			get
			{
				return this.autorotationcenterFieldSpecified;
			}
			set
			{
				this.autorotationcenterFieldSpecified = value;
			}
		}

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x06003C2E RID: 15406 RVA: 0x0008EDC8 File Offset: 0x0008CFC8
		// (set) Token: 0x06003C2F RID: 15407 RVA: 0x0008EDD0 File Offset: 0x0008CFD0
		[XmlAttribute]
		public string rotationcenter
		{
			get
			{
				return this.rotationcenterField;
			}
			set
			{
				this.rotationcenterField = value;
			}
		}

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x06003C30 RID: 15408 RVA: 0x0008EDD9 File Offset: 0x0008CFD9
		// (set) Token: 0x06003C31 RID: 15409 RVA: 0x0008EDE1 File Offset: 0x0008CFE1
		[XmlAttribute]
		public string rotationangle
		{
			get
			{
				return this.rotationangleField;
			}
			set
			{
				this.rotationangleField = value;
			}
		}

		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x06003C32 RID: 15410 RVA: 0x0008EDEA File Offset: 0x0008CFEA
		// (set) Token: 0x06003C33 RID: 15411 RVA: 0x0008EDF2 File Offset: 0x0008CFF2
		[XmlAttribute]
		public ST_ColorMode colormode
		{
			get
			{
				return this.colormodeField;
			}
			set
			{
				this.colormodeField = value;
			}
		}

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x06003C34 RID: 15412 RVA: 0x0008EDFB File Offset: 0x0008CFFB
		// (set) Token: 0x06003C35 RID: 15413 RVA: 0x0008EE03 File Offset: 0x0008D003
		[XmlIgnore]
		public bool colormodeSpecified
		{
			get
			{
				return this.colormodeFieldSpecified;
			}
			set
			{
				this.colormodeFieldSpecified = value;
			}
		}

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x06003C36 RID: 15414 RVA: 0x0008EE0C File Offset: 0x0008D00C
		// (set) Token: 0x06003C37 RID: 15415 RVA: 0x0008EE14 File Offset: 0x0008D014
		[XmlAttribute]
		public string color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x06003C38 RID: 15416 RVA: 0x0008EE1D File Offset: 0x0008D01D
		// (set) Token: 0x06003C39 RID: 15417 RVA: 0x0008EE25 File Offset: 0x0008D025
		[XmlAttribute]
		public float shininess
		{
			get
			{
				return this.shininessField;
			}
			set
			{
				this.shininessField = value;
			}
		}

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x06003C3A RID: 15418 RVA: 0x0008EE2E File Offset: 0x0008D02E
		// (set) Token: 0x06003C3B RID: 15419 RVA: 0x0008EE36 File Offset: 0x0008D036
		[XmlIgnore]
		public bool shininessSpecified
		{
			get
			{
				return this.shininessFieldSpecified;
			}
			set
			{
				this.shininessFieldSpecified = value;
			}
		}

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x06003C3C RID: 15420 RVA: 0x0008EE3F File Offset: 0x0008D03F
		// (set) Token: 0x06003C3D RID: 15421 RVA: 0x0008EE47 File Offset: 0x0008D047
		[XmlAttribute]
		public string specularity
		{
			get
			{
				return this.specularityField;
			}
			set
			{
				this.specularityField = value;
			}
		}

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x06003C3E RID: 15422 RVA: 0x0008EE50 File Offset: 0x0008D050
		// (set) Token: 0x06003C3F RID: 15423 RVA: 0x0008EE58 File Offset: 0x0008D058
		[XmlAttribute]
		public string diffusity
		{
			get
			{
				return this.diffusityField;
			}
			set
			{
				this.diffusityField = value;
			}
		}

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x06003C40 RID: 15424 RVA: 0x0008EE61 File Offset: 0x0008D061
		// (set) Token: 0x06003C41 RID: 15425 RVA: 0x0008EE69 File Offset: 0x0008D069
		[XmlAttribute]
		public ST_TrueFalse metal
		{
			get
			{
				return this.metalField;
			}
			set
			{
				this.metalField = value;
			}
		}

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x06003C42 RID: 15426 RVA: 0x0008EE72 File Offset: 0x0008D072
		// (set) Token: 0x06003C43 RID: 15427 RVA: 0x0008EE7A File Offset: 0x0008D07A
		[XmlIgnore]
		public bool metalSpecified
		{
			get
			{
				return this.metalFieldSpecified;
			}
			set
			{
				this.metalFieldSpecified = value;
			}
		}

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x06003C44 RID: 15428 RVA: 0x0008EE83 File Offset: 0x0008D083
		// (set) Token: 0x06003C45 RID: 15429 RVA: 0x0008EE8B File Offset: 0x0008D08B
		[XmlAttribute]
		public string edge
		{
			get
			{
				return this.edgeField;
			}
			set
			{
				this.edgeField = value;
			}
		}

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x06003C46 RID: 15430 RVA: 0x0008EE94 File Offset: 0x0008D094
		// (set) Token: 0x06003C47 RID: 15431 RVA: 0x0008EE9C File Offset: 0x0008D09C
		[XmlAttribute]
		public string facet
		{
			get
			{
				return this.facetField;
			}
			set
			{
				this.facetField = value;
			}
		}

		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x06003C48 RID: 15432 RVA: 0x0008EEA5 File Offset: 0x0008D0A5
		// (set) Token: 0x06003C49 RID: 15433 RVA: 0x0008EEAD File Offset: 0x0008D0AD
		[XmlAttribute]
		public ST_TrueFalse lightface
		{
			get
			{
				return this.lightfaceField;
			}
			set
			{
				this.lightfaceField = value;
			}
		}

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x06003C4A RID: 15434 RVA: 0x0008EEB6 File Offset: 0x0008D0B6
		// (set) Token: 0x06003C4B RID: 15435 RVA: 0x0008EEBE File Offset: 0x0008D0BE
		[XmlIgnore]
		public bool lightfaceSpecified
		{
			get
			{
				return this.lightfaceFieldSpecified;
			}
			set
			{
				this.lightfaceFieldSpecified = value;
			}
		}

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06003C4C RID: 15436 RVA: 0x0008EEC7 File Offset: 0x0008D0C7
		// (set) Token: 0x06003C4D RID: 15437 RVA: 0x0008EECF File Offset: 0x0008D0CF
		[XmlAttribute]
		public string brightness
		{
			get
			{
				return this.brightnessField;
			}
			set
			{
				this.brightnessField = value;
			}
		}

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06003C4E RID: 15438 RVA: 0x0008EED8 File Offset: 0x0008D0D8
		// (set) Token: 0x06003C4F RID: 15439 RVA: 0x0008EEE0 File Offset: 0x0008D0E0
		[XmlAttribute]
		public string lightposition
		{
			get
			{
				return this.lightpositionField;
			}
			set
			{
				this.lightpositionField = value;
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06003C50 RID: 15440 RVA: 0x0008EEE9 File Offset: 0x0008D0E9
		// (set) Token: 0x06003C51 RID: 15441 RVA: 0x0008EEF1 File Offset: 0x0008D0F1
		[XmlAttribute]
		public string lightlevel
		{
			get
			{
				return this.lightlevelField;
			}
			set
			{
				this.lightlevelField = value;
			}
		}

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06003C52 RID: 15442 RVA: 0x0008EEFA File Offset: 0x0008D0FA
		// (set) Token: 0x06003C53 RID: 15443 RVA: 0x0008EF02 File Offset: 0x0008D102
		[XmlAttribute]
		public ST_TrueFalse lightharsh
		{
			get
			{
				return this.lightharshField;
			}
			set
			{
				this.lightharshField = value;
			}
		}

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06003C54 RID: 15444 RVA: 0x0008EF0B File Offset: 0x0008D10B
		// (set) Token: 0x06003C55 RID: 15445 RVA: 0x0008EF13 File Offset: 0x0008D113
		[XmlIgnore]
		public bool lightharshSpecified
		{
			get
			{
				return this.lightharshFieldSpecified;
			}
			set
			{
				this.lightharshFieldSpecified = value;
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x06003C56 RID: 15446 RVA: 0x0008EF1C File Offset: 0x0008D11C
		// (set) Token: 0x06003C57 RID: 15447 RVA: 0x0008EF24 File Offset: 0x0008D124
		[XmlAttribute]
		public string lightposition2
		{
			get
			{
				return this.lightposition2Field;
			}
			set
			{
				this.lightposition2Field = value;
			}
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06003C58 RID: 15448 RVA: 0x0008EF2D File Offset: 0x0008D12D
		// (set) Token: 0x06003C59 RID: 15449 RVA: 0x0008EF35 File Offset: 0x0008D135
		[XmlAttribute]
		public string lightlevel2
		{
			get
			{
				return this.lightlevel2Field;
			}
			set
			{
				this.lightlevel2Field = value;
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x06003C5A RID: 15450 RVA: 0x0008EF3E File Offset: 0x0008D13E
		// (set) Token: 0x06003C5B RID: 15451 RVA: 0x0008EF46 File Offset: 0x0008D146
		[XmlAttribute]
		public ST_TrueFalse lightharsh2
		{
			get
			{
				return this.lightharsh2Field;
			}
			set
			{
				this.lightharsh2Field = value;
			}
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06003C5C RID: 15452 RVA: 0x0008EF4F File Offset: 0x0008D14F
		// (set) Token: 0x06003C5D RID: 15453 RVA: 0x0008EF57 File Offset: 0x0008D157
		[XmlIgnore]
		public bool lightharsh2Specified
		{
			get
			{
				return this.lightharsh2FieldSpecified;
			}
			set
			{
				this.lightharsh2FieldSpecified = value;
			}
		}

		// Token: 0x040025FF RID: 9727
		private ST_Ext extField;

		// Token: 0x04002600 RID: 9728
		private ST_TrueFalse onField;

		// Token: 0x04002601 RID: 9729
		private bool onFieldSpecified;

		// Token: 0x04002602 RID: 9730
		private ST_ExtrusionType typeField;

		// Token: 0x04002603 RID: 9731
		private ST_ExtrusionRender renderField;

		// Token: 0x04002604 RID: 9732
		private string viewpointoriginField;

		// Token: 0x04002605 RID: 9733
		private string viewpointField;

		// Token: 0x04002606 RID: 9734
		private ST_ExtrusionPlane planeField;

		// Token: 0x04002607 RID: 9735
		private float skewangleField;

		// Token: 0x04002608 RID: 9736
		private bool skewangleFieldSpecified;

		// Token: 0x04002609 RID: 9737
		private string skewamtField;

		// Token: 0x0400260A RID: 9738
		private string foredepthField;

		// Token: 0x0400260B RID: 9739
		private string backdepthField;

		// Token: 0x0400260C RID: 9740
		private string orientationField;

		// Token: 0x0400260D RID: 9741
		private float orientationangleField;

		// Token: 0x0400260E RID: 9742
		private bool orientationangleFieldSpecified;

		// Token: 0x0400260F RID: 9743
		private ST_TrueFalse lockrotationcenterField;

		// Token: 0x04002610 RID: 9744
		private bool lockrotationcenterFieldSpecified;

		// Token: 0x04002611 RID: 9745
		private ST_TrueFalse autorotationcenterField;

		// Token: 0x04002612 RID: 9746
		private bool autorotationcenterFieldSpecified;

		// Token: 0x04002613 RID: 9747
		private string rotationcenterField;

		// Token: 0x04002614 RID: 9748
		private string rotationangleField;

		// Token: 0x04002615 RID: 9749
		private ST_ColorMode colormodeField;

		// Token: 0x04002616 RID: 9750
		private bool colormodeFieldSpecified;

		// Token: 0x04002617 RID: 9751
		private string colorField;

		// Token: 0x04002618 RID: 9752
		private float shininessField;

		// Token: 0x04002619 RID: 9753
		private bool shininessFieldSpecified;

		// Token: 0x0400261A RID: 9754
		private string specularityField;

		// Token: 0x0400261B RID: 9755
		private string diffusityField;

		// Token: 0x0400261C RID: 9756
		private ST_TrueFalse metalField;

		// Token: 0x0400261D RID: 9757
		private bool metalFieldSpecified;

		// Token: 0x0400261E RID: 9758
		private string edgeField;

		// Token: 0x0400261F RID: 9759
		private string facetField;

		// Token: 0x04002620 RID: 9760
		private ST_TrueFalse lightfaceField;

		// Token: 0x04002621 RID: 9761
		private bool lightfaceFieldSpecified;

		// Token: 0x04002622 RID: 9762
		private string brightnessField;

		// Token: 0x04002623 RID: 9763
		private string lightpositionField;

		// Token: 0x04002624 RID: 9764
		private string lightlevelField;

		// Token: 0x04002625 RID: 9765
		private ST_TrueFalse lightharshField;

		// Token: 0x04002626 RID: 9766
		private bool lightharshFieldSpecified;

		// Token: 0x04002627 RID: 9767
		private string lightposition2Field;

		// Token: 0x04002628 RID: 9768
		private string lightlevel2Field;

		// Token: 0x04002629 RID: 9769
		private ST_TrueFalse lightharsh2Field;

		// Token: 0x0400262A RID: 9770
		private bool lightharsh2FieldSpecified;
	}
}
