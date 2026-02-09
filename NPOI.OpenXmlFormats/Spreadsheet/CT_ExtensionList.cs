using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004AD RID: 1197
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ExtensionList
	{
		// Token: 0x06002EA5 RID: 11941 RVA: 0x00078540 File Offset: 0x00076740
		public CT_ExtensionList Copy()
		{
			return new CT_ExtensionList
			{
				ext = new List<CT_Extension>(this.ext)
			};
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x00078565 File Offset: 0x00076765
		// (set) Token: 0x06002EA7 RID: 11943 RVA: 0x0007856D File Offset: 0x0007676D
		[XmlElement]
		public List<CT_Extension> ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x00078578 File Offset: 0x00076778
		public static CT_ExtensionList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ExtensionList ct_ExtensionList = new CT_ExtensionList();
			ct_ExtensionList.ext = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ext")
				{
					ct_ExtensionList.ext.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ExtensionList;
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x00078608 File Offset: 0x00076808
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.ext != null)
			{
				foreach (CT_Extension ct_Extension in this.ext)
				{
					ct_Extension.Write(sw, "ext");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001E20 RID: 7712
		private List<CT_Extension> extField = new List<CT_Extension>();
	}
}
