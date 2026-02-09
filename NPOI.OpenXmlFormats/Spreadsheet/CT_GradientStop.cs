using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A9 RID: 1193
	public class CT_GradientStop
	{
		// Token: 0x06002E86 RID: 11910 RVA: 0x00078058 File Offset: 0x00076258
		public static CT_GradientStop Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GradientStop ct_GradientStop = new CT_GradientStop();
			ct_GradientStop.positionField = XmlHelper.ReadInt(node.Attributes["position"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "color")
				{
					ct_GradientStop.colorField = CT_Color.Parse(xmlNode, namespaceManager);
					break;
				}
			}
			return ct_GradientStop;
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000780F4 File Offset: 0x000762F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "position", this.positionField, true);
			sw.Write(">");
			if (this.colorField != null)
			{
				this.colorField.Write(sw, "color");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001E14 RID: 7700
		private int positionField;

		// Token: 0x04001E15 RID: 7701
		private CT_Color colorField;
	}
}
