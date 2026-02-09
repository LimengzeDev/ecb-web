using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000553 RID: 1363
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Connection
	{
		// Token: 0x060035F8 RID: 13816 RVA: 0x00085D54 File Offset: 0x00083F54
		public CT_Connection()
		{
			this.keepAliveField = false;
			this.intervalField = 0U;
			this.reconnectionMethodField = 1U;
			this.minRefreshableVersionField = 0;
			this.savePasswordField = false;
			this.newField = false;
			this.deletedField = false;
			this.onlyUseConnectionFileField = false;
			this.backgroundField = false;
			this.refreshOnLoadField = false;
			this.saveDataField = false;
			this.credentialsField = ST_CredMethod.integrated;
		}

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x060035F9 RID: 13817 RVA: 0x00085DBB File Offset: 0x00083FBB
		// (set) Token: 0x060035FA RID: 13818 RVA: 0x00085DC3 File Offset: 0x00083FC3
		public CT_DbPr dbPr
		{
			get
			{
				return this.dbPrField;
			}
			set
			{
				this.dbPrField = value;
			}
		}

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x060035FB RID: 13819 RVA: 0x00085DCC File Offset: 0x00083FCC
		// (set) Token: 0x060035FC RID: 13820 RVA: 0x00085DD4 File Offset: 0x00083FD4
		public CT_OlapPr olapPr
		{
			get
			{
				return this.olapPrField;
			}
			set
			{
				this.olapPrField = value;
			}
		}

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x060035FD RID: 13821 RVA: 0x00085DDD File Offset: 0x00083FDD
		// (set) Token: 0x060035FE RID: 13822 RVA: 0x00085DE5 File Offset: 0x00083FE5
		public CT_WebPr webPr
		{
			get
			{
				return this.webPrField;
			}
			set
			{
				this.webPrField = value;
			}
		}

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x060035FF RID: 13823 RVA: 0x00085DEE File Offset: 0x00083FEE
		// (set) Token: 0x06003600 RID: 13824 RVA: 0x00085DF6 File Offset: 0x00083FF6
		public CT_TextPr textPr
		{
			get
			{
				return this.textPrField;
			}
			set
			{
				this.textPrField = value;
			}
		}

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x00085DFF File Offset: 0x00083FFF
		// (set) Token: 0x06003602 RID: 13826 RVA: 0x00085E07 File Offset: 0x00084007
		public CT_Parameters parameters
		{
			get
			{
				return this.parametersField;
			}
			set
			{
				this.parametersField = value;
			}
		}

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06003603 RID: 13827 RVA: 0x00085E10 File Offset: 0x00084010
		// (set) Token: 0x06003604 RID: 13828 RVA: 0x00085E18 File Offset: 0x00084018
		public CT_ExtensionList extLst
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

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x06003605 RID: 13829 RVA: 0x00085E21 File Offset: 0x00084021
		// (set) Token: 0x06003606 RID: 13830 RVA: 0x00085E29 File Offset: 0x00084029
		[XmlAttribute]
		public uint id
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

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x06003607 RID: 13831 RVA: 0x00085E32 File Offset: 0x00084032
		// (set) Token: 0x06003608 RID: 13832 RVA: 0x00085E3A File Offset: 0x0008403A
		[XmlAttribute]
		public string sourceFile
		{
			get
			{
				return this.sourceFileField;
			}
			set
			{
				this.sourceFileField = value;
			}
		}

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x06003609 RID: 13833 RVA: 0x00085E43 File Offset: 0x00084043
		// (set) Token: 0x0600360A RID: 13834 RVA: 0x00085E4B File Offset: 0x0008404B
		[XmlAttribute]
		public string odcFile
		{
			get
			{
				return this.odcFileField;
			}
			set
			{
				this.odcFileField = value;
			}
		}

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x0600360B RID: 13835 RVA: 0x00085E54 File Offset: 0x00084054
		// (set) Token: 0x0600360C RID: 13836 RVA: 0x00085E5C File Offset: 0x0008405C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool keepAlive
		{
			get
			{
				return this.keepAliveField;
			}
			set
			{
				this.keepAliveField = value;
			}
		}

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x0600360D RID: 13837 RVA: 0x00085E65 File Offset: 0x00084065
		// (set) Token: 0x0600360E RID: 13838 RVA: 0x00085E6D File Offset: 0x0008406D
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint interval
		{
			get
			{
				return this.intervalField;
			}
			set
			{
				this.intervalField = value;
			}
		}

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x0600360F RID: 13839 RVA: 0x00085E76 File Offset: 0x00084076
		// (set) Token: 0x06003610 RID: 13840 RVA: 0x00085E7E File Offset: 0x0008407E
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

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x00085E87 File Offset: 0x00084087
		// (set) Token: 0x06003612 RID: 13842 RVA: 0x00085E8F File Offset: 0x0008408F
		[XmlAttribute]
		public string description
		{
			get
			{
				return this.descriptionField;
			}
			set
			{
				this.descriptionField = value;
			}
		}

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x06003613 RID: 13843 RVA: 0x00085E98 File Offset: 0x00084098
		// (set) Token: 0x06003614 RID: 13844 RVA: 0x00085EA0 File Offset: 0x000840A0
		[XmlAttribute]
		public uint type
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

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x06003615 RID: 13845 RVA: 0x00085EA9 File Offset: 0x000840A9
		// (set) Token: 0x06003616 RID: 13846 RVA: 0x00085EB1 File Offset: 0x000840B1
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x00085EBA File Offset: 0x000840BA
		// (set) Token: 0x06003618 RID: 13848 RVA: 0x00085EC2 File Offset: 0x000840C2
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint reconnectionMethod
		{
			get
			{
				return this.reconnectionMethodField;
			}
			set
			{
				this.reconnectionMethodField = value;
			}
		}

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06003619 RID: 13849 RVA: 0x00085ECB File Offset: 0x000840CB
		// (set) Token: 0x0600361A RID: 13850 RVA: 0x00085ED3 File Offset: 0x000840D3
		[XmlAttribute]
		public byte refreshedVersion
		{
			get
			{
				return this.refreshedVersionField;
			}
			set
			{
				this.refreshedVersionField = value;
			}
		}

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x00085EDC File Offset: 0x000840DC
		// (set) Token: 0x0600361C RID: 13852 RVA: 0x00085EE4 File Offset: 0x000840E4
		[XmlAttribute]
		[DefaultValue(typeof(byte), "0")]
		public byte minRefreshableVersion
		{
			get
			{
				return this.minRefreshableVersionField;
			}
			set
			{
				this.minRefreshableVersionField = value;
			}
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x0600361D RID: 13853 RVA: 0x00085EED File Offset: 0x000840ED
		// (set) Token: 0x0600361E RID: 13854 RVA: 0x00085EF5 File Offset: 0x000840F5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool savePassword
		{
			get
			{
				return this.savePasswordField;
			}
			set
			{
				this.savePasswordField = value;
			}
		}

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x0600361F RID: 13855 RVA: 0x00085EFE File Offset: 0x000840FE
		// (set) Token: 0x06003620 RID: 13856 RVA: 0x00085F06 File Offset: 0x00084106
		[XmlAttribute]
		[DefaultValue(false)]
		public bool @new
		{
			get
			{
				return this.newField;
			}
			set
			{
				this.newField = value;
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06003621 RID: 13857 RVA: 0x00085F0F File Offset: 0x0008410F
		// (set) Token: 0x06003622 RID: 13858 RVA: 0x00085F17 File Offset: 0x00084117
		[XmlAttribute]
		[DefaultValue(false)]
		public bool deleted
		{
			get
			{
				return this.deletedField;
			}
			set
			{
				this.deletedField = value;
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06003623 RID: 13859 RVA: 0x00085F20 File Offset: 0x00084120
		// (set) Token: 0x06003624 RID: 13860 RVA: 0x00085F28 File Offset: 0x00084128
		[DefaultValue(false)]
		[XmlAttribute]
		public bool onlyUseConnectionFile
		{
			get
			{
				return this.onlyUseConnectionFileField;
			}
			set
			{
				this.onlyUseConnectionFileField = value;
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06003625 RID: 13861 RVA: 0x00085F31 File Offset: 0x00084131
		// (set) Token: 0x06003626 RID: 13862 RVA: 0x00085F39 File Offset: 0x00084139
		[XmlAttribute]
		[DefaultValue(false)]
		public bool background
		{
			get
			{
				return this.backgroundField;
			}
			set
			{
				this.backgroundField = value;
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06003627 RID: 13863 RVA: 0x00085F42 File Offset: 0x00084142
		// (set) Token: 0x06003628 RID: 13864 RVA: 0x00085F4A File Offset: 0x0008414A
		[XmlAttribute]
		[DefaultValue(false)]
		public bool refreshOnLoad
		{
			get
			{
				return this.refreshOnLoadField;
			}
			set
			{
				this.refreshOnLoadField = value;
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06003629 RID: 13865 RVA: 0x00085F53 File Offset: 0x00084153
		// (set) Token: 0x0600362A RID: 13866 RVA: 0x00085F5B File Offset: 0x0008415B
		[XmlAttribute]
		[DefaultValue(false)]
		public bool saveData
		{
			get
			{
				return this.saveDataField;
			}
			set
			{
				this.saveDataField = value;
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x00085F64 File Offset: 0x00084164
		// (set) Token: 0x0600362C RID: 13868 RVA: 0x00085F6C File Offset: 0x0008416C
		[DefaultValue(ST_CredMethod.integrated)]
		[XmlAttribute]
		public ST_CredMethod credentials
		{
			get
			{
				return this.credentialsField;
			}
			set
			{
				this.credentialsField = value;
			}
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x0600362D RID: 13869 RVA: 0x00085F75 File Offset: 0x00084175
		// (set) Token: 0x0600362E RID: 13870 RVA: 0x00085F7D File Offset: 0x0008417D
		[XmlAttribute]
		public string singleSignOnId
		{
			get
			{
				return this.singleSignOnIdField;
			}
			set
			{
				this.singleSignOnIdField = value;
			}
		}

		// Token: 0x0400225E RID: 8798
		private CT_DbPr dbPrField;

		// Token: 0x0400225F RID: 8799
		private CT_OlapPr olapPrField;

		// Token: 0x04002260 RID: 8800
		private CT_WebPr webPrField;

		// Token: 0x04002261 RID: 8801
		private CT_TextPr textPrField;

		// Token: 0x04002262 RID: 8802
		private CT_Parameters parametersField;

		// Token: 0x04002263 RID: 8803
		private CT_ExtensionList extLstField;

		// Token: 0x04002264 RID: 8804
		private uint idField;

		// Token: 0x04002265 RID: 8805
		private string sourceFileField;

		// Token: 0x04002266 RID: 8806
		private string odcFileField;

		// Token: 0x04002267 RID: 8807
		private bool keepAliveField;

		// Token: 0x04002268 RID: 8808
		private uint intervalField;

		// Token: 0x04002269 RID: 8809
		private string nameField;

		// Token: 0x0400226A RID: 8810
		private string descriptionField;

		// Token: 0x0400226B RID: 8811
		private uint typeField;

		// Token: 0x0400226C RID: 8812
		private bool typeFieldSpecified;

		// Token: 0x0400226D RID: 8813
		private uint reconnectionMethodField;

		// Token: 0x0400226E RID: 8814
		private byte refreshedVersionField;

		// Token: 0x0400226F RID: 8815
		private byte minRefreshableVersionField;

		// Token: 0x04002270 RID: 8816
		private bool savePasswordField;

		// Token: 0x04002271 RID: 8817
		private bool newField;

		// Token: 0x04002272 RID: 8818
		private bool deletedField;

		// Token: 0x04002273 RID: 8819
		private bool onlyUseConnectionFileField;

		// Token: 0x04002274 RID: 8820
		private bool backgroundField;

		// Token: 0x04002275 RID: 8821
		private bool refreshOnLoadField;

		// Token: 0x04002276 RID: 8822
		private bool saveDataField;

		// Token: 0x04002277 RID: 8823
		private ST_CredMethod credentialsField;

		// Token: 0x04002278 RID: 8824
		private string singleSignOnIdField;
	}
}
