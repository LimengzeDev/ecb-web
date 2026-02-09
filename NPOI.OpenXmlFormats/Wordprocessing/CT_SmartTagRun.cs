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
	// Token: 0x020002C3 RID: 707
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SmartTagRun
	{
		// Token: 0x06001F44 RID: 8004 RVA: 0x0004C2EC File Offset: 0x0004A4EC
		public CT_SmartTagRun()
		{
			this.itemsElementNameField = new List<ItemsChoiceType25>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x0004C30A File Offset: 0x0004A50A
		// (set) Token: 0x06001F46 RID: 8006 RVA: 0x0004C312 File Offset: 0x0004A512
		[XmlArrayItem("attr", IsNullable = false)]
		[XmlArray(Order = 0)]
		public List<CT_Attr> smartTagPr
		{
			get
			{
				return this.smartTagPrField;
			}
			set
			{
				this.smartTagPrField = value;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06001F47 RID: 8007 RVA: 0x0004C31B File Offset: 0x0004A51B
		// (set) Token: 0x06001F48 RID: 8008 RVA: 0x0004C323 File Offset: 0x0004A523
		[XmlElement("fldSimple", typeof(CT_SimpleField), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("hyperlink", typeof(CT_Hyperlink1), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("r", typeof(CT_R), Order = 1)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("subDoc", typeof(CT_Rel), Order = 1)]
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

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06001F49 RID: 8009 RVA: 0x0004C32C File Offset: 0x0004A52C
		// (set) Token: 0x06001F4A RID: 8010 RVA: 0x0004C334 File Offset: 0x0004A534
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceType25> ItemsElementName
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

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06001F4B RID: 8011 RVA: 0x0004C33D File Offset: 0x0004A53D
		// (set) Token: 0x06001F4C RID: 8012 RVA: 0x0004C345 File Offset: 0x0004A545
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

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001F4D RID: 8013 RVA: 0x0004C34E File Offset: 0x0004A54E
		// (set) Token: 0x06001F4E RID: 8014 RVA: 0x0004C356 File Offset: 0x0004A556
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

		// Token: 0x06001F4F RID: 8015 RVA: 0x0004C360 File Offset: 0x0004A560
		public static CT_SmartTagRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SmartTagRun ct_SmartTagRun = new CT_SmartTagRun();
			ct_SmartTagRun.uri = XmlHelper.ReadString(node.Attributes["w:uri"]);
			ct_SmartTagRun.element = XmlHelper.ReadString(node.Attributes["w:element"]);
			ct_SmartTagRun.smartTagPr = new List<CT_Attr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "smartTagPr")
				{
					ct_SmartTagRun.smartTagPr.Add(CT_Attr.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "fldSimple")
				{
					ct_SmartTagRun.Items.Add(CT_SimpleField.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.fldSimple);
				}
				else if (xmlNode.LocalName == "hyperlink")
				{
					ct_SmartTagRun.Items.Add(CT_Hyperlink1.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.hyperlink);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_SmartTagRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_SmartTagRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_SmartTagRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_SmartTagRun.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_SmartTagRun.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_SmartTagRun.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.proofErr);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_SmartTagRun.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.r);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_SmartTagRun.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_SmartTagRun.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.smartTag);
				}
				else if (xmlNode.LocalName == "subDoc")
				{
					ct_SmartTagRun.Items.Add(CT_Rel.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.subDoc);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_SmartTagRun.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.oMath);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_SmartTagRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.del);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_SmartTagRun.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_SmartTagRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_SmartTagRun.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_SmartTagRun.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_SmartTagRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_SmartTagRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SmartTagRun.ItemsElementName.Add(ItemsChoiceType25.customXmlMoveToRangeEnd);
				}
			}
			return ct_SmartTagRun;
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0004CB08 File Offset: 0x0004AD08
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:element", this.element);
			sw.Write(">");
			if (this.smartTagPr != null)
			{
				foreach (CT_Attr ct_Attr in this.smartTagPr)
				{
					ct_Attr.Write(sw, "smartTagPr");
				}
			}
			foreach (object obj in this.Items)
			{
				if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_SimpleField)
				{
					((CT_SimpleField)obj).Write(sw, "fldSimple");
				}
				else if (obj is CT_Hyperlink1)
				{
					((CT_Hyperlink1)obj).Write(sw, "hyperlink");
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
				else if (obj is CT_R)
				{
					((CT_R)obj).Write(sw, "r");
				}
				else if (obj is CT_SdtRun)
				{
					((CT_SdtRun)obj).Write(sw, "sdt");
				}
				else if (obj is CT_SmartTagRun)
				{
					((CT_SmartTagRun)obj).Write(sw, "smartTag");
				}
				else if (obj is CT_Rel)
				{
					((CT_Rel)obj).Write(sw, "subDoc");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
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
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_CustomXmlRun)
				{
					((CT_CustomXmlRun)obj).Write(sw, "customXml");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001039 RID: 4153
		private List<CT_Attr> smartTagPrField;

		// Token: 0x0400103A RID: 4154
		private ArrayList itemsField;

		// Token: 0x0400103B RID: 4155
		private List<ItemsChoiceType25> itemsElementNameField;

		// Token: 0x0400103C RID: 4156
		private string uriField;

		// Token: 0x0400103D RID: 4157
		private string elementField;
	}
}
