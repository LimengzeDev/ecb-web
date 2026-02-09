using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000409 RID: 1033
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_PresetGeometry2D
	{
		// Token: 0x060027D1 RID: 10193 RVA: 0x0006B6C8 File Offset: 0x000698C8
		public CT_GeomGuideList AddNewAvLst()
		{
			this.avLstField = new CT_GeomGuideList();
			return this.avLstField;
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x0006B6DC File Offset: 0x000698DC
		public static CT_PresetGeometry2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PresetGeometry2D ct_PresetGeometry2D = new CT_PresetGeometry2D();
			if (node.Attributes["prst"] != null)
			{
				ct_PresetGeometry2D.prst = (ST_ShapeType)Enum.Parse(typeof(ST_ShapeType), node.Attributes["prst"].Value);
			}
			if (node.ChildNodes != null)
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.LocalName == "avLst")
					{
						ct_PresetGeometry2D.avLstField = CT_GeomGuideList.Parse(xmlNode, namespaceManager);
					}
				}
			}
			return ct_PresetGeometry2D;
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x0006B7A4 File Offset: 0x000699A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "prst", this.prst.ToString());
			sw.Write(">");
			if (this.avLst != null)
			{
				this.avLst.Write(sw, "avLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x0006B812 File Offset: 0x00069A12
		// (set) Token: 0x060027D5 RID: 10197 RVA: 0x0006B81A File Offset: 0x00069A1A
		[XmlElement(Order = 0)]
		public CT_GeomGuideList avLst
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

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x0006B823 File Offset: 0x00069A23
		// (set) Token: 0x060027D7 RID: 10199 RVA: 0x0006B82B File Offset: 0x00069A2B
		[XmlAttribute]
		public ST_ShapeType prst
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

		// Token: 0x04001A49 RID: 6729
		private CT_GeomGuideList avLstField;

		// Token: 0x04001A4A RID: 6730
		private ST_ShapeType prstField;
	}
}
