using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000422 RID: 1058
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_GraphicalObjectFrame
	{
		// Token: 0x0600298F RID: 10639 RVA: 0x0006F9BC File Offset: 0x0006DBBC
		public void Set(CT_GraphicalObjectFrame obj)
		{
			this.xfrmField = obj.xfrmField;
			this.graphicField = obj.graphicField;
			this.nvGraphicFramePrField = obj.nvGraphicFramePrField;
			this.macroField = obj.macroField;
			this.fPublishedField = obj.fPublishedField;
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x0006F9FA File Offset: 0x0006DBFA
		public CT_Transform2D AddNewXfrm()
		{
			this.xfrmField = new CT_Transform2D();
			return this.xfrmField;
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x0006FA0D File Offset: 0x0006DC0D
		public CT_GraphicalObject AddNewGraphic()
		{
			this.graphicField = new CT_GraphicalObject();
			return this.graphicField;
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x0006FA20 File Offset: 0x0006DC20
		public CT_GraphicalObjectFrameNonVisual AddNewNvGraphicFramePr()
		{
			this.nvGraphicFramePr = new CT_GraphicalObjectFrameNonVisual();
			return this.nvGraphicFramePr;
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06002993 RID: 10643 RVA: 0x0006FA33 File Offset: 0x0006DC33
		// (set) Token: 0x06002994 RID: 10644 RVA: 0x0006FA3B File Offset: 0x0006DC3B
		[XmlElement]
		public CT_GraphicalObjectFrameNonVisual nvGraphicFramePr
		{
			get
			{
				return this.nvGraphicFramePrField;
			}
			set
			{
				this.nvGraphicFramePrField = value;
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06002995 RID: 10645 RVA: 0x0006FA44 File Offset: 0x0006DC44
		// (set) Token: 0x06002996 RID: 10646 RVA: 0x0006FA4C File Offset: 0x0006DC4C
		[XmlElement]
		public CT_Transform2D xfrm
		{
			get
			{
				return this.xfrmField;
			}
			set
			{
				this.xfrmField = value;
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x0006FA55 File Offset: 0x0006DC55
		// (set) Token: 0x06002998 RID: 10648 RVA: 0x0006FA5D File Offset: 0x0006DC5D
		[XmlAttribute]
		public string macro
		{
			get
			{
				return this.macroField;
			}
			set
			{
				this.macroField = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06002999 RID: 10649 RVA: 0x0006FA66 File Offset: 0x0006DC66
		// (set) Token: 0x0600299A RID: 10650 RVA: 0x0006FA6E File Offset: 0x0006DC6E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool fPublished
		{
			get
			{
				return this.fPublishedField;
			}
			set
			{
				this.fPublishedField = value;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x0006FA77 File Offset: 0x0006DC77
		// (set) Token: 0x0600299C RID: 10652 RVA: 0x0006FA7F File Offset: 0x0006DC7F
		[XmlElement]
		public CT_GraphicalObject graphic
		{
			get
			{
				return this.graphicField;
			}
			set
			{
				this.graphicField = value;
			}
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x0006FA88 File Offset: 0x0006DC88
		public static CT_GraphicalObjectFrame Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GraphicalObjectFrame ct_GraphicalObjectFrame = new CT_GraphicalObjectFrame();
			ct_GraphicalObjectFrame.macro = XmlHelper.ReadString(node.Attributes["macro"]);
			ct_GraphicalObjectFrame.fPublished = XmlHelper.ReadBool(node.Attributes["fPublished"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "nvGraphicFramePr")
				{
					ct_GraphicalObjectFrame.nvGraphicFramePr = CT_GraphicalObjectFrameNonVisual.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "xfrm")
				{
					ct_GraphicalObjectFrame.xfrm = CT_Transform2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "graphic")
				{
					ct_GraphicalObjectFrame.graphic = CT_GraphicalObject.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GraphicalObjectFrame;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x0006FB80 File Offset: 0x0006DD80
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "macro", this.macro, true);
			XmlHelper.WriteAttribute(sw, "fPublished", this.fPublished, false);
			sw.Write(">");
			if (this.nvGraphicFramePr != null)
			{
				this.nvGraphicFramePr.Write(sw, "nvGraphicFramePr");
			}
			if (this.xfrm != null)
			{
				this.xfrm.Write(sw, "xdr:xfrm");
			}
			if (this.graphic != null)
			{
				this.graphic.Write(sw, "graphic");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x04001AEF RID: 6895
		private CT_GraphicalObjectFrameNonVisual nvGraphicFramePrField;

		// Token: 0x04001AF0 RID: 6896
		private CT_Transform2D xfrmField;

		// Token: 0x04001AF1 RID: 6897
		private CT_GraphicalObject graphicField;

		// Token: 0x04001AF2 RID: 6898
		private string macroField;

		// Token: 0x04001AF3 RID: 6899
		private bool fPublishedField;
	}
}
