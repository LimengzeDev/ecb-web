using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D9 RID: 1241
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FunctionGroups
	{
		// Token: 0x0600306F RID: 12399 RVA: 0x0007A441 File Offset: 0x00078641
		public CT_FunctionGroups()
		{
			this.builtInGroupCountField = 16U;
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x0007A454 File Offset: 0x00078654
		public static CT_FunctionGroups Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FunctionGroups ct_FunctionGroups = new CT_FunctionGroups();
			ct_FunctionGroups.builtInGroupCount = XmlHelper.ReadUInt(node.Attributes["builtInGroupCount"]);
			ct_FunctionGroups.functionGroup = new List<CT_FunctionGroup>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "functionGroup")
				{
					ct_FunctionGroups.functionGroup.Add(CT_FunctionGroup.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_FunctionGroups;
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x0007A4FC File Offset: 0x000786FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "builtInGroupCount", this.builtInGroupCount);
			sw.Write(">");
			if (this.functionGroup != null)
			{
				foreach (CT_FunctionGroup ct_FunctionGroup in this.functionGroup)
				{
					ct_FunctionGroup.Write(sw, "functionGroup");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x0007A59C File Offset: 0x0007879C
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x0007A5A4 File Offset: 0x000787A4
		public List<CT_FunctionGroup> functionGroup
		{
			get
			{
				return this.functionGroupField;
			}
			set
			{
				this.functionGroupField = value;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x0007A5AD File Offset: 0x000787AD
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x0007A5B5 File Offset: 0x000787B5
		[DefaultValue(typeof(uint), "16")]
		public uint builtInGroupCount
		{
			get
			{
				return this.builtInGroupCountField;
			}
			set
			{
				this.builtInGroupCountField = value;
			}
		}

		// Token: 0x04001F3D RID: 7997
		private List<CT_FunctionGroup> functionGroupField;

		// Token: 0x04001F3E RID: 7998
		private uint builtInGroupCountField;
	}
}
