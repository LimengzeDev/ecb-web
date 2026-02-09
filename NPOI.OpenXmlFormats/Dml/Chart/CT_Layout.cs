using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000099 RID: 153
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Layout
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		public static CT_Layout Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Layout ct_Layout = new CT_Layout();
			ct_Layout.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "manualLayout")
				{
					ct_Layout.manualLayout = CT_ManualLayout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Layout.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Layout;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0000D290 File Offset: 0x0000B490
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.manualLayout != null)
			{
				this.manualLayout.Write(sw, "manualLayout");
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

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000D338 File Offset: 0x0000B538
		public bool IsSetManualLayout()
		{
			return this.manualLayout != null;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0000D346 File Offset: 0x0000B546
		public CT_ManualLayout AddNewManualLayout()
		{
			this.manualLayoutField = new CT_ManualLayout();
			return this.manualLayoutField;
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0000D359 File Offset: 0x0000B559
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0000D361 File Offset: 0x0000B561
		[XmlElement(Order = 0)]
		public CT_ManualLayout manualLayout
		{
			get
			{
				return this.manualLayoutField;
			}
			set
			{
				this.manualLayoutField = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0000D36A File Offset: 0x0000B56A
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0000D372 File Offset: 0x0000B572
		[XmlElement(Order = 1)]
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

		// Token: 0x04000363 RID: 867
		private CT_ManualLayout manualLayoutField;

		// Token: 0x04000364 RID: 868
		private List<CT_Extension> extLstField;
	}
}
