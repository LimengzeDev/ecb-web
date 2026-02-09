using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004BE RID: 1214
	public class CT_RevisionHeader
	{
		// Token: 0x06002F01 RID: 12033 RVA: 0x00079592 File Offset: 0x00077792
		public CT_RevisionHeader()
		{
			this.extLstField = new CT_ExtensionList();
			this.reviewedListField = new CT_ReviewedRevisions();
			this.sheetIdMapField = new CT_SheetIdMap();
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x000795BB File Offset: 0x000777BB
		// (set) Token: 0x06002F03 RID: 12035 RVA: 0x000795C3 File Offset: 0x000777C3
		public CT_SheetIdMap sheetIdMap
		{
			get
			{
				return this.sheetIdMapField;
			}
			set
			{
				this.sheetIdMapField = value;
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x000795CC File Offset: 0x000777CC
		// (set) Token: 0x06002F05 RID: 12037 RVA: 0x000795D4 File Offset: 0x000777D4
		public CT_ReviewedRevisions reviewedList
		{
			get
			{
				return this.reviewedListField;
			}
			set
			{
				this.reviewedListField = value;
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x000795DD File Offset: 0x000777DD
		// (set) Token: 0x06002F07 RID: 12039 RVA: 0x000795E5 File Offset: 0x000777E5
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

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x000795EE File Offset: 0x000777EE
		// (set) Token: 0x06002F09 RID: 12041 RVA: 0x000795F6 File Offset: 0x000777F6
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06002F0A RID: 12042 RVA: 0x000795FF File Offset: 0x000777FF
		// (set) Token: 0x06002F0B RID: 12043 RVA: 0x00079607 File Offset: 0x00077807
		public DateTime dateTime
		{
			get
			{
				return this.dateTimeField;
			}
			set
			{
				this.dateTimeField = value;
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06002F0C RID: 12044 RVA: 0x00079610 File Offset: 0x00077810
		// (set) Token: 0x06002F0D RID: 12045 RVA: 0x00079618 File Offset: 0x00077818
		public uint maxSheetId
		{
			get
			{
				return this.maxSheetIdField;
			}
			set
			{
				this.maxSheetIdField = value;
			}
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x00079621 File Offset: 0x00077821
		// (set) Token: 0x06002F0F RID: 12047 RVA: 0x00079629 File Offset: 0x00077829
		public string userName
		{
			get
			{
				return this.userNameField;
			}
			set
			{
				this.userNameField = value;
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06002F10 RID: 12048 RVA: 0x00079632 File Offset: 0x00077832
		// (set) Token: 0x06002F11 RID: 12049 RVA: 0x0007963A File Offset: 0x0007783A
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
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

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x00079643 File Offset: 0x00077843
		// (set) Token: 0x06002F13 RID: 12051 RVA: 0x0007964B File Offset: 0x0007784B
		public uint minRId
		{
			get
			{
				return this.minRIdField;
			}
			set
			{
				this.minRIdField = value;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x00079654 File Offset: 0x00077854
		// (set) Token: 0x06002F15 RID: 12053 RVA: 0x0007965C File Offset: 0x0007785C
		[XmlIgnore]
		public bool minRIdSpecified
		{
			get
			{
				return this.minRIdFieldSpecified;
			}
			set
			{
				this.minRIdFieldSpecified = value;
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x00079665 File Offset: 0x00077865
		// (set) Token: 0x06002F17 RID: 12055 RVA: 0x0007966D File Offset: 0x0007786D
		public uint maxRId
		{
			get
			{
				return this.maxRIdField;
			}
			set
			{
				this.maxRIdField = value;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x00079676 File Offset: 0x00077876
		// (set) Token: 0x06002F19 RID: 12057 RVA: 0x0007967E File Offset: 0x0007787E
		[XmlIgnore]
		public bool maxRIdSpecified
		{
			get
			{
				return this.maxRIdFieldSpecified;
			}
			set
			{
				this.maxRIdFieldSpecified = value;
			}
		}

		// Token: 0x04001E7C RID: 7804
		private CT_SheetIdMap sheetIdMapField;

		// Token: 0x04001E7D RID: 7805
		private CT_ReviewedRevisions reviewedListField;

		// Token: 0x04001E7E RID: 7806
		private CT_ExtensionList extLstField;

		// Token: 0x04001E7F RID: 7807
		private string guidField;

		// Token: 0x04001E80 RID: 7808
		private DateTime dateTimeField;

		// Token: 0x04001E81 RID: 7809
		private uint maxSheetIdField;

		// Token: 0x04001E82 RID: 7810
		private string userNameField;

		// Token: 0x04001E83 RID: 7811
		private string idField;

		// Token: 0x04001E84 RID: 7812
		private uint minRIdField;

		// Token: 0x04001E85 RID: 7813
		private bool minRIdFieldSpecified;

		// Token: 0x04001E86 RID: 7814
		private uint maxRIdField;

		// Token: 0x04001E87 RID: 7815
		private bool maxRIdFieldSpecified;
	}
}
