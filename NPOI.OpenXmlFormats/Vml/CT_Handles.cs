using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005AC RID: 1452
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Handles
	{
		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06003983 RID: 14723 RVA: 0x0008AF2F File Offset: 0x0008912F
		// (set) Token: 0x06003984 RID: 14724 RVA: 0x0008AF37 File Offset: 0x00089137
		[XmlElement("h")]
		public List<CT_H> h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x06003985 RID: 14725 RVA: 0x0008AF40 File Offset: 0x00089140
		[XmlIgnore]
		public bool hSpecified
		{
			get
			{
				return null != this.hField;
			}
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x0008AF50 File Offset: 0x00089150
		public CT_H AddNewH()
		{
			if (this.hField == null)
			{
				this.hField = new List<CT_H>();
			}
			CT_H ct_H = new CT_H();
			this.hField.Add(ct_H);
			return ct_H;
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x0008AF84 File Offset: 0x00089184
		public static CT_Handles Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Handles ct_Handles = new CT_Handles();
			ct_Handles.h = new List<CT_H>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "h")
				{
					ct_Handles.h.Add(CT_H.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Handles;
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x0008B014 File Offset: 0x00089214
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			sw.Write(">");
			if (this.h != null)
			{
				foreach (CT_H ct_H in this.h)
				{
					ct_H.Write(sw, "h");
				}
			}
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x04002430 RID: 9264
		private List<CT_H> hField;
	}
}
