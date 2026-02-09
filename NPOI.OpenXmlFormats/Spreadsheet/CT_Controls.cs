using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000535 RID: 1333
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Controls
	{
		// Token: 0x06003508 RID: 13576 RVA: 0x00085058 File Offset: 0x00083258
		public static CT_Controls Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Controls ct_Controls = new CT_Controls();
			ct_Controls.control = new List<CT_Control>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "control")
				{
					ct_Controls.control.Add(CT_Control.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Controls;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000850E8 File Offset: 0x000832E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.control != null)
			{
				foreach (CT_Control ct_Control in this.control)
				{
					ct_Control.Write(sw, "control");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600350B RID: 13579 RVA: 0x00085180 File Offset: 0x00083380
		// (set) Token: 0x0600350C RID: 13580 RVA: 0x00085188 File Offset: 0x00083388
		public List<CT_Control> control
		{
			get
			{
				return this.controlField;
			}
			set
			{
				this.controlField = value;
			}
		}

		// Token: 0x040021A0 RID: 8608
		private List<CT_Control> controlField;
	}
}
