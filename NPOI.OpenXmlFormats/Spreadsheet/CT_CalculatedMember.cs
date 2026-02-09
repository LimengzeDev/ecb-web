using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200021E RID: 542
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_CalculatedMember
	{
		// Token: 0x0600154C RID: 5452 RVA: 0x00032F80 File Offset: 0x00031180
		public static CT_CalculatedMember Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CalculatedMember ct_CalculatedMember = new CT_CalculatedMember();
			ct_CalculatedMember.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_CalculatedMember.mdx = XmlHelper.ReadString(node.Attributes["mdx"]);
			ct_CalculatedMember.memberName = XmlHelper.ReadString(node.Attributes["memberName"]);
			ct_CalculatedMember.hierarchy = XmlHelper.ReadString(node.Attributes["hierarchy"]);
			ct_CalculatedMember.parent = XmlHelper.ReadString(node.Attributes["parent"]);
			if (node.Attributes["solveOrder"] != null)
			{
				ct_CalculatedMember.solveOrder = XmlHelper.ReadInt(node.Attributes["solveOrder"]);
			}
			if (node.Attributes["set"] != null)
			{
				ct_CalculatedMember.set = XmlHelper.ReadBool(node.Attributes["set"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_CalculatedMember.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CalculatedMember;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000330E0 File Offset: 0x000312E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "mdx", this.mdx);
			XmlHelper.WriteAttribute(sw, "memberName", this.memberName);
			XmlHelper.WriteAttribute(sw, "hierarchy", this.hierarchy);
			XmlHelper.WriteAttribute(sw, "parent", this.parent);
			XmlHelper.WriteAttribute(sw, "solveOrder", this.solveOrder);
			XmlHelper.WriteAttribute(sw, "set", this.set);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000331AA File Offset: 0x000313AA
		public CT_CalculatedMember()
		{
			this.extLstField = new CT_ExtensionList();
			this.solveOrderField = 0;
			this.setField = false;
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x000331CB File Offset: 0x000313CB
		// (set) Token: 0x06001550 RID: 5456 RVA: 0x000331D3 File Offset: 0x000313D3
		[XmlElement(Order = 0)]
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

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x000331DC File Offset: 0x000313DC
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x000331E4 File Offset: 0x000313E4
		[XmlAttribute]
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

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x000331ED File Offset: 0x000313ED
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x000331F5 File Offset: 0x000313F5
		[XmlAttribute]
		public string mdx
		{
			get
			{
				return this.mdxField;
			}
			set
			{
				this.mdxField = value;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x000331FE File Offset: 0x000313FE
		// (set) Token: 0x06001556 RID: 5462 RVA: 0x00033206 File Offset: 0x00031406
		[XmlAttribute]
		public string memberName
		{
			get
			{
				return this.memberNameField;
			}
			set
			{
				this.memberNameField = value;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x0003320F File Offset: 0x0003140F
		// (set) Token: 0x06001558 RID: 5464 RVA: 0x00033217 File Offset: 0x00031417
		[XmlAttribute]
		public string hierarchy
		{
			get
			{
				return this.hierarchyField;
			}
			set
			{
				this.hierarchyField = value;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x00033220 File Offset: 0x00031420
		// (set) Token: 0x0600155A RID: 5466 RVA: 0x00033228 File Offset: 0x00031428
		[XmlAttribute]
		public string parent
		{
			get
			{
				return this.parentField;
			}
			set
			{
				this.parentField = value;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x00033231 File Offset: 0x00031431
		// (set) Token: 0x0600155C RID: 5468 RVA: 0x00033239 File Offset: 0x00031439
		[XmlAttribute]
		[DefaultValue(0)]
		public int solveOrder
		{
			get
			{
				return this.solveOrderField;
			}
			set
			{
				this.solveOrderField = value;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x00033242 File Offset: 0x00031442
		// (set) Token: 0x0600155E RID: 5470 RVA: 0x0003324A File Offset: 0x0003144A
		[XmlAttribute]
		[DefaultValue(false)]
		public bool set
		{
			get
			{
				return this.setField;
			}
			set
			{
				this.setField = value;
			}
		}

		// Token: 0x04000B92 RID: 2962
		private CT_ExtensionList extLstField;

		// Token: 0x04000B93 RID: 2963
		private string nameField;

		// Token: 0x04000B94 RID: 2964
		private string mdxField;

		// Token: 0x04000B95 RID: 2965
		private string memberNameField;

		// Token: 0x04000B96 RID: 2966
		private string hierarchyField;

		// Token: 0x04000B97 RID: 2967
		private string parentField;

		// Token: 0x04000B98 RID: 2968
		private int solveOrderField;

		// Token: 0x04000B99 RID: 2969
		private bool setField;
	}
}
