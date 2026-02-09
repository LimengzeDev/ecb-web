using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005DC RID: 1500
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_SignatureLine
	{
		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06003CD5 RID: 15573 RVA: 0x0008F6B1 File Offset: 0x0008D8B1
		// (set) Token: 0x06003CD6 RID: 15574 RVA: 0x0008F6B9 File Offset: 0x0008D8B9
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

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06003CD7 RID: 15575 RVA: 0x0008F6C2 File Offset: 0x0008D8C2
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x0008F6D0 File Offset: 0x0008D8D0
		// (set) Token: 0x06003CD9 RID: 15577 RVA: 0x0008F6D8 File Offset: 0x0008D8D8
		[XmlAttribute]
		public ST_TrueFalse issignatureline
		{
			get
			{
				return this.issignaturelineField;
			}
			set
			{
				this.issignaturelineField = value;
			}
		}

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06003CDA RID: 15578 RVA: 0x0008F6E1 File Offset: 0x0008D8E1
		// (set) Token: 0x06003CDB RID: 15579 RVA: 0x0008F6E9 File Offset: 0x0008D8E9
		[XmlIgnore]
		public bool issignaturelineSpecified
		{
			get
			{
				return this.issignaturelineFieldSpecified;
			}
			set
			{
				this.issignaturelineFieldSpecified = value;
			}
		}

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06003CDC RID: 15580 RVA: 0x0008F6F2 File Offset: 0x0008D8F2
		// (set) Token: 0x06003CDD RID: 15581 RVA: 0x0008F6FA File Offset: 0x0008D8FA
		[XmlAttribute(DataType = "token")]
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

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06003CDE RID: 15582 RVA: 0x0008F703 File Offset: 0x0008D903
		// (set) Token: 0x06003CDF RID: 15583 RVA: 0x0008F70B File Offset: 0x0008D90B
		[XmlAttribute(DataType = "token")]
		public string provid
		{
			get
			{
				return this.providField;
			}
			set
			{
				this.providField = value;
			}
		}

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06003CE0 RID: 15584 RVA: 0x0008F714 File Offset: 0x0008D914
		// (set) Token: 0x06003CE1 RID: 15585 RVA: 0x0008F71C File Offset: 0x0008D91C
		[XmlAttribute]
		public ST_TrueFalse signinginstructionsset
		{
			get
			{
				return this.signinginstructionssetField;
			}
			set
			{
				this.signinginstructionssetField = value;
			}
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06003CE2 RID: 15586 RVA: 0x0008F725 File Offset: 0x0008D925
		// (set) Token: 0x06003CE3 RID: 15587 RVA: 0x0008F72D File Offset: 0x0008D92D
		[XmlIgnore]
		public bool signinginstructionssetSpecified
		{
			get
			{
				return this.signinginstructionssetFieldSpecified;
			}
			set
			{
				this.signinginstructionssetFieldSpecified = value;
			}
		}

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06003CE4 RID: 15588 RVA: 0x0008F736 File Offset: 0x0008D936
		// (set) Token: 0x06003CE5 RID: 15589 RVA: 0x0008F73E File Offset: 0x0008D93E
		[XmlAttribute]
		public ST_TrueFalse allowcomments
		{
			get
			{
				return this.allowcommentsField;
			}
			set
			{
				this.allowcommentsField = value;
			}
		}

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x0008F747 File Offset: 0x0008D947
		// (set) Token: 0x06003CE7 RID: 15591 RVA: 0x0008F74F File Offset: 0x0008D94F
		[XmlIgnore]
		public bool allowcommentsSpecified
		{
			get
			{
				return this.allowcommentsFieldSpecified;
			}
			set
			{
				this.allowcommentsFieldSpecified = value;
			}
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x0008F758 File Offset: 0x0008D958
		// (set) Token: 0x06003CE9 RID: 15593 RVA: 0x0008F760 File Offset: 0x0008D960
		[XmlAttribute]
		public ST_TrueFalse showsigndate
		{
			get
			{
				return this.showsigndateField;
			}
			set
			{
				this.showsigndateField = value;
			}
		}

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x06003CEA RID: 15594 RVA: 0x0008F769 File Offset: 0x0008D969
		// (set) Token: 0x06003CEB RID: 15595 RVA: 0x0008F771 File Offset: 0x0008D971
		[XmlIgnore]
		public bool showsigndateSpecified
		{
			get
			{
				return this.showsigndateFieldSpecified;
			}
			set
			{
				this.showsigndateFieldSpecified = value;
			}
		}

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06003CEC RID: 15596 RVA: 0x0008F77A File Offset: 0x0008D97A
		// (set) Token: 0x06003CED RID: 15597 RVA: 0x0008F782 File Offset: 0x0008D982
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string suggestedsigner
		{
			get
			{
				return this.suggestedsignerField;
			}
			set
			{
				this.suggestedsignerField = value;
			}
		}

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06003CEE RID: 15598 RVA: 0x0008F78B File Offset: 0x0008D98B
		// (set) Token: 0x06003CEF RID: 15599 RVA: 0x0008F793 File Offset: 0x0008D993
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string suggestedsigner2
		{
			get
			{
				return this.suggestedsigner2Field;
			}
			set
			{
				this.suggestedsigner2Field = value;
			}
		}

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x0008F79C File Offset: 0x0008D99C
		// (set) Token: 0x06003CF1 RID: 15601 RVA: 0x0008F7A4 File Offset: 0x0008D9A4
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string suggestedsigneremail
		{
			get
			{
				return this.suggestedsigneremailField;
			}
			set
			{
				this.suggestedsigneremailField = value;
			}
		}

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06003CF2 RID: 15602 RVA: 0x0008F7AD File Offset: 0x0008D9AD
		// (set) Token: 0x06003CF3 RID: 15603 RVA: 0x0008F7B5 File Offset: 0x0008D9B5
		[XmlAttribute]
		public string signinginstructions
		{
			get
			{
				return this.signinginstructionsField;
			}
			set
			{
				this.signinginstructionsField = value;
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x0008F7BE File Offset: 0x0008D9BE
		// (set) Token: 0x06003CF5 RID: 15605 RVA: 0x0008F7C6 File Offset: 0x0008D9C6
		[XmlAttribute]
		public string addlxml
		{
			get
			{
				return this.addlxmlField;
			}
			set
			{
				this.addlxmlField = value;
			}
		}

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06003CF6 RID: 15606 RVA: 0x0008F7CF File Offset: 0x0008D9CF
		// (set) Token: 0x06003CF7 RID: 15607 RVA: 0x0008F7D7 File Offset: 0x0008D9D7
		[XmlAttribute]
		public string sigprovurl
		{
			get
			{
				return this.sigprovurlField;
			}
			set
			{
				this.sigprovurlField = value;
			}
		}

		// Token: 0x04002676 RID: 9846
		private ST_Ext extField;

		// Token: 0x04002677 RID: 9847
		private ST_TrueFalse issignaturelineField;

		// Token: 0x04002678 RID: 9848
		private bool issignaturelineFieldSpecified;

		// Token: 0x04002679 RID: 9849
		private string idField;

		// Token: 0x0400267A RID: 9850
		private string providField;

		// Token: 0x0400267B RID: 9851
		private ST_TrueFalse signinginstructionssetField;

		// Token: 0x0400267C RID: 9852
		private bool signinginstructionssetFieldSpecified;

		// Token: 0x0400267D RID: 9853
		private ST_TrueFalse allowcommentsField;

		// Token: 0x0400267E RID: 9854
		private bool allowcommentsFieldSpecified;

		// Token: 0x0400267F RID: 9855
		private ST_TrueFalse showsigndateField;

		// Token: 0x04002680 RID: 9856
		private bool showsigndateFieldSpecified;

		// Token: 0x04002681 RID: 9857
		private string suggestedsignerField;

		// Token: 0x04002682 RID: 9858
		private string suggestedsigner2Field;

		// Token: 0x04002683 RID: 9859
		private string suggestedsigneremailField;

		// Token: 0x04002684 RID: 9860
		private string signinginstructionsField;

		// Token: 0x04002685 RID: 9861
		private string addlxmlField;

		// Token: 0x04002686 RID: 9862
		private string sigprovurlField;
	}
}
