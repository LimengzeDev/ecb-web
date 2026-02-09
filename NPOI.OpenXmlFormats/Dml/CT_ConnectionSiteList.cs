using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003FF RID: 1023
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_ConnectionSiteList
	{
		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x0006B157 File Offset: 0x00069357
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x0006B15F File Offset: 0x0006935F
		public List<CT_ConnectionSite> cxn
		{
			get
			{
				return this.cxnField;
			}
			set
			{
				this.cxnField = value;
			}
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x0006B168 File Offset: 0x00069368
		internal static CT_ConnectionSiteList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ConnectionSiteList ct_ConnectionSiteList = new CT_ConnectionSiteList();
			ct_ConnectionSiteList.cxnField = new List<CT_ConnectionSite>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cxn")
				{
					ct_ConnectionSiteList.cxnField.Add(CT_ConnectionSite.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ConnectionSiteList;
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x0006B1F0 File Offset: 0x000693F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write("<a:{0}>", nodeName);
			if (this.cxnField != null)
			{
				foreach (CT_ConnectionSite ct_ConnectionSite in this.cxnField)
				{
					ct_ConnectionSite.Write(sw, "cxn");
				}
			}
			sw.Write("</a:{0}>", nodeName);
		}

		// Token: 0x04001A2C RID: 6700
		private List<CT_ConnectionSite> cxnField;
	}
}
