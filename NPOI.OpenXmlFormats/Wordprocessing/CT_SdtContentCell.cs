using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200032C RID: 812
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtContentCell
	{
		// Token: 0x06002221 RID: 8737 RVA: 0x00054D88 File Offset: 0x00052F88
		public override string ToString()
		{
			string result = string.Empty;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream))
				{
					this.Write(streamWriter, "sdtContent");
					streamWriter.Flush();
					memoryStream.Position = 0L;
					using (StreamReader streamReader = new StreamReader(memoryStream))
					{
						result = streamReader.ReadToEnd();
					}
				}
			}
			return result;
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x00054E20 File Offset: 0x00053020
		public CT_SdtContentCell()
		{
			this.itemsElementNameField = new List<ItemsChoiceType23>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x00054E40 File Offset: 0x00053040
		public static CT_SdtContentCell Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtContentCell ct_SdtContentCell = new CT_SdtContentCell();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "permStart")
				{
					ct_SdtContentCell.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.permStart);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_SdtContentCell.Items.Add(CT_SdtCell.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.sdt);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_SdtContentCell.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.proofErr);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_SdtContentCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "tc")
				{
					ct_SdtContentCell.Items.Add(CT_Tc.Parse(xmlNode, namespaceManager, ct_SdtContentCell));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.tc);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_SdtContentCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.del);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_SdtContentCell.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.permEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.commentRangeStart);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_SdtContentCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.moveFrom);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_SdtContentCell.Items.Add(CT_CustomXmlCell.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXml);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_SdtContentCell.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.oMath);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_SdtContentCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.ins);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_SdtContentCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_SdtContentCell.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_SdtContentCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_SdtContentCell.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_SdtContentCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentCell.ItemsElementName.Add(ItemsChoiceType23.commentRangeEnd);
				}
			}
			return ct_SdtContentCell;
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x000554A4 File Offset: 0x000536A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_SdtCell)
				{
					((CT_SdtCell)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_Tc)
				{
					((CT_Tc)obj).Write(sw, "tc");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_CustomXmlCell)
				{
					((CT_CustomXmlCell)obj).Write(sw, "customXml");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x00055868 File Offset: 0x00053A68
		// (set) Token: 0x06002226 RID: 8742 RVA: 0x00055870 File Offset: 0x00053A70
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtCell), Order = 0)]
		[XmlElement("tc", typeof(CT_Tc), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlCell), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		public ArrayList Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x00055879 File Offset: 0x00053A79
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x00055881 File Offset: 0x00053A81
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType23> ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x040012E5 RID: 4837
		private ArrayList itemsField;

		// Token: 0x040012E6 RID: 4838
		private List<ItemsChoiceType23> itemsElementNameField;
	}
}
