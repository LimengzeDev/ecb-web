using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200026E RID: 622
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Colors
	{
		// Token: 0x06001AB9 RID: 6841 RVA: 0x0003FB1C File Offset: 0x0003DD1C
		public static CT_Colors Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Colors ct_Colors = new CT_Colors();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "indexedColors")
				{
					ct_Colors.indexedColors = new List<CT_RgbColor>();
					using (IEnumerator enumerator2 = xmlNode.ChildNodes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							XmlNode node2 = (XmlNode)obj2;
							ct_Colors.indexedColors.Add(CT_RgbColor.Parse(node2, namespaceManager));
						}
						continue;
					}
				}
				if (xmlNode.LocalName == "mruColors")
				{
					ct_Colors.mruColors = new List<CT_Color>();
					foreach (object obj3 in xmlNode.ChildNodes)
					{
						XmlNode node3 = (XmlNode)obj3;
						ct_Colors.mruColors.Add(CT_Color.Parse(node3, namespaceManager));
					}
				}
			}
			return ct_Colors;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x0003FC78 File Offset: 0x0003DE78
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}>", nodeName));
			if (this.indexedColors != null)
			{
				sw.Write("<indexedColors>");
				foreach (CT_RgbColor ct_RgbColor in this.indexedColors)
				{
					ct_RgbColor.Write(sw, "rgbColor");
				}
				sw.Write("</indexedColors>");
			}
			if (this.mruColors != null)
			{
				sw.Write("<mruColors>");
				foreach (CT_Color ct_Color in this.mruColors)
				{
					ct_Color.Write(sw, "color");
				}
				sw.Write("</mruColors>");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x0003FD78 File Offset: 0x0003DF78
		// (set) Token: 0x06001ABC RID: 6844 RVA: 0x0003FD80 File Offset: 0x0003DF80
		[XmlArray(Order = 0)]
		[XmlArrayItem("rgbColor", IsNullable = false)]
		public List<CT_RgbColor> indexedColors
		{
			get
			{
				return this.indexedColorsField;
			}
			set
			{
				this.indexedColorsField = value;
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x0003FD89 File Offset: 0x0003DF89
		// (set) Token: 0x06001ABE RID: 6846 RVA: 0x0003FD91 File Offset: 0x0003DF91
		[XmlArray(Order = 1)]
		[XmlArrayItem("color", IsNullable = false)]
		public List<CT_Color> mruColors
		{
			get
			{
				return this.mruColorsField;
			}
			set
			{
				this.mruColorsField = value;
			}
		}

		// Token: 0x04000E42 RID: 3650
		private List<CT_RgbColor> indexedColorsField;

		// Token: 0x04000E43 RID: 3651
		private List<CT_Color> mruColorsField;
	}
}
