using System;
using System.Collections.Generic;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000362 RID: 866
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Div
	{
		// Token: 0x06002348 RID: 9032 RVA: 0x0005AB40 File Offset: 0x00058D40
		public CT_Div()
		{
			this.divsChildField = new List<CT_Divs>();
			this.divBdrField = new CT_DivBdr();
			this.marBottomField = new CT_SignedTwipsMeasure();
			this.marTopField = new CT_SignedTwipsMeasure();
			this.marRightField = new CT_SignedTwipsMeasure();
			this.marLeftField = new CT_SignedTwipsMeasure();
			this.bodyDivField = new CT_OnOff();
			this.blockQuoteField = new CT_OnOff();
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x0005ABAB File Offset: 0x00058DAB
		// (set) Token: 0x0600234A RID: 9034 RVA: 0x0005ABB3 File Offset: 0x00058DB3
		[XmlElement(Order = 0)]
		public CT_OnOff blockQuote
		{
			get
			{
				return this.blockQuoteField;
			}
			set
			{
				this.blockQuoteField = value;
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x0600234B RID: 9035 RVA: 0x0005ABBC File Offset: 0x00058DBC
		// (set) Token: 0x0600234C RID: 9036 RVA: 0x0005ABC4 File Offset: 0x00058DC4
		[XmlElement(Order = 1)]
		public CT_OnOff bodyDiv
		{
			get
			{
				return this.bodyDivField;
			}
			set
			{
				this.bodyDivField = value;
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x0005ABCD File Offset: 0x00058DCD
		// (set) Token: 0x0600234E RID: 9038 RVA: 0x0005ABD5 File Offset: 0x00058DD5
		[XmlElement(Order = 2)]
		public CT_SignedTwipsMeasure marLeft
		{
			get
			{
				return this.marLeftField;
			}
			set
			{
				this.marLeftField = value;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x0600234F RID: 9039 RVA: 0x0005ABDE File Offset: 0x00058DDE
		// (set) Token: 0x06002350 RID: 9040 RVA: 0x0005ABE6 File Offset: 0x00058DE6
		[XmlElement(Order = 3)]
		public CT_SignedTwipsMeasure marRight
		{
			get
			{
				return this.marRightField;
			}
			set
			{
				this.marRightField = value;
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06002351 RID: 9041 RVA: 0x0005ABEF File Offset: 0x00058DEF
		// (set) Token: 0x06002352 RID: 9042 RVA: 0x0005ABF7 File Offset: 0x00058DF7
		[XmlElement(Order = 4)]
		public CT_SignedTwipsMeasure marTop
		{
			get
			{
				return this.marTopField;
			}
			set
			{
				this.marTopField = value;
			}
		}

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x0005AC00 File Offset: 0x00058E00
		// (set) Token: 0x06002354 RID: 9044 RVA: 0x0005AC08 File Offset: 0x00058E08
		[XmlElement(Order = 5)]
		public CT_SignedTwipsMeasure marBottom
		{
			get
			{
				return this.marBottomField;
			}
			set
			{
				this.marBottomField = value;
			}
		}

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x0005AC11 File Offset: 0x00058E11
		// (set) Token: 0x06002356 RID: 9046 RVA: 0x0005AC19 File Offset: 0x00058E19
		[XmlElement(Order = 6)]
		public CT_DivBdr divBdr
		{
			get
			{
				return this.divBdrField;
			}
			set
			{
				this.divBdrField = value;
			}
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06002357 RID: 9047 RVA: 0x0005AC22 File Offset: 0x00058E22
		// (set) Token: 0x06002358 RID: 9048 RVA: 0x0005AC2A File Offset: 0x00058E2A
		[XmlElement("divsChild", Order = 7)]
		public List<CT_Divs> divsChild
		{
			get
			{
				return this.divsChildField;
			}
			set
			{
				this.divsChildField = value;
			}
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x0005AC33 File Offset: 0x00058E33
		// (set) Token: 0x0600235A RID: 9050 RVA: 0x0005AC3B File Offset: 0x00058E3B
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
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

		// Token: 0x04001431 RID: 5169
		private CT_OnOff blockQuoteField;

		// Token: 0x04001432 RID: 5170
		private CT_OnOff bodyDivField;

		// Token: 0x04001433 RID: 5171
		private CT_SignedTwipsMeasure marLeftField;

		// Token: 0x04001434 RID: 5172
		private CT_SignedTwipsMeasure marRightField;

		// Token: 0x04001435 RID: 5173
		private CT_SignedTwipsMeasure marTopField;

		// Token: 0x04001436 RID: 5174
		private CT_SignedTwipsMeasure marBottomField;

		// Token: 0x04001437 RID: 5175
		private CT_DivBdr divBdrField;

		// Token: 0x04001438 RID: 5176
		private List<CT_Divs> divsChildField;

		// Token: 0x04001439 RID: 5177
		private string idField;
	}
}
