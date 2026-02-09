using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000260 RID: 608
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "calcChain")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CalcChain
	{
		// Token: 0x060019AE RID: 6574 RVA: 0x0003D957 File Offset: 0x0003BB57
		public int SizeOfCArray()
		{
			return this.c.Count;
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0003D964 File Offset: 0x0003BB64
		public CT_CalcCell GetCArray(int index)
		{
			return this.c[index];
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x0003D972 File Offset: 0x0003BB72
		public void AddC(CT_CalcCell cell)
		{
			this.c.Add(cell);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0003D980 File Offset: 0x0003BB80
		public void RemoveC(int index)
		{
			this.c.RemoveAt(index);
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x0003D98E File Offset: 0x0003BB8E
		// (set) Token: 0x060019B3 RID: 6579 RVA: 0x0003D996 File Offset: 0x0003BB96
		[XmlElement("c")]
		public List<CT_CalcCell> c
		{
			get
			{
				return this.cField;
			}
			set
			{
				this.cField = value;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x0003D99F File Offset: 0x0003BB9F
		// (set) Token: 0x060019B5 RID: 6581 RVA: 0x0003D9A7 File Offset: 0x0003BBA7
		[XmlElement("extLst")]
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

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x0003D9B0 File Offset: 0x0003BBB0
		[XmlIgnore]
		public bool extLstSpecified
		{
			get
			{
				return null != this.extLst;
			}
		}

		// Token: 0x04000DEC RID: 3564
		private List<CT_CalcCell> cField = new List<CT_CalcCell>();

		// Token: 0x04000DED RID: 3565
		private CT_ExtensionList extLstField;
	}
}
