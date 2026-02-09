using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200015E RID: 350
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_BackgroundFillStyleList
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x0001E950 File Offset: 0x0001CB50
		public static CT_BackgroundFillStyleList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BackgroundFillStyleList ct_BackgroundFillStyleList = new CT_BackgroundFillStyleList();
			ct_BackgroundFillStyleList.blipFill = new List<CT_BlipFillProperties>();
			ct_BackgroundFillStyleList.gradFill = new List<CT_GradientFillProperties>();
			ct_BackgroundFillStyleList.grpFill = new List<CT_GroupFillProperties>();
			ct_BackgroundFillStyleList.noFill = new List<CT_NoFillProperties>();
			ct_BackgroundFillStyleList.pattFill = new List<CT_PatternFillProperties>();
			ct_BackgroundFillStyleList.solidFill = new List<CT_SolidColorFillProperties>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "blipFill")
				{
					ct_BackgroundFillStyleList.blipFill.Add(CT_BlipFillProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_BackgroundFillStyleList.gradFill.Add(CT_GradientFillProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_BackgroundFillStyleList.grpFill.Add(new CT_GroupFillProperties());
				}
				else if (xmlNode.LocalName == "noFill")
				{
					ct_BackgroundFillStyleList.noFill.Add(new CT_NoFillProperties());
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_BackgroundFillStyleList.pattFill.Add(CT_PatternFillProperties.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_BackgroundFillStyleList.solidFill.Add(CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_BackgroundFillStyleList;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.blipFill != null)
			{
				foreach (CT_BlipFillProperties ct_BlipFillProperties in this.blipFill)
				{
					ct_BlipFillProperties.Write(sw, "blipFill");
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

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0001ED0C File Offset: 0x0001CF0C
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x0001ED14 File Offset: 0x0001CF14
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

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0001ED1D File Offset: 0x0001CF1D
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x0001ED25 File Offset: 0x0001CF25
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

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0001ED2E File Offset: 0x0001CF2E
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x0001ED36 File Offset: 0x0001CF36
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

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0001ED3F File Offset: 0x0001CF3F
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0001ED47 File Offset: 0x0001CF47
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

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0001ED50 File Offset: 0x0001CF50
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0001ED58 File Offset: 0x0001CF58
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

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0001ED61 File Offset: 0x0001CF61
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0001ED69 File Offset: 0x0001CF69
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

		// Token: 0x0400071E RID: 1822
		private List<CT_BlipFillProperties> blipFillField;

		// Token: 0x0400071F RID: 1823
		private List<CT_GradientFillProperties> gradFillField;

		// Token: 0x04000720 RID: 1824
		private List<CT_GroupFillProperties> grpFillField;

		// Token: 0x04000721 RID: 1825
		private List<CT_NoFillProperties> noFillField;

		// Token: 0x04000722 RID: 1826
		private List<CT_PatternFillProperties> pattFillField;

		// Token: 0x04000723 RID: 1827
		private List<CT_SolidColorFillProperties> solidFillField;
	}
}
