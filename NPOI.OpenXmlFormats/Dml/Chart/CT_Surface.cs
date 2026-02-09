using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000032 RID: 50
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Surface
	{
		// Token: 0x0600021B RID: 539 RVA: 0x00007AA4 File Offset: 0x00005CA4
		public static CT_Surface Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Surface ct_Surface = new CT_Surface();
			ct_Surface.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "thickness")
				{
					ct_Surface.thickness = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Surface.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pictureOptions")
				{
					ct_Surface.pictureOptions = CT_PictureOptions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Surface.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Surface;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00007B9C File Offset: 0x00005D9C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.thickness != null)
			{
				this.thickness.Write(sw, "thickness");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.pictureOptions != null)
			{
				this.pictureOptions.Write(sw, "pictureOptions");
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00007C74 File Offset: 0x00005E74
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00007C7C File Offset: 0x00005E7C
		[XmlElement(Order = 0)]
		public CT_UnsignedInt thickness
		{
			get
			{
				return this.thicknessField;
			}
			set
			{
				this.thicknessField = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00007C85 File Offset: 0x00005E85
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00007C8D File Offset: 0x00005E8D
		[XmlElement(Order = 1)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00007C96 File Offset: 0x00005E96
		// (set) Token: 0x06000222 RID: 546 RVA: 0x00007C9E File Offset: 0x00005E9E
		[XmlElement(Order = 2)]
		public CT_PictureOptions pictureOptions
		{
			get
			{
				return this.pictureOptionsField;
			}
			set
			{
				this.pictureOptionsField = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00007CA7 File Offset: 0x00005EA7
		// (set) Token: 0x06000224 RID: 548 RVA: 0x00007CAF File Offset: 0x00005EAF
		[XmlElement(Order = 3)]
		public List<CT_Extension> extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x040000F1 RID: 241
		private CT_UnsignedInt thicknessField;

		// Token: 0x040000F2 RID: 242
		private CT_ShapeProperties spPrField;

		// Token: 0x040000F3 RID: 243
		private CT_PictureOptions pictureOptionsField;

		// Token: 0x040000F4 RID: 244
		private List<CT_Extension> extLstField;
	}
}
