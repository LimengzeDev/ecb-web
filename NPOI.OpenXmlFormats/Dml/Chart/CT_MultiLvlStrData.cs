using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E6 RID: 230
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MultiLvlStrData
	{
		// Token: 0x060008AD RID: 2221 RVA: 0x00014A2C File Offset: 0x00012C2C
		public static CT_MultiLvlStrData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MultiLvlStrData ct_MultiLvlStrData = new CT_MultiLvlStrData();
			ct_MultiLvlStrData.lvl = new List<CT_StrVal>();
			ct_MultiLvlStrData.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ptCount")
				{
					ct_MultiLvlStrData.ptCount = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl")
				{
					ct_MultiLvlStrData.lvl.Add(CT_StrVal.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_MultiLvlStrData.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MultiLvlStrData;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00014B0C File Offset: 0x00012D0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.ptCount != null)
			{
				this.ptCount.Write(sw, "ptCount");
			}
			if (this.lvl != null)
			{
				foreach (CT_StrVal ct_StrVal in this.lvl)
				{
					ct_StrVal.Write(sw, "lvl");
				}
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00014C0C File Offset: 0x00012E0C
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00014C14 File Offset: 0x00012E14
		[XmlElement(Order = 0)]
		public CT_UnsignedInt ptCount
		{
			get
			{
				return this.ptCountField;
			}
			set
			{
				this.ptCountField = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00014C1D File Offset: 0x00012E1D
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00014C25 File Offset: 0x00012E25
		[XmlElement(Order = 1)]
		public List<CT_StrVal> lvl
		{
			get
			{
				return this.lvlField;
			}
			set
			{
				this.lvlField = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00014C2E File Offset: 0x00012E2E
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00014C36 File Offset: 0x00012E36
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

		// Token: 0x040004C6 RID: 1222
		private CT_UnsignedInt ptCountField;

		// Token: 0x040004C7 RID: 1223
		private List<CT_StrVal> lvlField;

		// Token: 0x040004C8 RID: 1224
		private List<CT_Extension> extLstField;
	}
}
