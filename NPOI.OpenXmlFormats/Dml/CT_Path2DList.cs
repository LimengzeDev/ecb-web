using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000408 RID: 1032
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Path2DList
	{
		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x0006B5AD File Offset: 0x000697AD
		// (set) Token: 0x060027CD RID: 10189 RVA: 0x0006B5B5 File Offset: 0x000697B5
		public List<CT_Path2D> path
		{
			get
			{
				return this.pathField;
			}
			set
			{
				this.pathField = value;
			}
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x0006B5C0 File Offset: 0x000697C0
		internal static CT_Path2DList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_Path2DList ct_Path2DList = new CT_Path2DList();
			ct_Path2DList.path = new List<CT_Path2D>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "path")
				{
					ct_Path2DList.pathField.Add(CT_Path2D.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Path2DList;
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x0006B648 File Offset: 0x00069848
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write("<a:{0}>", nodeName);
			if (this.pathField != null)
			{
				foreach (CT_Path2D ct_Path2D in this.pathField)
				{
					ct_Path2D.Write(sw, "path");
				}
			}
			sw.Write("</a:{0}>", nodeName);
		}

		// Token: 0x04001A48 RID: 6728
		private List<CT_Path2D> pathField;
	}
}
