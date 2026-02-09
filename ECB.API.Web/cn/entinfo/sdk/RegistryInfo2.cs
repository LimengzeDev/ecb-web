using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000092 RID: 146
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://tempuri.org/")]
	[DesignerCategory("code")]
	[GeneratedCode("System.Xml", "4.8.3761.0")]
	[Serializable]
	public class RegistryInfo2
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0008EF00 File Offset: 0x0008D100
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x0008EF18 File Offset: 0x0008D118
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x0008EF24 File Offset: 0x0008D124
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x0008EF3C File Offset: 0x0008D13C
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0008EF48 File Offset: 0x0008D148
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x0008EF60 File Offset: 0x0008D160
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0008EF6C File Offset: 0x0008D16C
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x0008EF84 File Offset: 0x0008D184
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

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0008EF90 File Offset: 0x0008D190
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x0008EFA8 File Offset: 0x0008D1A8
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

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0008EFB4 File Offset: 0x0008D1B4
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x0008EFCC File Offset: 0x0008D1CC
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

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0008EFD8 File Offset: 0x0008D1D8
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x0008EFF0 File Offset: 0x0008D1F0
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0008EFFC File Offset: 0x0008D1FC
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x0008F014 File Offset: 0x0008D214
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

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0008F020 File Offset: 0x0008D220
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0008F038 File Offset: 0x0008D238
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

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0008F044 File Offset: 0x0008D244
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0008F05C File Offset: 0x0008D25C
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

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0008F068 File Offset: 0x0008D268
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0008F080 File Offset: 0x0008D280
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

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0008F08C File Offset: 0x0008D28C
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x0008F0A4 File Offset: 0x0008D2A4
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

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0008F0B0 File Offset: 0x0008D2B0
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x0008F0C8 File Offset: 0x0008D2C8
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

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0008F0D4 File Offset: 0x0008D2D4
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x0008F0EC File Offset: 0x0008D2EC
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

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x0008F0F8 File Offset: 0x0008D2F8
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x0008F110 File Offset: 0x0008D310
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

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0008F11C File Offset: 0x0008D31C
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x0008F134 File Offset: 0x0008D334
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

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0008F140 File Offset: 0x0008D340
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0008F158 File Offset: 0x0008D358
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

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0008F164 File Offset: 0x0008D364
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x0008F17C File Offset: 0x0008D37C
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

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0008F188 File Offset: 0x0008D388
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x0008F1A0 File Offset: 0x0008D3A0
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

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0008F1AC File Offset: 0x0008D3AC
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x0008F1C4 File Offset: 0x0008D3C4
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

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0008F1D0 File Offset: 0x0008D3D0
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x0008F1E8 File Offset: 0x0008D3E8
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

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0008F1F4 File Offset: 0x0008D3F4
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0008F20C File Offset: 0x0008D40C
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0008F218 File Offset: 0x0008D418
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x0008F230 File Offset: 0x0008D430
		public string SLIST
		{
			get
			{
				return this.sLISTField;
			}
			set
			{
				this.sLISTField = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0008F23C File Offset: 0x0008D43C
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0008F254 File Offset: 0x0008D454
		public string POPM
		{
			get
			{
				return this.pOPMField;
			}
			set
			{
				this.pOPMField = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0008F260 File Offset: 0x0008D460
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0008F278 File Offset: 0x0008D478
		public string UPDATE
		{
			get
			{
				return this.uPDATEField;
			}
			set
			{
				this.uPDATEField = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0008F284 File Offset: 0x0008D484
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x0008F29C File Offset: 0x0008D49C
		public string MMS
		{
			get
			{
				return this.mMSField;
			}
			set
			{
				this.mMSField = value;
			}
		}

		// Token: 0x04000355 RID: 853
		private string rESULTField;

		// Token: 0x04000356 RID: 854
		private string rEGISTRYCODEField;

		// Token: 0x04000357 RID: 855
		private string sERVICECODEField;

		// Token: 0x04000358 RID: 856
		private string bALANCEField;

		// Token: 0x04000359 RID: 857
		private string cREATEDATEField;

		// Token: 0x0400035A RID: 858
		private string rEGISTRYSTATEIDField;

		// Token: 0x0400035B RID: 859
		private string pRIORITYField;

		// Token: 0x0400035C RID: 860
		private string fIRSTREGISTRYDATEField;

		// Token: 0x0400035D RID: 861
		private string rEGISTRYDATEField;

		// Token: 0x0400035E RID: 862
		private string aGENTIDField;

		// Token: 0x0400035F RID: 863
		private string pRODUCTNAMEField;

		// Token: 0x04000360 RID: 864
		private string dESTMOBILEField;

		// Token: 0x04000361 RID: 865
		private string fLAGField;

		// Token: 0x04000362 RID: 866
		private string rEPLYCONTENTField;

		// Token: 0x04000363 RID: 867
		private string iSRETURNField;

		// Token: 0x04000364 RID: 868
		private string vERSIONField;

		// Token: 0x04000365 RID: 869
		private string gRADEField;

		// Token: 0x04000366 RID: 870
		private string pARENTField;

		// Token: 0x04000367 RID: 871
		private string sUBSIDIARYField;

		// Token: 0x04000368 RID: 872
		private string rOLESField;

		// Token: 0x04000369 RID: 873
		private string bALSTATUSField;

		// Token: 0x0400036A RID: 874
		private string dISCOUNTField;

		// Token: 0x0400036B RID: 875
		private string sLISTField;

		// Token: 0x0400036C RID: 876
		private string pOPMField;

		// Token: 0x0400036D RID: 877
		private string uPDATEField;

		// Token: 0x0400036E RID: 878
		private string mMSField;
	}
}
