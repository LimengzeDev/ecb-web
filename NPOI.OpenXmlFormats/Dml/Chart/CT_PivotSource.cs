using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000FC RID: 252
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_PivotSource
	{
		// Token: 0x0600098D RID: 2445 RVA: 0x00017648 File Offset: 0x00015848
		public static CT_PivotSource Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotSource ct_PivotSource = new CT_PivotSource();
			ct_PivotSource.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "name")
				{
					ct_PivotSource.name = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "fmtId")
				{
					ct_PivotSource.fmtId = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotSource.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotSource;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00017718 File Offset: 0x00015918
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.name != null)
			{
				sw.Write(string.Format("<name>{0}</name>", this.name));
			}
			if (this.fmtId != null)
			{
				this.fmtId.Write(sw, "fmtId");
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

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x000177DC File Offset: 0x000159DC
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x000177E4 File Offset: 0x000159E4
		[XmlElement(Order = 0)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x000177ED File Offset: 0x000159ED
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x000177F5 File Offset: 0x000159F5
		[XmlElement(Order = 1)]
		public CT_UnsignedInt fmtId
		{
			get
			{
				return this.fmtIdField;
			}
			set
			{
				this.fmtIdField = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x000177FE File Offset: 0x000159FE
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00017806 File Offset: 0x00015A06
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

		// Token: 0x04000523 RID: 1315
		private string nameField;

		// Token: 0x04000524 RID: 1316
		private CT_UnsignedInt fmtIdField;

		// Token: 0x04000525 RID: 1317
		private List<CT_Extension> extLstField;
	}
}
