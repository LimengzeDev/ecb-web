using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200015B RID: 347
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FillStyleList
	{
		// Token: 0x06000DDA RID: 3546 RVA: 0x0001E4EC File Offset: 0x0001C6EC
		public static CT_FillStyleList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FillStyleList ct_FillStyleList = new CT_FillStyleList();
			ct_FillStyleList.blipFill = new List<CT_BlipFillProperties>();
			ct_FillStyleList.gradFill = new List<CT_GradientFillProperties>();
			ct_FillStyleList.grpFill = new List<CT_GroupFillProperties>();
			ct_FillStyleList.noFill = new List<CT_NoFillProperties>();
			ct_FillStyleList.pattFill = new List<CT_PatternFillProperties>();
			ct_FillStyleList.solidFill = new List<CT_SolidColorFillProperties>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "blipFill")
				{
					ct_FillStyleList.blipFill.Add(CT_BlipFillProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_FillStyleList.gradFill.Add(CT_GradientFillProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_FillStyleList.grpFill.Add(new CT_GroupFillProperties());
				}
				else if (xmlNode.LocalName == "noFill")
				{
					ct_FillStyleList.noFill.Add(new CT_NoFillProperties());
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_FillStyleList.pattFill.Add(CT_PatternFillProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_FillStyleList.solidFill.Add(CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_FillStyleList;
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0001E684 File Offset: 0x0001C884
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.blipFill != null)
			{
				foreach (CT_BlipFillProperties ct_BlipFillProperties in this.blipFill)
				{
					ct_BlipFillProperties.Write(sw, "a:blipFill");
				}
			}
			if (this.gradFill != null)
			{
				foreach (CT_GradientFillProperties ct_GradientFillProperties in this.gradFill)
				{
					ct_GradientFillProperties.Write(sw, "gradFill");
				}
			}
			if (this.grpFill != null)
			{
				foreach (CT_GroupFillProperties ct_GroupFillProperties in this.grpFill)
				{
					sw.Write("<grpFill/>");
				}
			}
			if (this.noFill != null)
			{
				foreach (CT_NoFillProperties ct_NoFillProperties in this.noFill)
				{
					sw.Write("<noFill/>");
				}
			}
			if (this.pattFill != null)
			{
				foreach (CT_PatternFillProperties ct_PatternFillProperties in this.pattFill)
				{
					ct_PatternFillProperties.Write(sw, "pattFill");
				}
			}
			if (this.solidFill != null)
			{
				foreach (CT_SolidColorFillProperties ct_SolidColorFillProperties in this.solidFill)
				{
					ct_SolidColorFillProperties.Write(sw, "solidFill");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0001E8A0 File Offset: 0x0001CAA0
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x0001E8A8 File Offset: 0x0001CAA8
		public List<CT_BlipFillProperties> blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0001E8B1 File Offset: 0x0001CAB1
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0001E8B9 File Offset: 0x0001CAB9
		public List<CT_GradientFillProperties> gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0001E8C2 File Offset: 0x0001CAC2
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0001E8CA File Offset: 0x0001CACA
		public List<CT_GroupFillProperties> grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0001E8D3 File Offset: 0x0001CAD3
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x0001E8DB File Offset: 0x0001CADB
		public List<CT_NoFillProperties> noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0001E8E4 File Offset: 0x0001CAE4
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0001E8EC File Offset: 0x0001CAEC
		public List<CT_PatternFillProperties> pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0001E8F5 File Offset: 0x0001CAF5
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x0001E8FD File Offset: 0x0001CAFD
		public List<CT_SolidColorFillProperties> solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x04000716 RID: 1814
		private List<CT_BlipFillProperties> blipFillField;

		// Token: 0x04000717 RID: 1815
		private List<CT_GradientFillProperties> gradFillField;

		// Token: 0x04000718 RID: 1816
		private List<CT_GroupFillProperties> grpFillField;

		// Token: 0x04000719 RID: 1817
		private List<CT_NoFillProperties> noFillField;

		// Token: 0x0400071A RID: 1818
		private List<CT_PatternFillProperties> pattFillField;

		// Token: 0x0400071B RID: 1819
		private List<CT_SolidColorFillProperties> solidFillField;
	}
}
