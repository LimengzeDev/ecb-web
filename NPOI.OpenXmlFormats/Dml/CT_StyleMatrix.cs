using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200015F RID: 351
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_StyleMatrix
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x0001ED74 File Offset: 0x0001CF74
		public static CT_StyleMatrix Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StyleMatrix ct_StyleMatrix = new CT_StyleMatrix();
			ct_StyleMatrix.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_StyleMatrix.lnStyleLst = new List<CT_LineProperties>();
			ct_StyleMatrix.effectStyleLst = new List<CT_EffectStyleItem>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fillStyleLst")
				{
					ct_StyleMatrix.fillStyleLst = CT_FillStyleList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bgFillStyleLst")
				{
					ct_StyleMatrix.bgFillStyleLst = CT_BackgroundFillStyleList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lnStyleLst")
				{
					ct_StyleMatrix.lnStyleLst.Add(CT_LineProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "effectStyleLst")
				{
					ct_StyleMatrix.effectStyleLst.Add(CT_EffectStyleItem.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_StyleMatrix;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0001EE98 File Offset: 0x0001D098
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			if (this.fillStyleLst != null)
			{
				this.fillStyleLst.Write(sw, "fillStyleLst");
			}
			if (this.bgFillStyleLst != null)
			{
				this.bgFillStyleLst.Write(sw, "bgFillStyleLst");
			}
			if (this.lnStyleLst != null)
			{
				foreach (CT_LineProperties ct_LineProperties in this.lnStyleLst)
				{
					ct_LineProperties.Write(sw, "lnStyleLst");
				}
			}
			if (this.effectStyleLst != null)
			{
				foreach (CT_EffectStyleItem ct_EffectStyleItem in this.effectStyleLst)
				{
					ct_EffectStyleItem.Write(sw, "effectStyleLst");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
		public CT_StyleMatrix()
		{
			this.nameField = "";
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0001EFCB File Offset: 0x0001D1CB
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x0001EFD3 File Offset: 0x0001D1D3
		[XmlElement(Order = 0)]
		public CT_FillStyleList fillStyleLst
		{
			get
			{
				return this.fillStyleLstField;
			}
			set
			{
				this.fillStyleLstField = value;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x0001EFDC File Offset: 0x0001D1DC
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x0001EFE4 File Offset: 0x0001D1E4
		[XmlArray(Order = 1)]
		[XmlArrayItem("ln", IsNullable = false)]
		public List<CT_LineProperties> lnStyleLst
		{
			get
			{
				return this.lnStyleLstField;
			}
			set
			{
				this.lnStyleLstField = value;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x0001EFED File Offset: 0x0001D1ED
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0001EFF5 File Offset: 0x0001D1F5
		[XmlArrayItem("effectStyle", IsNullable = false)]
		[XmlArray(Order = 2)]
		public List<CT_EffectStyleItem> effectStyleLst
		{
			get
			{
				return this.effectStyleLstField;
			}
			set
			{
				this.effectStyleLstField = value;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0001EFFE File Offset: 0x0001D1FE
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x0001F006 File Offset: 0x0001D206
		[XmlElement(Order = 3)]
		public CT_BackgroundFillStyleList bgFillStyleLst
		{
			get
			{
				return this.bgFillStyleLstField;
			}
			set
			{
				this.bgFillStyleLstField = value;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0001F00F File Offset: 0x0001D20F
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x0001F017 File Offset: 0x0001D217
		[XmlAttribute]
		[DefaultValue("")]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04000724 RID: 1828
		private CT_FillStyleList fillStyleLstField;

		// Token: 0x04000725 RID: 1829
		private List<CT_LineProperties> lnStyleLstField;

		// Token: 0x04000726 RID: 1830
		private List<CT_EffectStyleItem> effectStyleLstField;

		// Token: 0x04000727 RID: 1831
		private CT_BackgroundFillStyleList bgFillStyleLstField;

		// Token: 0x04000728 RID: 1832
		private string nameField;
	}
}
