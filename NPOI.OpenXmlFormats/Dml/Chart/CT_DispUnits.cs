using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C1 RID: 193
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_DispUnits
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x00010D96 File Offset: 0x0000EF96
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00010D9E File Offset: 0x0000EF9E
		public CT_BuiltInUnit builtInUnit
		{
			get
			{
				return this.builtInUnitField;
			}
			set
			{
				this.builtInUnitField = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00010DA7 File Offset: 0x0000EFA7
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00010DAF File Offset: 0x0000EFAF
		[XmlElement(Order = 0)]
		public CT_Double custUnit
		{
			get
			{
				return this.custUnitField;
			}
			set
			{
				this.custUnitField = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00010DB8 File Offset: 0x0000EFB8
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x00010DC0 File Offset: 0x0000EFC0
		[XmlElement(Order = 1)]
		public CT_DispUnitsLbl dispUnitsLbl
		{
			get
			{
				return this.dispUnitsLblField;
			}
			set
			{
				this.dispUnitsLblField = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00010DC9 File Offset: 0x0000EFC9
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00010DD1 File Offset: 0x0000EFD1
		[XmlElement(Order = 2)]
		public List<CT_Extension> extLst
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

		// Token: 0x0600073E RID: 1854 RVA: 0x00010DDA File Offset: 0x0000EFDA
		internal static CT_DispUnits Parse(XmlNode childNode, XmlNamespaceManager namespaceManager)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00010DE1 File Offset: 0x0000EFE1
		internal void Write(StreamWriter sw, string p)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000410 RID: 1040
		private CT_DispUnitsLbl dispUnitsLblField;

		// Token: 0x04000411 RID: 1041
		private List<CT_Extension> extLstField;

		// Token: 0x04000412 RID: 1042
		private CT_BuiltInUnit builtInUnitField;

		// Token: 0x04000413 RID: 1043
		private CT_Double custUnitField;
	}
}
