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
	// Token: 0x020002C1 RID: 705
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_CustomXmlRun
	{
		// Token: 0x06001F37 RID: 7991 RVA: 0x0004B6A4 File Offset: 0x000498A4
		public CT_CustomXmlRun()
		{
			this.itemsElementNameField = new List<ItemsChoiceType24>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x0004B6C2 File Offset: 0x000498C2
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x0004B6CA File Offset: 0x000498CA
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

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x0004B6D3 File Offset: 0x000498D3
		// (set) Token: 0x06001F3B RID: 7995 RVA: 0x0004B6DB File Offset: 0x000498DB
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("fldSimple", typeof(CT_SimpleField), Order = 1)]
		[XmlElement("hyperlink", typeof(CT_Hyperlink1), Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("subDoc", typeof(CT_Rel), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 1)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 1)]
		[XmlElement("r", typeof(CT_R), Order = 1)]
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

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x0004B6E4 File Offset: 0x000498E4
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x0004B6EC File Offset: 0x000498EC
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceType24> ItemsElementName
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

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x0004B6F5 File Offset: 0x000498F5
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x0004B6FD File Offset: 0x000498FD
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

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x0004B706 File Offset: 0x00049906
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x0004B70E File Offset: 0x0004990E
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

		// Token: 0x06001F42 RID: 8002 RVA: 0x0004B718 File Offset: 0x00049918
		public static CT_CustomXmlRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomXmlRun ct_CustomXmlRun = new CT_CustomXmlRun();
			ct_CustomXmlRun.uri = XmlHelper.ReadString(node.Attributes["w:uri"]);
			ct_CustomXmlRun.element = XmlHelper.ReadString(node.Attributes["w:element"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_CustomXmlRun.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.bookmarkStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_CustomXmlRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.moveTo);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_CustomXmlRun.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.oMath);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_CustomXmlRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.del);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "fldSimple")
				{
					ct_CustomXmlRun.Items.Add(CT_SimpleField.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.fldSimple);
				}
				else if (xmlNode.LocalName == "hyperlink")
				{
					ct_CustomXmlRun.Items.Add(CT_Hyperlink1.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.hyperlink);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_CustomXmlRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_CustomXmlRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_CustomXmlRun.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.customXml);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_CustomXmlRun.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.permStart);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_CustomXmlRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_CustomXmlRun.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.r);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_CustomXmlRun.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_CustomXmlRun.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.smartTag);
				}
				else if (xmlNode.LocalName == "subDoc")
				{
					ct_CustomXmlRun.Items.Add(CT_Rel.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.subDoc);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_CustomXmlRun.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.proofErr);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_CustomXmlRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.commentRangeStart);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_CustomXmlRun.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_CustomXmlRun.ItemsElementName.Add(ItemsChoiceType24.oMathPara);
				}
			}
			return ct_CustomXmlRun;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x0004BE8C File Offset: 0x0004A08C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:element", this.element);
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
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
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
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
				else if (obj is CT_CustomXmlRun)
				{
					((CT_CustomXmlRun)obj).Write(sw, "customXml");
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
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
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
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001013 RID: 4115
		private CT_CustomXmlPr customXmlPrField;

		// Token: 0x04001014 RID: 4116
		private ArrayList itemsField;

		// Token: 0x04001015 RID: 4117
		private List<ItemsChoiceType24> itemsElementNameField;

		// Token: 0x04001016 RID: 4118
		private string uriField;

		// Token: 0x04001017 RID: 4119
		private string elementField;
	}
}
