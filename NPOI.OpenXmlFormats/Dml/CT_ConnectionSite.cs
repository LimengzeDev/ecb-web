using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003FD RID: 1021
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ConnectionSite
	{
		// Token: 0x06002799 RID: 10137 RVA: 0x0006B018 File Offset: 0x00069218
		public static CT_ConnectionSite Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ConnectionSite ct_ConnectionSite = new CT_ConnectionSite();
			ct_ConnectionSite.ang = XmlHelper.ReadString(node.Attributes["ang"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_ConnectionSite.pos = CT_AdjPoint2D.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ConnectionSite;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x0006B0B0 File Offset: 0x000692B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ang", this.ang);
			sw.Write(">");
			if (this.pos != null)
			{
				this.pos.Write(sw, "pos");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x0600279B RID: 10139 RVA: 0x0006B114 File Offset: 0x00069314
		// (set) Token: 0x0600279C RID: 10140 RVA: 0x0006B11C File Offset: 0x0006931C
		[XmlElement(Order = 0)]
		public CT_AdjPoint2D pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x0600279D RID: 10141 RVA: 0x0006B125 File Offset: 0x00069325
		// (set) Token: 0x0600279E RID: 10142 RVA: 0x0006B12D File Offset: 0x0006932D
		[XmlAttribute]
		public string ang
		{
			get
			{
				return this.angField;
			}
			set
			{
				this.angField = value;
			}
		}

		// Token: 0x04001A29 RID: 6697
		private CT_AdjPoint2D posField;

		// Token: 0x04001A2A RID: 6698
		private string angField;
	}
}
