using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005CE RID: 1486
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_ShapeDefaults
	{
		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x06003BC8 RID: 15304 RVA: 0x0008EA41 File Offset: 0x0008CC41
		// (set) Token: 0x06003BC9 RID: 15305 RVA: 0x0008EA49 File Offset: 0x0008CC49
		[XmlElement(Namespace = "urn:schemas-microsoft-com:vml")]
		public CT_Fill fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x06003BCA RID: 15306 RVA: 0x0008EA52 File Offset: 0x0008CC52
		// (set) Token: 0x06003BCB RID: 15307 RVA: 0x0008EA5A File Offset: 0x0008CC5A
		[XmlElement(Namespace = "urn:schemas-microsoft-com:vml")]
		public CT_Stroke stroke
		{
			get
			{
				return this.strokeField;
			}
			set
			{
				this.strokeField = value;
			}
		}

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06003BCC RID: 15308 RVA: 0x0008EA63 File Offset: 0x0008CC63
		// (set) Token: 0x06003BCD RID: 15309 RVA: 0x0008EA6B File Offset: 0x0008CC6B
		[XmlElement(Namespace = "urn:schemas-microsoft-com:vml")]
		public CT_Textbox textbox
		{
			get
			{
				return this.textboxField;
			}
			set
			{
				this.textboxField = value;
			}
		}

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06003BCE RID: 15310 RVA: 0x0008EA74 File Offset: 0x0008CC74
		// (set) Token: 0x06003BCF RID: 15311 RVA: 0x0008EA7C File Offset: 0x0008CC7C
		[XmlElement(Namespace = "urn:schemas-microsoft-com:vml")]
		public CT_Shadow shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06003BD0 RID: 15312 RVA: 0x0008EA85 File Offset: 0x0008CC85
		// (set) Token: 0x06003BD1 RID: 15313 RVA: 0x0008EA8D File Offset: 0x0008CC8D
		public CT_Skew skew
		{
			get
			{
				return this.skewField;
			}
			set
			{
				this.skewField = value;
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06003BD2 RID: 15314 RVA: 0x0008EA96 File Offset: 0x0008CC96
		// (set) Token: 0x06003BD3 RID: 15315 RVA: 0x0008EA9E File Offset: 0x0008CC9E
		public CT_Extrusion extrusion
		{
			get
			{
				return this.extrusionField;
			}
			set
			{
				this.extrusionField = value;
			}
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06003BD4 RID: 15316 RVA: 0x0008EAA7 File Offset: 0x0008CCA7
		// (set) Token: 0x06003BD5 RID: 15317 RVA: 0x0008EAAF File Offset: 0x0008CCAF
		public CT_Callout callout
		{
			get
			{
				return this.calloutField;
			}
			set
			{
				this.calloutField = value;
			}
		}

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06003BD6 RID: 15318 RVA: 0x0008EAB8 File Offset: 0x0008CCB8
		// (set) Token: 0x06003BD7 RID: 15319 RVA: 0x0008EAC0 File Offset: 0x0008CCC0
		public CT_Lock @lock
		{
			get
			{
				return this.lockField;
			}
			set
			{
				this.lockField = value;
			}
		}

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x0008EAC9 File Offset: 0x0008CCC9
		// (set) Token: 0x06003BD9 RID: 15321 RVA: 0x0008EAD1 File Offset: 0x0008CCD1
		public CT_ColorMru colormru
		{
			get
			{
				return this.colormruField;
			}
			set
			{
				this.colormruField = value;
			}
		}

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x0008EADA File Offset: 0x0008CCDA
		// (set) Token: 0x06003BDB RID: 15323 RVA: 0x0008EAE2 File Offset: 0x0008CCE2
		public CT_ColorMenu colormenu
		{
			get
			{
				return this.colormenuField;
			}
			set
			{
				this.colormenuField = value;
			}
		}

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x0008EAEB File Offset: 0x0008CCEB
		// (set) Token: 0x06003BDD RID: 15325 RVA: 0x0008EAF3 File Offset: 0x0008CCF3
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

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x0008EAFC File Offset: 0x0008CCFC
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x06003BDF RID: 15327 RVA: 0x0008EB0A File Offset: 0x0008CD0A
		// (set) Token: 0x06003BE0 RID: 15328 RVA: 0x0008EB12 File Offset: 0x0008CD12
		[XmlAttribute(DataType = "integer")]
		public string spidmax
		{
			get
			{
				return this.spidmaxField;
			}
			set
			{
				this.spidmaxField = value;
			}
		}

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x0008EB1B File Offset: 0x0008CD1B
		// (set) Token: 0x06003BE2 RID: 15330 RVA: 0x0008EB23 File Offset: 0x0008CD23
		[XmlAttribute]
		public string style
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

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x0008EB2C File Offset: 0x0008CD2C
		// (set) Token: 0x06003BE4 RID: 15332 RVA: 0x0008EB34 File Offset: 0x0008CD34
		[XmlAttribute("fill")]
		public ST_TrueFalse fill1
		{
			get
			{
				return this.fill1Field;
			}
			set
			{
				this.fill1Field = value;
			}
		}

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x0008EB3D File Offset: 0x0008CD3D
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x0008EB45 File Offset: 0x0008CD45
		[XmlIgnore]
		public bool fill1Specified
		{
			get
			{
				return this.fill1FieldSpecified;
			}
			set
			{
				this.fill1FieldSpecified = value;
			}
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x0008EB4E File Offset: 0x0008CD4E
		// (set) Token: 0x06003BE8 RID: 15336 RVA: 0x0008EB56 File Offset: 0x0008CD56
		[XmlAttribute]
		public string fillcolor
		{
			get
			{
				return this.fillcolorField;
			}
			set
			{
				this.fillcolorField = value;
			}
		}

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x06003BE9 RID: 15337 RVA: 0x0008EB5F File Offset: 0x0008CD5F
		// (set) Token: 0x06003BEA RID: 15338 RVA: 0x0008EB67 File Offset: 0x0008CD67
		[XmlAttribute("stroke")]
		public ST_TrueFalse stroke1
		{
			get
			{
				return this.stroke1Field;
			}
			set
			{
				this.stroke1Field = value;
			}
		}

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x0008EB70 File Offset: 0x0008CD70
		// (set) Token: 0x06003BEC RID: 15340 RVA: 0x0008EB78 File Offset: 0x0008CD78
		[XmlIgnore]
		public bool stroke1Specified
		{
			get
			{
				return this.stroke1FieldSpecified;
			}
			set
			{
				this.stroke1FieldSpecified = value;
			}
		}

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x0008EB81 File Offset: 0x0008CD81
		// (set) Token: 0x06003BEE RID: 15342 RVA: 0x0008EB89 File Offset: 0x0008CD89
		[XmlAttribute]
		public string strokecolor
		{
			get
			{
				return this.strokecolorField;
			}
			set
			{
				this.strokecolorField = value;
			}
		}

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x0008EB92 File Offset: 0x0008CD92
		// (set) Token: 0x06003BF0 RID: 15344 RVA: 0x0008EB9A File Offset: 0x0008CD9A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TrueFalse allowincell
		{
			get
			{
				return this.allowincellField;
			}
			set
			{
				this.allowincellField = value;
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x06003BF1 RID: 15345 RVA: 0x0008EBA3 File Offset: 0x0008CDA3
		// (set) Token: 0x06003BF2 RID: 15346 RVA: 0x0008EBAB File Offset: 0x0008CDAB
		[XmlIgnore]
		public bool allowincellSpecified
		{
			get
			{
				return this.allowincellFieldSpecified;
			}
			set
			{
				this.allowincellFieldSpecified = value;
			}
		}

		// Token: 0x040025DE RID: 9694
		private CT_Fill fillField;

		// Token: 0x040025DF RID: 9695
		private CT_Stroke strokeField;

		// Token: 0x040025E0 RID: 9696
		private CT_Textbox textboxField;

		// Token: 0x040025E1 RID: 9697
		private CT_Shadow shadowField;

		// Token: 0x040025E2 RID: 9698
		private CT_Skew skewField;

		// Token: 0x040025E3 RID: 9699
		private CT_Extrusion extrusionField;

		// Token: 0x040025E4 RID: 9700
		private CT_Callout calloutField;

		// Token: 0x040025E5 RID: 9701
		private CT_Lock lockField;

		// Token: 0x040025E6 RID: 9702
		private CT_ColorMru colormruField;

		// Token: 0x040025E7 RID: 9703
		private CT_ColorMenu colormenuField;

		// Token: 0x040025E8 RID: 9704
		private ST_Ext extField;

		// Token: 0x040025E9 RID: 9705
		private string spidmaxField;

		// Token: 0x040025EA RID: 9706
		private string styleField;

		// Token: 0x040025EB RID: 9707
		private ST_TrueFalse fill1Field;

		// Token: 0x040025EC RID: 9708
		private bool fill1FieldSpecified;

		// Token: 0x040025ED RID: 9709
		private string fillcolorField;

		// Token: 0x040025EE RID: 9710
		private ST_TrueFalse stroke1Field;

		// Token: 0x040025EF RID: 9711
		private bool stroke1FieldSpecified;

		// Token: 0x040025F0 RID: 9712
		private string strokecolorField;

		// Token: 0x040025F1 RID: 9713
		private ST_TrueFalse allowincellField;

		// Token: 0x040025F2 RID: 9714
		private bool allowincellFieldSpecified;
	}
}
