using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200024D RID: 589
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://tempuri.org/")]
	[GeneratedCode("System.Xml", "4.8.3761.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class RegistryInfo2
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0015916B File Offset: 0x0015736B
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x00159173 File Offset: 0x00157373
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

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x0015917C File Offset: 0x0015737C
		// (set) Token: 0x06001272 RID: 4722 RVA: 0x00159184 File Offset: 0x00157384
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

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x0015918D File Offset: 0x0015738D
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x00159195 File Offset: 0x00157395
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0015919E File Offset: 0x0015739E
		// (set) Token: 0x06001276 RID: 4726 RVA: 0x001591A6 File Offset: 0x001573A6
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

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x001591AF File Offset: 0x001573AF
		// (set) Token: 0x06001278 RID: 4728 RVA: 0x001591B7 File Offset: 0x001573B7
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

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x001591C0 File Offset: 0x001573C0
		// (set) Token: 0x0600127A RID: 4730 RVA: 0x001591C8 File Offset: 0x001573C8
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

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x001591D1 File Offset: 0x001573D1
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x001591D9 File Offset: 0x001573D9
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

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x001591E2 File Offset: 0x001573E2
		// (set) Token: 0x0600127E RID: 4734 RVA: 0x001591EA File Offset: 0x001573EA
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

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x001591F3 File Offset: 0x001573F3
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x001591FB File Offset: 0x001573FB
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

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x00159204 File Offset: 0x00157404
		// (set) Token: 0x06001282 RID: 4738 RVA: 0x0015920C File Offset: 0x0015740C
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x00159215 File Offset: 0x00157415
		// (set) Token: 0x06001284 RID: 4740 RVA: 0x0015921D File Offset: 0x0015741D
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x00159226 File Offset: 0x00157426
		// (set) Token: 0x06001286 RID: 4742 RVA: 0x0015922E File Offset: 0x0015742E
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

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x00159237 File Offset: 0x00157437
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x0015923F File Offset: 0x0015743F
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x00159248 File Offset: 0x00157448
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x00159250 File Offset: 0x00157450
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x00159259 File Offset: 0x00157459
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x00159261 File Offset: 0x00157461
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

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x0015926A File Offset: 0x0015746A
		// (set) Token: 0x0600128E RID: 4750 RVA: 0x00159272 File Offset: 0x00157472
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

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x0015927B File Offset: 0x0015747B
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x00159283 File Offset: 0x00157483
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

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0015928C File Offset: 0x0015748C
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x00159294 File Offset: 0x00157494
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

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0015929D File Offset: 0x0015749D
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x001592A5 File Offset: 0x001574A5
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x001592AE File Offset: 0x001574AE
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x001592B6 File Offset: 0x001574B6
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x001592BF File Offset: 0x001574BF
		// (set) Token: 0x06001298 RID: 4760 RVA: 0x001592C7 File Offset: 0x001574C7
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x001592D0 File Offset: 0x001574D0
		// (set) Token: 0x0600129A RID: 4762 RVA: 0x001592D8 File Offset: 0x001574D8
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x001592E1 File Offset: 0x001574E1
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x001592E9 File Offset: 0x001574E9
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x001592F2 File Offset: 0x001574F2
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x001592FA File Offset: 0x001574FA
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

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x00159303 File Offset: 0x00157503
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x0015930B File Offset: 0x0015750B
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

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00159314 File Offset: 0x00157514
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x0015931C File Offset: 0x0015751C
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

		// Token: 0x040020DE RID: 8414
		private string rESULTField;

		// Token: 0x040020DF RID: 8415
		private string rEGISTRYCODEField;

		// Token: 0x040020E0 RID: 8416
		private string sERVICECODEField;

		// Token: 0x040020E1 RID: 8417
		private string bALANCEField;

		// Token: 0x040020E2 RID: 8418
		private string cREATEDATEField;

		// Token: 0x040020E3 RID: 8419
		private string rEGISTRYSTATEIDField;

		// Token: 0x040020E4 RID: 8420
		private string pRIORITYField;

		// Token: 0x040020E5 RID: 8421
		private string fIRSTREGISTRYDATEField;

		// Token: 0x040020E6 RID: 8422
		private string rEGISTRYDATEField;

		// Token: 0x040020E7 RID: 8423
		private string aGENTIDField;

		// Token: 0x040020E8 RID: 8424
		private string pRODUCTNAMEField;

		// Token: 0x040020E9 RID: 8425
		private string dESTMOBILEField;

		// Token: 0x040020EA RID: 8426
		private string fLAGField;

		// Token: 0x040020EB RID: 8427
		private string rEPLYCONTENTField;

		// Token: 0x040020EC RID: 8428
		private string iSRETURNField;

		// Token: 0x040020ED RID: 8429
		private string vERSIONField;

		// Token: 0x040020EE RID: 8430
		private string gRADEField;

		// Token: 0x040020EF RID: 8431
		private string pARENTField;

		// Token: 0x040020F0 RID: 8432
		private string sUBSIDIARYField;

		// Token: 0x040020F1 RID: 8433
		private string rOLESField;

		// Token: 0x040020F2 RID: 8434
		private string bALSTATUSField;

		// Token: 0x040020F3 RID: 8435
		private string dISCOUNTField;

		// Token: 0x040020F4 RID: 8436
		private string sLISTField;

		// Token: 0x040020F5 RID: 8437
		private string pOPMField;

		// Token: 0x040020F6 RID: 8438
		private string uPDATEField;

		// Token: 0x040020F7 RID: 8439
		private string mMSField;
	}
}
