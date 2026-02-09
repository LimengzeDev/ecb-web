using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000048 RID: 72
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_Cxn
	{
		// Token: 0x0600031B RID: 795 RVA: 0x00009DE0 File Offset: 0x00007FE0
		public CT_Cxn()
		{
			this.typeField = ST_CxnType.parOf;
			this.parTransIdField = "0";
			this.sibTransIdField = "0";
			this.presIdField = "";
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00009E10 File Offset: 0x00008010
		// (set) Token: 0x0600031D RID: 797 RVA: 0x00009E18 File Offset: 0x00008018
		[XmlElement(Order = 0)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00009E21 File Offset: 0x00008021
		// (set) Token: 0x0600031F RID: 799 RVA: 0x00009E29 File Offset: 0x00008029
		[XmlAttribute]
		public string modelId
		{
			get
			{
				return this.modelIdField;
			}
			set
			{
				this.modelIdField = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00009E32 File Offset: 0x00008032
		// (set) Token: 0x06000321 RID: 801 RVA: 0x00009E3A File Offset: 0x0000803A
		[DefaultValue(ST_CxnType.parOf)]
		[XmlAttribute]
		public ST_CxnType type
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

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000322 RID: 802 RVA: 0x00009E43 File Offset: 0x00008043
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00009E4B File Offset: 0x0000804B
		[XmlAttribute]
		public string srcId
		{
			get
			{
				return this.srcIdField;
			}
			set
			{
				this.srcIdField = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00009E54 File Offset: 0x00008054
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00009E5C File Offset: 0x0000805C
		[XmlAttribute]
		public string destId
		{
			get
			{
				return this.destIdField;
			}
			set
			{
				this.destIdField = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00009E65 File Offset: 0x00008065
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00009E6D File Offset: 0x0000806D
		[XmlAttribute]
		public uint srcOrd
		{
			get
			{
				return this.srcOrdField;
			}
			set
			{
				this.srcOrdField = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00009E76 File Offset: 0x00008076
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00009E7E File Offset: 0x0000807E
		[XmlAttribute]
		public uint destOrd
		{
			get
			{
				return this.destOrdField;
			}
			set
			{
				this.destOrdField = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00009E87 File Offset: 0x00008087
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00009E8F File Offset: 0x0000808F
		[DefaultValue("0")]
		[XmlAttribute]
		public string parTransId
		{
			get
			{
				return this.parTransIdField;
			}
			set
			{
				this.parTransIdField = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00009E98 File Offset: 0x00008098
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00009EA0 File Offset: 0x000080A0
		[DefaultValue("0")]
		[XmlAttribute]
		public string sibTransId
		{
			get
			{
				return this.sibTransIdField;
			}
			set
			{
				this.sibTransIdField = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00009EA9 File Offset: 0x000080A9
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00009EB1 File Offset: 0x000080B1
		[XmlAttribute]
		[DefaultValue("")]
		public string presId
		{
			get
			{
				return this.presIdField;
			}
			set
			{
				this.presIdField = value;
			}
		}

		// Token: 0x04000161 RID: 353
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000162 RID: 354
		private string modelIdField;

		// Token: 0x04000163 RID: 355
		private ST_CxnType typeField;

		// Token: 0x04000164 RID: 356
		private string srcIdField;

		// Token: 0x04000165 RID: 357
		private string destIdField;

		// Token: 0x04000166 RID: 358
		private uint srcOrdField;

		// Token: 0x04000167 RID: 359
		private uint destOrdField;

		// Token: 0x04000168 RID: 360
		private string parTransIdField;

		// Token: 0x04000169 RID: 361
		private string sibTransIdField;

		// Token: 0x0400016A RID: 362
		private string presIdField;
	}
}
