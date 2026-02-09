using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E6 RID: 1510
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_Diagram
	{
		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x06003D47 RID: 15687 RVA: 0x00090452 File Offset: 0x0008E652
		// (set) Token: 0x06003D48 RID: 15688 RVA: 0x0009045A File Offset: 0x0008E65A
		public CT_RelationTable relationtable
		{
			get
			{
				return this.relationtableField;
			}
			set
			{
				this.relationtableField = value;
			}
		}

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x06003D49 RID: 15689 RVA: 0x00090463 File Offset: 0x0008E663
		// (set) Token: 0x06003D4A RID: 15690 RVA: 0x0009046B File Offset: 0x0008E66B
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

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x06003D4B RID: 15691 RVA: 0x00090474 File Offset: 0x0008E674
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x06003D4C RID: 15692 RVA: 0x00090482 File Offset: 0x0008E682
		// (set) Token: 0x06003D4D RID: 15693 RVA: 0x0009048A File Offset: 0x0008E68A
		[XmlAttribute(DataType = "integer")]
		public string dgmstyle
		{
			get
			{
				return this.dgmstyleField;
			}
			set
			{
				this.dgmstyleField = value;
			}
		}

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06003D4E RID: 15694 RVA: 0x00090493 File Offset: 0x0008E693
		// (set) Token: 0x06003D4F RID: 15695 RVA: 0x0009049B File Offset: 0x0008E69B
		[XmlAttribute]
		public ST_TrueFalse autoformat
		{
			get
			{
				return this.autoformatField;
			}
			set
			{
				this.autoformatField = value;
			}
		}

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06003D50 RID: 15696 RVA: 0x000904A4 File Offset: 0x0008E6A4
		// (set) Token: 0x06003D51 RID: 15697 RVA: 0x000904AC File Offset: 0x0008E6AC
		[XmlIgnore]
		public bool autoformatSpecified
		{
			get
			{
				return this.autoformatFieldSpecified;
			}
			set
			{
				this.autoformatFieldSpecified = value;
			}
		}

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x06003D52 RID: 15698 RVA: 0x000904B5 File Offset: 0x0008E6B5
		// (set) Token: 0x06003D53 RID: 15699 RVA: 0x000904BD File Offset: 0x0008E6BD
		[XmlAttribute]
		public ST_TrueFalse reverse
		{
			get
			{
				return this.reverseField;
			}
			set
			{
				this.reverseField = value;
			}
		}

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06003D54 RID: 15700 RVA: 0x000904C6 File Offset: 0x0008E6C6
		// (set) Token: 0x06003D55 RID: 15701 RVA: 0x000904CE File Offset: 0x0008E6CE
		[XmlIgnore]
		public bool reverseSpecified
		{
			get
			{
				return this.reverseFieldSpecified;
			}
			set
			{
				this.reverseFieldSpecified = value;
			}
		}

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x06003D56 RID: 15702 RVA: 0x000904D7 File Offset: 0x0008E6D7
		// (set) Token: 0x06003D57 RID: 15703 RVA: 0x000904DF File Offset: 0x0008E6DF
		[XmlAttribute]
		public ST_TrueFalse autolayout
		{
			get
			{
				return this.autolayoutField;
			}
			set
			{
				this.autolayoutField = value;
			}
		}

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x06003D58 RID: 15704 RVA: 0x000904E8 File Offset: 0x0008E6E8
		// (set) Token: 0x06003D59 RID: 15705 RVA: 0x000904F0 File Offset: 0x0008E6F0
		[XmlIgnore]
		public bool autolayoutSpecified
		{
			get
			{
				return this.autolayoutFieldSpecified;
			}
			set
			{
				this.autolayoutFieldSpecified = value;
			}
		}

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06003D5A RID: 15706 RVA: 0x000904F9 File Offset: 0x0008E6F9
		// (set) Token: 0x06003D5B RID: 15707 RVA: 0x00090501 File Offset: 0x0008E701
		[XmlAttribute(DataType = "integer")]
		public string dgmscalex
		{
			get
			{
				return this.dgmscalexField;
			}
			set
			{
				this.dgmscalexField = value;
			}
		}

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06003D5C RID: 15708 RVA: 0x0009050A File Offset: 0x0008E70A
		// (set) Token: 0x06003D5D RID: 15709 RVA: 0x00090512 File Offset: 0x0008E712
		[XmlAttribute(DataType = "integer")]
		public string dgmscaley
		{
			get
			{
				return this.dgmscaleyField;
			}
			set
			{
				this.dgmscaleyField = value;
			}
		}

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06003D5E RID: 15710 RVA: 0x0009051B File Offset: 0x0008E71B
		// (set) Token: 0x06003D5F RID: 15711 RVA: 0x00090523 File Offset: 0x0008E723
		[XmlAttribute(DataType = "integer")]
		public string dgmfontsize
		{
			get
			{
				return this.dgmfontsizeField;
			}
			set
			{
				this.dgmfontsizeField = value;
			}
		}

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06003D60 RID: 15712 RVA: 0x0009052C File Offset: 0x0008E72C
		// (set) Token: 0x06003D61 RID: 15713 RVA: 0x00090534 File Offset: 0x0008E734
		[XmlAttribute]
		public string constrainbounds
		{
			get
			{
				return this.constrainboundsField;
			}
			set
			{
				this.constrainboundsField = value;
			}
		}

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06003D62 RID: 15714 RVA: 0x0009053D File Offset: 0x0008E73D
		// (set) Token: 0x06003D63 RID: 15715 RVA: 0x00090545 File Offset: 0x0008E745
		[XmlAttribute(DataType = "integer")]
		public string dgmbasetextscale
		{
			get
			{
				return this.dgmbasetextscaleField;
			}
			set
			{
				this.dgmbasetextscaleField = value;
			}
		}

		// Token: 0x040026AA RID: 9898
		private CT_RelationTable relationtableField;

		// Token: 0x040026AB RID: 9899
		private ST_Ext extField;

		// Token: 0x040026AC RID: 9900
		private string dgmstyleField;

		// Token: 0x040026AD RID: 9901
		private ST_TrueFalse autoformatField;

		// Token: 0x040026AE RID: 9902
		private bool autoformatFieldSpecified;

		// Token: 0x040026AF RID: 9903
		private ST_TrueFalse reverseField;

		// Token: 0x040026B0 RID: 9904
		private bool reverseFieldSpecified;

		// Token: 0x040026B1 RID: 9905
		private ST_TrueFalse autolayoutField;

		// Token: 0x040026B2 RID: 9906
		private bool autolayoutFieldSpecified;

		// Token: 0x040026B3 RID: 9907
		private string dgmscalexField;

		// Token: 0x040026B4 RID: 9908
		private string dgmscaleyField;

		// Token: 0x040026B5 RID: 9909
		private string dgmfontsizeField;

		// Token: 0x040026B6 RID: 9910
		private string constrainboundsField;

		// Token: 0x040026B7 RID: 9911
		private string dgmbasetextscaleField;
	}
}
