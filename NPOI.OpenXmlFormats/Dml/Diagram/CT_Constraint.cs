using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000059 RID: 89
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_Constraint
	{
		// Token: 0x06000386 RID: 902 RVA: 0x0000A338 File Offset: 0x00008538
		public CT_Constraint()
		{
			this.refPtTypeField = new List<ST_ElementType>();
			this.ptTypeField = new List<ST_ElementType>();
			this.forField = ST_ConstraintRelationship.self;
			this.forNameField = "";
			ST_ElementType[] collection = new ST_ElementType[1];
			this.ptTypeField = new List<ST_ElementType>(collection);
			this.refTypeField = ST_ConstraintType.none;
			this.refForField = ST_ConstraintRelationship.self;
			this.refForNameField = "";
			ST_ElementType[] collection2 = new ST_ElementType[1];
			this.refPtTypeField = new List<ST_ElementType>(collection2);
			this.opField = ST_BoolOperator.none;
			this.valField = 0.0;
			this.factField = 1.0;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0000A3D7 File Offset: 0x000085D7
		// (set) Token: 0x06000388 RID: 904 RVA: 0x0000A3DF File Offset: 0x000085DF
		[XmlElement(Order = 0)]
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

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0000A3E8 File Offset: 0x000085E8
		// (set) Token: 0x0600038A RID: 906 RVA: 0x0000A3F0 File Offset: 0x000085F0
		[XmlAttribute]
		public ST_ConstraintType type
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

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0000A3F9 File Offset: 0x000085F9
		// (set) Token: 0x0600038C RID: 908 RVA: 0x0000A401 File Offset: 0x00008601
		[DefaultValue(ST_ConstraintRelationship.self)]
		[XmlAttribute]
		public ST_ConstraintRelationship @for
		{
			get
			{
				return this.forField;
			}
			set
			{
				this.forField = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0000A40A File Offset: 0x0000860A
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0000A412 File Offset: 0x00008612
		[XmlAttribute]
		[DefaultValue("")]
		public string forName
		{
			get
			{
				return this.forNameField;
			}
			set
			{
				this.forNameField = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000A41B File Offset: 0x0000861B
		// (set) Token: 0x06000390 RID: 912 RVA: 0x0000A423 File Offset: 0x00008623
		[XmlAttribute]
		public List<ST_ElementType> ptType
		{
			get
			{
				return this.ptTypeField;
			}
			set
			{
				this.ptTypeField = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0000A42C File Offset: 0x0000862C
		// (set) Token: 0x06000392 RID: 914 RVA: 0x0000A434 File Offset: 0x00008634
		[DefaultValue(ST_ConstraintType.none)]
		[XmlAttribute]
		public ST_ConstraintType refType
		{
			get
			{
				return this.refTypeField;
			}
			set
			{
				this.refTypeField = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000393 RID: 915 RVA: 0x0000A43D File Offset: 0x0000863D
		// (set) Token: 0x06000394 RID: 916 RVA: 0x0000A445 File Offset: 0x00008645
		[DefaultValue(ST_ConstraintRelationship.self)]
		[XmlAttribute]
		public ST_ConstraintRelationship refFor
		{
			get
			{
				return this.refForField;
			}
			set
			{
				this.refForField = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0000A44E File Offset: 0x0000864E
		// (set) Token: 0x06000396 RID: 918 RVA: 0x0000A456 File Offset: 0x00008656
		[DefaultValue("")]
		[XmlAttribute]
		public string refForName
		{
			get
			{
				return this.refForNameField;
			}
			set
			{
				this.refForNameField = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0000A45F File Offset: 0x0000865F
		// (set) Token: 0x06000398 RID: 920 RVA: 0x0000A467 File Offset: 0x00008667
		[XmlAttribute]
		public List<ST_ElementType> refPtType
		{
			get
			{
				return this.refPtTypeField;
			}
			set
			{
				this.refPtTypeField = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0000A470 File Offset: 0x00008670
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0000A478 File Offset: 0x00008678
		[XmlAttribute]
		[DefaultValue(ST_BoolOperator.none)]
		public ST_BoolOperator op
		{
			get
			{
				return this.opField;
			}
			set
			{
				this.opField = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0000A481 File Offset: 0x00008681
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0000A489 File Offset: 0x00008689
		[XmlAttribute]
		[DefaultValue(0.0)]
		public double val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000A492 File Offset: 0x00008692
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0000A49A File Offset: 0x0000869A
		[XmlAttribute]
		[DefaultValue(1.0)]
		public double fact
		{
			get
			{
				return this.factField;
			}
			set
			{
				this.factField = value;
			}
		}

		// Token: 0x040001DF RID: 479
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040001E0 RID: 480
		private ST_ConstraintType typeField;

		// Token: 0x040001E1 RID: 481
		private ST_ConstraintRelationship forField;

		// Token: 0x040001E2 RID: 482
		private string forNameField;

		// Token: 0x040001E3 RID: 483
		private List<ST_ElementType> ptTypeField;

		// Token: 0x040001E4 RID: 484
		private ST_ConstraintType refTypeField;

		// Token: 0x040001E5 RID: 485
		private ST_ConstraintRelationship refForField;

		// Token: 0x040001E6 RID: 486
		private string refForNameField;

		// Token: 0x040001E7 RID: 487
		private List<ST_ElementType> refPtTypeField;

		// Token: 0x040001E8 RID: 488
		private ST_BoolOperator opField;

		// Token: 0x040001E9 RID: 489
		private double valField;

		// Token: 0x040001EA RID: 490
		private double factField;
	}
}
