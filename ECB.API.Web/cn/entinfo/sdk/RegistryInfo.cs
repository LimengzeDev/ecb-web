using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000093 RID: 147
	[GeneratedCode("System.Xml", "4.8.3761.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://tempuri.org/")]
	[DebuggerStepThrough]
	[Serializable]
	public class RegistryInfo
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0008F2B0 File Offset: 0x0008D4B0
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x0008F2C8 File Offset: 0x0008D4C8
		public string RESULT
		{
			get
			{
				return this.rESULTField;
			}
			set
			{
				this.rESULTField = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0008F2D4 File Offset: 0x0008D4D4
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x0008F2EC File Offset: 0x0008D4EC
		public string REGISTRYCODE
		{
			get
			{
				return this.rEGISTRYCODEField;
			}
			set
			{
				this.rEGISTRYCODEField = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0008F2F8 File Offset: 0x0008D4F8
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x0008F310 File Offset: 0x0008D510
		public string SERVICECODE
		{
			get
			{
				return this.sERVICECODEField;
			}
			set
			{
				this.sERVICECODEField = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0008F31C File Offset: 0x0008D51C
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x0008F334 File Offset: 0x0008D534
		public string BALANCE
		{
			get
			{
				return this.bALANCEField;
			}
			set
			{
				this.bALANCEField = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0008F340 File Offset: 0x0008D540
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0008F358 File Offset: 0x0008D558
		public string CREATEDATE
		{
			get
			{
				return this.cREATEDATEField;
			}
			set
			{
				this.cREATEDATEField = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0008F364 File Offset: 0x0008D564
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x0008F37C File Offset: 0x0008D57C
		public string REGISTRYSTATEID
		{
			get
			{
				return this.rEGISTRYSTATEIDField;
			}
			set
			{
				this.rEGISTRYSTATEIDField = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0008F388 File Offset: 0x0008D588
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x0008F3A0 File Offset: 0x0008D5A0
		public string PRIORITY
		{
			get
			{
				return this.pRIORITYField;
			}
			set
			{
				this.pRIORITYField = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0008F3AC File Offset: 0x0008D5AC
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x0008F3C4 File Offset: 0x0008D5C4
		public string FIRSTREGISTRYDATE
		{
			get
			{
				return this.fIRSTREGISTRYDATEField;
			}
			set
			{
				this.fIRSTREGISTRYDATEField = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0008F3D0 File Offset: 0x0008D5D0
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x0008F3E8 File Offset: 0x0008D5E8
		public string REGISTRYDATE
		{
			get
			{
				return this.rEGISTRYDATEField;
			}
			set
			{
				this.rEGISTRYDATEField = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0008F3F4 File Offset: 0x0008D5F4
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x0008F40C File Offset: 0x0008D60C
		public string AGENTID
		{
			get
			{
				return this.aGENTIDField;
			}
			set
			{
				this.aGENTIDField = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0008F418 File Offset: 0x0008D618
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x0008F430 File Offset: 0x0008D630
		public string PRODUCTNAME
		{
			get
			{
				return this.pRODUCTNAMEField;
			}
			set
			{
				this.pRODUCTNAMEField = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0008F43C File Offset: 0x0008D63C
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0008F454 File Offset: 0x0008D654
		public string DESTMOBILE
		{
			get
			{
				return this.dESTMOBILEField;
			}
			set
			{
				this.dESTMOBILEField = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0008F460 File Offset: 0x0008D660
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0008F478 File Offset: 0x0008D678
		public string FLAG
		{
			get
			{
				return this.fLAGField;
			}
			set
			{
				this.fLAGField = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0008F484 File Offset: 0x0008D684
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0008F49C File Offset: 0x0008D69C
		public string REPLYCONTENT
		{
			get
			{
				return this.rEPLYCONTENTField;
			}
			set
			{
				this.rEPLYCONTENTField = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0008F4A8 File Offset: 0x0008D6A8
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x0008F4C0 File Offset: 0x0008D6C0
		public string ISRETURN
		{
			get
			{
				return this.iSRETURNField;
			}
			set
			{
				this.iSRETURNField = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0008F4CC File Offset: 0x0008D6CC
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x0008F4E4 File Offset: 0x0008D6E4
		public string VERSION
		{
			get
			{
				return this.vERSIONField;
			}
			set
			{
				this.vERSIONField = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0008F4F0 File Offset: 0x0008D6F0
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0008F508 File Offset: 0x0008D708
		public string GRADE
		{
			get
			{
				return this.gRADEField;
			}
			set
			{
				this.gRADEField = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0008F514 File Offset: 0x0008D714
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x0008F52C File Offset: 0x0008D72C
		public string PARENT
		{
			get
			{
				return this.pARENTField;
			}
			set
			{
				this.pARENTField = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0008F538 File Offset: 0x0008D738
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x0008F550 File Offset: 0x0008D750
		public string SUBSIDIARY
		{
			get
			{
				return this.sUBSIDIARYField;
			}
			set
			{
				this.sUBSIDIARYField = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0008F55C File Offset: 0x0008D75C
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x0008F574 File Offset: 0x0008D774
		public string ROLES
		{
			get
			{
				return this.rOLESField;
			}
			set
			{
				this.rOLESField = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0008F580 File Offset: 0x0008D780
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x0008F598 File Offset: 0x0008D798
		public string BALSTATUS
		{
			get
			{
				return this.bALSTATUSField;
			}
			set
			{
				this.bALSTATUSField = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0008F5A4 File Offset: 0x0008D7A4
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x0008F5BC File Offset: 0x0008D7BC
		public string DISCOUNT
		{
			get
			{
				return this.dISCOUNTField;
			}
			set
			{
				this.dISCOUNTField = value;
			}
		}

		// Token: 0x0400036F RID: 879
		private string rESULTField;

		// Token: 0x04000370 RID: 880
		private string rEGISTRYCODEField;

		// Token: 0x04000371 RID: 881
		private string sERVICECODEField;

		// Token: 0x04000372 RID: 882
		private string bALANCEField;

		// Token: 0x04000373 RID: 883
		private string cREATEDATEField;

		// Token: 0x04000374 RID: 884
		private string rEGISTRYSTATEIDField;

		// Token: 0x04000375 RID: 885
		private string pRIORITYField;

		// Token: 0x04000376 RID: 886
		private string fIRSTREGISTRYDATEField;

		// Token: 0x04000377 RID: 887
		private string rEGISTRYDATEField;

		// Token: 0x04000378 RID: 888
		private string aGENTIDField;

		// Token: 0x04000379 RID: 889
		private string pRODUCTNAMEField;

		// Token: 0x0400037A RID: 890
		private string dESTMOBILEField;

		// Token: 0x0400037B RID: 891
		private string fLAGField;

		// Token: 0x0400037C RID: 892
		private string rEPLYCONTENTField;

		// Token: 0x0400037D RID: 893
		private string iSRETURNField;

		// Token: 0x0400037E RID: 894
		private string vERSIONField;

		// Token: 0x0400037F RID: 895
		private string gRADEField;

		// Token: 0x04000380 RID: 896
		private string pARENTField;

		// Token: 0x04000381 RID: 897
		private string sUBSIDIARYField;

		// Token: 0x04000382 RID: 898
		private string rOLESField;

		// Token: 0x04000383 RID: 899
		private string bALSTATUSField;

		// Token: 0x04000384 RID: 900
		private string dISCOUNTField;
	}
}
