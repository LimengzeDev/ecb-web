using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D6 RID: 1494
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Callout
	{
		// Token: 0x06003C5E RID: 15454 RVA: 0x0008EF60 File Offset: 0x0008D160
		public CT_Callout()
		{
			this.lengthspecifiedField = ST_TrueFalse.f;
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06003C5F RID: 15455 RVA: 0x0008EF6F File Offset: 0x0008D16F
		// (set) Token: 0x06003C60 RID: 15456 RVA: 0x0008EF77 File Offset: 0x0008D177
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

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06003C61 RID: 15457 RVA: 0x0008EF80 File Offset: 0x0008D180
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06003C62 RID: 15458 RVA: 0x0008EF8E File Offset: 0x0008D18E
		// (set) Token: 0x06003C63 RID: 15459 RVA: 0x0008EF96 File Offset: 0x0008D196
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

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06003C64 RID: 15460 RVA: 0x0008EF9F File Offset: 0x0008D19F
		// (set) Token: 0x06003C65 RID: 15461 RVA: 0x0008EFA7 File Offset: 0x0008D1A7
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

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06003C66 RID: 15462 RVA: 0x0008EFB0 File Offset: 0x0008D1B0
		// (set) Token: 0x06003C67 RID: 15463 RVA: 0x0008EFB8 File Offset: 0x0008D1B8
		[XmlAttribute]
		public string type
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

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x06003C68 RID: 15464 RVA: 0x0008EFC1 File Offset: 0x0008D1C1
		// (set) Token: 0x06003C69 RID: 15465 RVA: 0x0008EFC9 File Offset: 0x0008D1C9
		[XmlAttribute]
		public string gap
		{
			get
			{
				return this.gapField;
			}
			set
			{
				this.gapField = value;
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x0008EFD2 File Offset: 0x0008D1D2
		// (set) Token: 0x06003C6B RID: 15467 RVA: 0x0008EFDA File Offset: 0x0008D1DA
		[XmlAttribute]
		public ST_Angle angle
		{
			get
			{
				return this.angleField;
			}
			set
			{
				this.angleField = value;
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06003C6C RID: 15468 RVA: 0x0008EFE3 File Offset: 0x0008D1E3
		// (set) Token: 0x06003C6D RID: 15469 RVA: 0x0008EFEB File Offset: 0x0008D1EB
		[XmlIgnore]
		public bool angleSpecified
		{
			get
			{
				return this.angleFieldSpecified;
			}
			set
			{
				this.angleFieldSpecified = value;
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x0008EFF4 File Offset: 0x0008D1F4
		// (set) Token: 0x06003C6F RID: 15471 RVA: 0x0008EFFC File Offset: 0x0008D1FC
		[XmlAttribute]
		public ST_TrueFalse dropauto
		{
			get
			{
				return this.dropautoField;
			}
			set
			{
				this.dropautoField = value;
			}
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x06003C70 RID: 15472 RVA: 0x0008F005 File Offset: 0x0008D205
		// (set) Token: 0x06003C71 RID: 15473 RVA: 0x0008F00D File Offset: 0x0008D20D
		[XmlIgnore]
		public bool dropautoSpecified
		{
			get
			{
				return this.dropautoFieldSpecified;
			}
			set
			{
				this.dropautoFieldSpecified = value;
			}
		}

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x0008F016 File Offset: 0x0008D216
		// (set) Token: 0x06003C73 RID: 15475 RVA: 0x0008F01E File Offset: 0x0008D21E
		[XmlAttribute]
		public string drop
		{
			get
			{
				return this.dropField;
			}
			set
			{
				this.dropField = value;
			}
		}

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x0008F027 File Offset: 0x0008D227
		// (set) Token: 0x06003C75 RID: 15477 RVA: 0x0008F02F File Offset: 0x0008D22F
		[XmlAttribute]
		public string distance
		{
			get
			{
				return this.distanceField;
			}
			set
			{
				this.distanceField = value;
			}
		}

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x0008F038 File Offset: 0x0008D238
		// (set) Token: 0x06003C77 RID: 15479 RVA: 0x0008F040 File Offset: 0x0008D240
		[DefaultValue(ST_TrueFalse.f)]
		[XmlAttribute]
		public ST_TrueFalse lengthspecified
		{
			get
			{
				return this.lengthspecifiedField;
			}
			set
			{
				this.lengthspecifiedField = value;
			}
		}

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x06003C78 RID: 15480 RVA: 0x0008F049 File Offset: 0x0008D249
		// (set) Token: 0x06003C79 RID: 15481 RVA: 0x0008F051 File Offset: 0x0008D251
		[XmlAttribute]
		public string length
		{
			get
			{
				return this.lengthField;
			}
			set
			{
				this.lengthField = value;
			}
		}

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x0008F05A File Offset: 0x0008D25A
		// (set) Token: 0x06003C7B RID: 15483 RVA: 0x0008F062 File Offset: 0x0008D262
		[XmlAttribute]
		public ST_TrueFalse accentbar
		{
			get
			{
				return this.accentbarField;
			}
			set
			{
				this.accentbarField = value;
			}
		}

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x06003C7C RID: 15484 RVA: 0x0008F06B File Offset: 0x0008D26B
		// (set) Token: 0x06003C7D RID: 15485 RVA: 0x0008F073 File Offset: 0x0008D273
		[XmlIgnore]
		public bool accentbarSpecified
		{
			get
			{
				return this.accentbarFieldSpecified;
			}
			set
			{
				this.accentbarFieldSpecified = value;
			}
		}

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x06003C7E RID: 15486 RVA: 0x0008F07C File Offset: 0x0008D27C
		// (set) Token: 0x06003C7F RID: 15487 RVA: 0x0008F084 File Offset: 0x0008D284
		[XmlAttribute]
		public ST_TrueFalse textborder
		{
			get
			{
				return this.textborderField;
			}
			set
			{
				this.textborderField = value;
			}
		}

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06003C80 RID: 15488 RVA: 0x0008F08D File Offset: 0x0008D28D
		// (set) Token: 0x06003C81 RID: 15489 RVA: 0x0008F095 File Offset: 0x0008D295
		[XmlIgnore]
		public bool textborderSpecified
		{
			get
			{
				return this.textborderFieldSpecified;
			}
			set
			{
				this.textborderFieldSpecified = value;
			}
		}

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x0008F09E File Offset: 0x0008D29E
		// (set) Token: 0x06003C83 RID: 15491 RVA: 0x0008F0A6 File Offset: 0x0008D2A6
		[XmlAttribute]
		public ST_TrueFalse minusx
		{
			get
			{
				return this.minusxField;
			}
			set
			{
				this.minusxField = value;
			}
		}

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x0008F0AF File Offset: 0x0008D2AF
		// (set) Token: 0x06003C85 RID: 15493 RVA: 0x0008F0B7 File Offset: 0x0008D2B7
		[XmlIgnore]
		public bool minusxSpecified
		{
			get
			{
				return this.minusxFieldSpecified;
			}
			set
			{
				this.minusxFieldSpecified = value;
			}
		}

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06003C86 RID: 15494 RVA: 0x0008F0C0 File Offset: 0x0008D2C0
		// (set) Token: 0x06003C87 RID: 15495 RVA: 0x0008F0C8 File Offset: 0x0008D2C8
		[XmlAttribute]
		public ST_TrueFalse minusy
		{
			get
			{
				return this.minusyField;
			}
			set
			{
				this.minusyField = value;
			}
		}

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06003C88 RID: 15496 RVA: 0x0008F0D1 File Offset: 0x0008D2D1
		// (set) Token: 0x06003C89 RID: 15497 RVA: 0x0008F0D9 File Offset: 0x0008D2D9
		[XmlIgnore]
		public bool minusySpecified
		{
			get
			{
				return this.minusyFieldSpecified;
			}
			set
			{
				this.minusyFieldSpecified = value;
			}
		}

		// Token: 0x04002639 RID: 9785
		private ST_Ext extField;

		// Token: 0x0400263A RID: 9786
		private ST_TrueFalse onField;

		// Token: 0x0400263B RID: 9787
		private bool onFieldSpecified;

		// Token: 0x0400263C RID: 9788
		private string typeField;

		// Token: 0x0400263D RID: 9789
		private string gapField;

		// Token: 0x0400263E RID: 9790
		private ST_Angle angleField;

		// Token: 0x0400263F RID: 9791
		private bool angleFieldSpecified;

		// Token: 0x04002640 RID: 9792
		private ST_TrueFalse dropautoField;

		// Token: 0x04002641 RID: 9793
		private bool dropautoFieldSpecified;

		// Token: 0x04002642 RID: 9794
		private string dropField;

		// Token: 0x04002643 RID: 9795
		private string distanceField;

		// Token: 0x04002644 RID: 9796
		private ST_TrueFalse lengthspecifiedField;

		// Token: 0x04002645 RID: 9797
		private string lengthField;

		// Token: 0x04002646 RID: 9798
		private ST_TrueFalse accentbarField;

		// Token: 0x04002647 RID: 9799
		private bool accentbarFieldSpecified;

		// Token: 0x04002648 RID: 9800
		private ST_TrueFalse textborderField;

		// Token: 0x04002649 RID: 9801
		private bool textborderFieldSpecified;

		// Token: 0x0400264A RID: 9802
		private ST_TrueFalse minusxField;

		// Token: 0x0400264B RID: 9803
		private bool minusxFieldSpecified;

		// Token: 0x0400264C RID: 9804
		private ST_TrueFalse minusyField;

		// Token: 0x0400264D RID: 9805
		private bool minusyFieldSpecified;
	}
}
