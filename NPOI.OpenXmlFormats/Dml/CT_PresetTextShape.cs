using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200040A RID: 1034
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_PresetTextShape
	{
		// Token: 0x060027D9 RID: 10201 RVA: 0x0006B83C File Offset: 0x00069A3C
		public static CT_PresetTextShape Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PresetTextShape ct_PresetTextShape = new CT_PresetTextShape();
			if (node.Attributes["prst"] != null)
			{
				ct_PresetTextShape.prst = (ST_TextShapeType)Enum.Parse(typeof(ST_TextShapeType), node.Attributes["prst"].Value);
			}
			ct_PresetTextShape.avLst = new List<CT_GeomGuide>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "avLst")
				{
					ct_PresetTextShape.avLst.Add(CT_GeomGuide.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PresetTextShape;
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x0006B90C File Offset: 0x00069B0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "prst", this.prst.ToString());
			sw.Write(">");
			if (this.avLst != null)
			{
				foreach (CT_GeomGuide ct_GeomGuide in this.avLst)
				{
					ct_GeomGuide.Write(sw, "avLst");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x060027DB RID: 10203 RVA: 0x0006B9B4 File Offset: 0x00069BB4
		// (set) Token: 0x060027DC RID: 10204 RVA: 0x0006B9BC File Offset: 0x00069BBC
		[XmlArrayItem("gd", IsNullable = false)]
		[XmlArray(Order = 0)]
		public List<CT_GeomGuide> avLst
		{
			get
			{
				return this.avLstField;
			}
			set
			{
				this.avLstField = value;
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x060027DD RID: 10205 RVA: 0x0006B9C5 File Offset: 0x00069BC5
		// (set) Token: 0x060027DE RID: 10206 RVA: 0x0006B9CD File Offset: 0x00069BCD
		[XmlAttribute]
		public ST_TextShapeType prst
		{
			get
			{
				return this.prstField;
			}
			set
			{
				this.prstField = value;
			}
		}

		// Token: 0x04001A4B RID: 6731
		private List<CT_GeomGuide> avLstField;

		// Token: 0x04001A4C RID: 6732
		private ST_TextShapeType prstField;
	}
}
