using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A2 RID: 162
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Scaling
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x0000E4F4 File Offset: 0x0000C6F4
		public static CT_Scaling Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Scaling ct_Scaling = new CT_Scaling();
			ct_Scaling.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "logBase")
				{
					ct_Scaling.logBase = CT_LogBase.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "orientation")
				{
					ct_Scaling.orientation = CT_Orientation.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "max")
				{
					ct_Scaling.max = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "min")
				{
					ct_Scaling.min = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Scaling.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Scaling;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0000E610 File Offset: 0x0000C810
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.logBase != null)
			{
				this.logBase.Write(sw, "logBase");
			}
			if (this.orientation != null)
			{
				this.orientation.Write(sw, "orientation");
			}
			if (this.max != null)
			{
				this.max.Write(sw, "max");
			}
			if (this.min != null)
			{
				this.min.Write(sw, "min");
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

		// Token: 0x06000633 RID: 1587 RVA: 0x0000E704 File Offset: 0x0000C904
		public bool IsSetOrientation()
		{
			return this.orientationField != null;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0000E712 File Offset: 0x0000C912
		public CT_Orientation AddNewOrientation()
		{
			this.orientationField = new CT_Orientation();
			return this.orientationField;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0000E725 File Offset: 0x0000C925
		public bool IsSetLogBase()
		{
			return this.logBaseField != null;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0000E733 File Offset: 0x0000C933
		public CT_LogBase AddNewLogBase()
		{
			this.logBaseField = new CT_LogBase();
			return this.logBaseField;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0000E746 File Offset: 0x0000C946
		public bool IsSetMax()
		{
			return this.maxField != null;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0000E754 File Offset: 0x0000C954
		public CT_Double AddNewMax()
		{
			this.maxField = new CT_Double();
			return this.maxField;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0000E767 File Offset: 0x0000C967
		public bool IsSetMin()
		{
			return this.minField != null;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0000E775 File Offset: 0x0000C975
		public CT_Double AddNewMin()
		{
			this.minField = new CT_Double();
			return this.minField;
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0000E788 File Offset: 0x0000C988
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0000E790 File Offset: 0x0000C990
		[XmlElement(Order = 0)]
		public CT_LogBase logBase
		{
			get
			{
				return this.logBaseField;
			}
			set
			{
				this.logBaseField = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000E799 File Offset: 0x0000C999
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0000E7A1 File Offset: 0x0000C9A1
		[XmlElement(Order = 1)]
		public CT_Orientation orientation
		{
			get
			{
				return this.orientationField;
			}
			set
			{
				this.orientationField = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0000E7AA File Offset: 0x0000C9AA
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0000E7B2 File Offset: 0x0000C9B2
		[XmlElement(Order = 2)]
		public CT_Double max
		{
			get
			{
				return this.maxField;
			}
			set
			{
				this.maxField = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000E7BB File Offset: 0x0000C9BB
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0000E7C3 File Offset: 0x0000C9C3
		[XmlElement(Order = 3)]
		public CT_Double min
		{
			get
			{
				return this.minField;
			}
			set
			{
				this.minField = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000E7CC File Offset: 0x0000C9CC
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
		[XmlElement(Order = 4)]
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

		// Token: 0x04000392 RID: 914
		private CT_LogBase logBaseField;

		// Token: 0x04000393 RID: 915
		private CT_Orientation orientationField;

		// Token: 0x04000394 RID: 916
		private CT_Double maxField;

		// Token: 0x04000395 RID: 917
		private CT_Double minField;

		// Token: 0x04000396 RID: 918
		private List<CT_Extension> extLstField;
	}
}
