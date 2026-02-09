using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C5 RID: 1221
	public class CT_RevisionCellChange
	{
		// Token: 0x06002F52 RID: 12114 RVA: 0x00079884 File Offset: 0x00077A84
		public CT_RevisionCellChange()
		{
			this.extLstField = new CT_ExtensionList();
			this.ndxfField = new CT_Dxf();
			this.odxfField = new CT_Dxf();
			this.ncField = new CT_Cell();
			this.ocField = new CT_Cell();
			this.uaField = false;
			this.raField = false;
			this.odxf1Field = false;
			this.xfDxfField = false;
			this.sField = false;
			this.dxfField = false;
			this.quotePrefixField = false;
			this.oldQuotePrefixField = false;
			this.phField = false;
			this.oldPhField = false;
			this.endOfListFormulaUpdateField = false;
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x0007991B File Offset: 0x00077B1B
		// (set) Token: 0x06002F54 RID: 12116 RVA: 0x00079923 File Offset: 0x00077B23
		public CT_Cell oc
		{
			get
			{
				return this.ocField;
			}
			set
			{
				this.ocField = value;
			}
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x0007992C File Offset: 0x00077B2C
		// (set) Token: 0x06002F56 RID: 12118 RVA: 0x00079934 File Offset: 0x00077B34
		public CT_Cell nc
		{
			get
			{
				return this.ncField;
			}
			set
			{
				this.ncField = value;
			}
		}

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x0007993D File Offset: 0x00077B3D
		// (set) Token: 0x06002F58 RID: 12120 RVA: 0x00079945 File Offset: 0x00077B45
		public CT_Dxf odxf
		{
			get
			{
				return this.odxfField;
			}
			set
			{
				this.odxfField = value;
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x0007994E File Offset: 0x00077B4E
		// (set) Token: 0x06002F5A RID: 12122 RVA: 0x00079956 File Offset: 0x00077B56
		public CT_Dxf ndxf
		{
			get
			{
				return this.ndxfField;
			}
			set
			{
				this.ndxfField = value;
			}
		}

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x0007995F File Offset: 0x00077B5F
		// (set) Token: 0x06002F5C RID: 12124 RVA: 0x00079967 File Offset: 0x00077B67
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

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x00079970 File Offset: 0x00077B70
		// (set) Token: 0x06002F5E RID: 12126 RVA: 0x00079978 File Offset: 0x00077B78
		public uint rId
		{
			get
			{
				return this.rIdField;
			}
			set
			{
				this.rIdField = value;
			}
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x00079981 File Offset: 0x00077B81
		// (set) Token: 0x06002F60 RID: 12128 RVA: 0x00079989 File Offset: 0x00077B89
		[DefaultValue(false)]
		public bool ua
		{
			get
			{
				return this.uaField;
			}
			set
			{
				this.uaField = value;
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06002F61 RID: 12129 RVA: 0x00079992 File Offset: 0x00077B92
		// (set) Token: 0x06002F62 RID: 12130 RVA: 0x0007999A File Offset: 0x00077B9A
		[DefaultValue(false)]
		public bool ra
		{
			get
			{
				return this.raField;
			}
			set
			{
				this.raField = value;
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x000799A3 File Offset: 0x00077BA3
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x000799AB File Offset: 0x00077BAB
		public uint sId
		{
			get
			{
				return this.sIdField;
			}
			set
			{
				this.sIdField = value;
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x000799B4 File Offset: 0x00077BB4
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x000799BC File Offset: 0x00077BBC
		[DefaultValue(false)]
		public bool odxf1
		{
			get
			{
				return this.odxf1Field;
			}
			set
			{
				this.odxf1Field = value;
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x000799C5 File Offset: 0x00077BC5
		// (set) Token: 0x06002F68 RID: 12136 RVA: 0x000799CD File Offset: 0x00077BCD
		[DefaultValue(false)]
		public bool xfDxf
		{
			get
			{
				return this.xfDxfField;
			}
			set
			{
				this.xfDxfField = value;
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06002F69 RID: 12137 RVA: 0x000799D6 File Offset: 0x00077BD6
		// (set) Token: 0x06002F6A RID: 12138 RVA: 0x000799DE File Offset: 0x00077BDE
		[DefaultValue(false)]
		public bool s
		{
			get
			{
				return this.sField;
			}
			set
			{
				this.sField = value;
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000799E7 File Offset: 0x00077BE7
		// (set) Token: 0x06002F6C RID: 12140 RVA: 0x000799EF File Offset: 0x00077BEF
		[DefaultValue(false)]
		public bool dxf
		{
			get
			{
				return this.dxfField;
			}
			set
			{
				this.dxfField = value;
			}
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x000799F8 File Offset: 0x00077BF8
		// (set) Token: 0x06002F6E RID: 12142 RVA: 0x00079A00 File Offset: 0x00077C00
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
			}
		}

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x00079A09 File Offset: 0x00077C09
		// (set) Token: 0x06002F70 RID: 12144 RVA: 0x00079A11 File Offset: 0x00077C11
		[XmlIgnore]
		public bool numFmtIdSpecified
		{
			get
			{
				return this.numFmtIdFieldSpecified;
			}
			set
			{
				this.numFmtIdFieldSpecified = value;
			}
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x00079A1A File Offset: 0x00077C1A
		// (set) Token: 0x06002F72 RID: 12146 RVA: 0x00079A22 File Offset: 0x00077C22
		[DefaultValue(false)]
		public bool quotePrefix
		{
			get
			{
				return this.quotePrefixField;
			}
			set
			{
				this.quotePrefixField = value;
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x00079A2B File Offset: 0x00077C2B
		// (set) Token: 0x06002F74 RID: 12148 RVA: 0x00079A33 File Offset: 0x00077C33
		[DefaultValue(false)]
		public bool oldQuotePrefix
		{
			get
			{
				return this.oldQuotePrefixField;
			}
			set
			{
				this.oldQuotePrefixField = value;
			}
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x00079A3C File Offset: 0x00077C3C
		// (set) Token: 0x06002F76 RID: 12150 RVA: 0x00079A44 File Offset: 0x00077C44
		[DefaultValue(false)]
		public bool ph
		{
			get
			{
				return this.phField;
			}
			set
			{
				this.phField = value;
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x00079A4D File Offset: 0x00077C4D
		// (set) Token: 0x06002F78 RID: 12152 RVA: 0x00079A55 File Offset: 0x00077C55
		[DefaultValue(false)]
		public bool oldPh
		{
			get
			{
				return this.oldPhField;
			}
			set
			{
				this.oldPhField = value;
			}
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x00079A5E File Offset: 0x00077C5E
		// (set) Token: 0x06002F7A RID: 12154 RVA: 0x00079A66 File Offset: 0x00077C66
		[DefaultValue(false)]
		public bool endOfListFormulaUpdate
		{
			get
			{
				return this.endOfListFormulaUpdateField;
			}
			set
			{
				this.endOfListFormulaUpdateField = value;
			}
		}

		// Token: 0x04001EA1 RID: 7841
		private CT_Cell ocField;

		// Token: 0x04001EA2 RID: 7842
		private CT_Cell ncField;

		// Token: 0x04001EA3 RID: 7843
		private CT_Dxf odxfField;

		// Token: 0x04001EA4 RID: 7844
		private CT_Dxf ndxfField;

		// Token: 0x04001EA5 RID: 7845
		private CT_ExtensionList extLstField;

		// Token: 0x04001EA6 RID: 7846
		private uint rIdField;

		// Token: 0x04001EA7 RID: 7847
		private bool uaField;

		// Token: 0x04001EA8 RID: 7848
		private bool raField;

		// Token: 0x04001EA9 RID: 7849
		private uint sIdField;

		// Token: 0x04001EAA RID: 7850
		private bool odxf1Field;

		// Token: 0x04001EAB RID: 7851
		private bool xfDxfField;

		// Token: 0x04001EAC RID: 7852
		private bool sField;

		// Token: 0x04001EAD RID: 7853
		private bool dxfField;

		// Token: 0x04001EAE RID: 7854
		private uint numFmtIdField;

		// Token: 0x04001EAF RID: 7855
		private bool numFmtIdFieldSpecified;

		// Token: 0x04001EB0 RID: 7856
		private bool quotePrefixField;

		// Token: 0x04001EB1 RID: 7857
		private bool oldQuotePrefixField;

		// Token: 0x04001EB2 RID: 7858
		private bool phField;

		// Token: 0x04001EB3 RID: 7859
		private bool oldPhField;

		// Token: 0x04001EB4 RID: 7860
		private bool endOfListFormulaUpdateField;
	}
}
