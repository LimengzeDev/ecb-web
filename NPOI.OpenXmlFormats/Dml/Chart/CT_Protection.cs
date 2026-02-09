using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000FB RID: 251
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Protection
	{
		// Token: 0x06000980 RID: 2432 RVA: 0x00017428 File Offset: 0x00015628
		public static CT_Protection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Protection ct_Protection = new CT_Protection();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "chartObject")
				{
					ct_Protection.chartObject = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "data")
				{
					ct_Protection.data = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formatting")
				{
					ct_Protection.formatting = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "selection")
				{
					ct_Protection.selection = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "userInterface")
				{
					ct_Protection.userInterface = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Protection;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00017534 File Offset: 0x00015734
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.chartObject != null)
			{
				this.chartObject.Write(sw, "chartObject");
			}
			if (this.data != null)
			{
				this.data.Write(sw, "data");
			}
			if (this.formatting != null)
			{
				this.formatting.Write(sw, "formatting");
			}
			if (this.selection != null)
			{
				this.selection.Write(sw, "selection");
			}
			if (this.userInterface != null)
			{
				this.userInterface.Write(sw, "userInterface");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x000175EB File Offset: 0x000157EB
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x000175F3 File Offset: 0x000157F3
		[XmlElement(Order = 0)]
		public CT_Boolean chartObject
		{
			get
			{
				return this.chartObjectField;
			}
			set
			{
				this.chartObjectField = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000175FC File Offset: 0x000157FC
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x00017604 File Offset: 0x00015804
		[XmlElement(Order = 1)]
		public CT_Boolean data
		{
			get
			{
				return this.dataField;
			}
			set
			{
				this.dataField = value;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0001760D File Offset: 0x0001580D
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x00017615 File Offset: 0x00015815
		[XmlElement(Order = 2)]
		public CT_Boolean formatting
		{
			get
			{
				return this.formattingField;
			}
			set
			{
				this.formattingField = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0001761E File Offset: 0x0001581E
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x00017626 File Offset: 0x00015826
		[XmlElement(Order = 3)]
		public CT_Boolean selection
		{
			get
			{
				return this.selectionField;
			}
			set
			{
				this.selectionField = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0001762F File Offset: 0x0001582F
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x00017637 File Offset: 0x00015837
		[XmlElement(Order = 4)]
		public CT_Boolean userInterface
		{
			get
			{
				return this.userInterfaceField;
			}
			set
			{
				this.userInterfaceField = value;
			}
		}

		// Token: 0x0400051E RID: 1310
		private CT_Boolean chartObjectField;

		// Token: 0x0400051F RID: 1311
		private CT_Boolean dataField;

		// Token: 0x04000520 RID: 1312
		private CT_Boolean formattingField;

		// Token: 0x04000521 RID: 1313
		private CT_Boolean selectionField;

		// Token: 0x04000522 RID: 1314
		private CT_Boolean userInterfaceField;
	}
}
