using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002BC RID: 700
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_CustomXmlRow
	{
		// Token: 0x06001F1A RID: 7962 RVA: 0x0004A8D8 File Offset: 0x00048AD8
		public CT_CustomXmlRow()
		{
			this.itemsElementNameField = new List<ItemsChoiceType21>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0004A8F8 File Offset: 0x00048AF8
		public static CT_CustomXmlRow Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomXmlRow ct_CustomXmlRow = new CT_CustomXmlRow();
			ct_CustomXmlRow.uri = XmlHelper.ReadString(node.Attributes["w:uri"]);
			ct_CustomXmlRow.element = XmlHelper.ReadString(node.Attributes["w:element"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlPr")
				{
					ct_CustomXmlRow.customXmlPr = CT_CustomXmlPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_CustomXmlRow.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.oMathPara);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_CustomXmlRow.Items.Add(CT_SdtRow.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.sdt);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_CustomXmlRow.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.oMath);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_CustomXmlRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_CustomXmlRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_CustomXmlRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_CustomXmlRow.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_CustomXmlRow.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.proofErr);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "tr")
				{
					ct_CustomXmlRow.Items.Add(CT_Row.Parse(xmlNode, namespaceManager, ct_CustomXmlRow));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.tr);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_CustomXmlRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.del);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_CustomXmlRow.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_CustomXmlRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_CustomXmlRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_CustomXmlRow.Items.Add(CT_CustomXmlRow.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRow.ItemsElementName.Add(ItemsChoiceType21.customXml);
				}
			}
			return ct_CustomXmlRow;
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0004AFB4 File Offset: 0x000491B4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:element", this.element);
			sw.Write(">");
			if (this.customXmlPr != null)
			{
				this.customXmlPr.Write(sw, "customXmlPr");
			}
			foreach (object obj in this.Items)
			{
				if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_SdtRow)
				{
					((CT_SdtRow)obj).Write(sw, "sdt");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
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
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_Row)
				{
					((CT_Row)obj).Write(sw, "tr");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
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
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_CustomXmlRow)
				{
					((CT_CustomXmlRow)obj).Write(sw, "customXml");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06001F1D RID: 7965 RVA: 0x0004B3B4 File Offset: 0x000495B4
		// (set) Token: 0x06001F1E RID: 7966 RVA: 0x0004B3BC File Offset: 0x000495BC
		[XmlElement(Order = 0)]
		public CT_CustomXmlPr customXmlPr
		{
			get
			{
				return this.customXmlPrField;
			}
			set
			{
				this.customXmlPrField = value;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06001F1F RID: 7967 RVA: 0x0004B3C5 File Offset: 0x000495C5
		// (set) Token: 0x06001F20 RID: 7968 RVA: 0x0004B3CD File Offset: 0x000495CD
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtRow), Order = 1)]
		[XmlElement("tr", typeof(CT_Row), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlRow), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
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

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x0004B3D6 File Offset: 0x000495D6
		// (set) Token: 0x06001F22 RID: 7970 RVA: 0x0004B3DE File Offset: 0x000495DE
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 2)]
		public List<ItemsChoiceType21> ItemsElementName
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

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06001F23 RID: 7971 RVA: 0x0004B3E7 File Offset: 0x000495E7
		// (set) Token: 0x06001F24 RID: 7972 RVA: 0x0004B3EF File Offset: 0x000495EF
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string uri
		{
			get
			{
				return this.uriField;
			}
			set
			{
				this.uriField = value;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06001F25 RID: 7973 RVA: 0x0004B3F8 File Offset: 0x000495F8
		// (set) Token: 0x06001F26 RID: 7974 RVA: 0x0004B400 File Offset: 0x00049600
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string element
		{
			get
			{
				return this.elementField;
			}
			set
			{
				this.elementField = value;
			}
		}

		// Token: 0x04000FCF RID: 4047
		private CT_CustomXmlPr customXmlPrField;

		// Token: 0x04000FD0 RID: 4048
		private ArrayList itemsField;

		// Token: 0x04000FD1 RID: 4049
		private List<ItemsChoiceType21> itemsElementNameField;

		// Token: 0x04000FD2 RID: 4050
		private string uriField;

		// Token: 0x04000FD3 RID: 4051
		private string elementField;
	}
}
