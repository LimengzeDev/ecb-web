using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000663 RID: 1635
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblPrEx : CT_TblPrExBase
	{
		// Token: 0x06004507 RID: 17671 RVA: 0x000A5358 File Offset: 0x000A3558
		public new static CT_TblPrEx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPrEx ct_TblPrEx = new CT_TblPrEx();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblPrExChange")
				{
					ct_TblPrEx.tblPrExChange = CT_TblPrExChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblW")
				{
					ct_TblPrEx.tblW = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_TblPrEx.jc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellSpacing")
				{
					ct_TblPrEx.tblCellSpacing = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblInd")
				{
					ct_TblPrEx.tblInd = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblBorders")
				{
					ct_TblPrEx.tblBorders = CT_TblBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_TblPrEx.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLayout")
				{
					ct_TblPrEx.tblLayout = CT_TblLayoutType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellMar")
				{
					ct_TblPrEx.tblCellMar = CT_TblCellMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLook")
				{
					ct_TblPrEx.tblLook = CT_ShortHexNumber.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblPrEx;
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x000A5524 File Offset: 0x000A3724
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tblPrExChange != null)
			{
				this.tblPrExChange.Write(sw, "tblPrExChange");
			}
			if (base.tblW != null)
			{
				base.tblW.Write(sw, "tblW");
			}
			if (base.jc != null)
			{
				base.jc.Write(sw, "jc");
			}
			if (base.tblCellSpacing != null)
			{
				base.tblCellSpacing.Write(sw, "tblCellSpacing");
			}
			if (base.tblInd != null)
			{
				base.tblInd.Write(sw, "tblInd");
			}
			if (base.tblBorders != null)
			{
				base.tblBorders.Write(sw, "tblBorders");
			}
			if (base.shd != null)
			{
				base.shd.Write(sw, "shd");
			}
			if (base.tblLayout != null)
			{
				base.tblLayout.Write(sw, "tblLayout");
			}
			if (base.tblCellMar != null)
			{
				base.tblCellMar.Write(sw, "tblCellMar");
			}
			if (base.tblLook != null)
			{
				base.tblLook.Write(sw, "tblLook");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A45 RID: 6725
		// (get) Token: 0x0600450A RID: 17674 RVA: 0x000A5660 File Offset: 0x000A3860
		// (set) Token: 0x0600450B RID: 17675 RVA: 0x000A5668 File Offset: 0x000A3868
		[XmlElement(Order = 0)]
		public CT_TblPrExChange tblPrExChange
		{
			get
			{
				return this.tblPrExChangeField;
			}
			set
			{
				this.tblPrExChangeField = value;
			}
		}

		// Token: 0x04002B8C RID: 11148
		private CT_TblPrExChange tblPrExChangeField;
	}
}
