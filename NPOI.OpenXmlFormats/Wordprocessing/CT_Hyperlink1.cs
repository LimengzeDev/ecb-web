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
	// Token: 0x0200036C RID: 876
	[XmlRoot("CT_Hyperlink", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(TypeName = "CT_Hyperlink", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Hyperlink1
	{
		// Token: 0x060023A2 RID: 9122 RVA: 0x0005BF5D File Offset: 0x0005A15D
		public CT_Hyperlink1()
		{
			this.itemsElementNameField = new List<ItemsChoiceType12>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x0005BF7C File Offset: 0x0005A17C
		public static CT_Hyperlink1 Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Hyperlink1 ct_Hyperlink = new CT_Hyperlink1();
			ct_Hyperlink.tgtFrame = XmlHelper.ReadString(node.Attributes["w:tgtFrame"]);
			ct_Hyperlink.tooltip = XmlHelper.ReadString(node.Attributes["w:tooltip"]);
			ct_Hyperlink.docLocation = XmlHelper.ReadString(node.Attributes["w:docLocation"]);
			if (node.Attributes["w:history"] != null)
			{
				ct_Hyperlink.history = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:history"].Value);
			}
			ct_Hyperlink.anchor = XmlHelper.ReadString(node.Attributes["w:anchor"]);
			ct_Hyperlink.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Hyperlink.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.bookmarkStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_Hyperlink.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.del);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_Hyperlink.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_Hyperlink.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Hyperlink.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_Hyperlink.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXml);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "hyperlink")
				{
					ct_Hyperlink.Items.Add(CT_Hyperlink1.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.hyperlink);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_Hyperlink.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_Hyperlink.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Hyperlink.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_Hyperlink.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Hyperlink.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "fldSimple")
				{
					ct_Hyperlink.Items.Add(CT_SimpleField.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.fldSimple);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_Hyperlink.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_Hyperlink.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_Hyperlink.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.proofErr);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_Hyperlink.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.r);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_Hyperlink.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_Hyperlink.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.smartTag);
				}
				else if (xmlNode.LocalName == "subDoc")
				{
					ct_Hyperlink.Items.Add(CT_Rel.Parse(xmlNode, namespaceManager));
					ct_Hyperlink.ItemsElementName.Add(ItemsChoiceType12.subDoc);
				}
			}
			return ct_Hyperlink;
		}

		// Token: 0x060023A4 RID: 9124 RVA: 0x0005C780 File Offset: 0x0005A980
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:tgtFrame", this.tgtFrame);
			XmlHelper.WriteAttribute(sw, "w:tooltip", this.tooltip);
			XmlHelper.WriteAttribute(sw, "w:docLocation", this.docLocation);
			XmlHelper.WriteAttribute(sw, "w:history", this.history.ToString());
			XmlHelper.WriteAttribute(sw, "w:anchor", this.anchor);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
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
				else if (obj is CT_SimpleField)
				{
					((CT_SimpleField)obj).Write(sw, "fldSimple");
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
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x0005CC2C File Offset: 0x0005AE2C
		// (set) Token: 0x060023A6 RID: 9126 RVA: 0x0005CC34 File Offset: 0x0005AE34
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("fldSimple", typeof(CT_SimpleField), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("r", typeof(CT_R), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 0)]
		[XmlElement("hyperlink", typeof(CT_Hyperlink1), Order = 0)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 0)]
		[XmlElement("subDoc", typeof(CT_Rel), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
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

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x0005CC3D File Offset: 0x0005AE3D
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x0005CC45 File Offset: 0x0005AE45
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<ItemsChoiceType12> ItemsElementName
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

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x0005CC4E File Offset: 0x0005AE4E
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x0005CC56 File Offset: 0x0005AE56
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string tgtFrame
		{
			get
			{
				return this.tgtFrameField;
			}
			set
			{
				this.tgtFrameField = value;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x0005CC5F File Offset: 0x0005AE5F
		// (set) Token: 0x060023AC RID: 9132 RVA: 0x0005CC67 File Offset: 0x0005AE67
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string tooltip
		{
			get
			{
				return this.tooltipField;
			}
			set
			{
				this.tooltipField = value;
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x0005CC70 File Offset: 0x0005AE70
		// (set) Token: 0x060023AE RID: 9134 RVA: 0x0005CC78 File Offset: 0x0005AE78
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string docLocation
		{
			get
			{
				return this.docLocationField;
			}
			set
			{
				this.docLocationField = value;
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x0005CC81 File Offset: 0x0005AE81
		// (set) Token: 0x060023B0 RID: 9136 RVA: 0x0005CC89 File Offset: 0x0005AE89
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff history
		{
			get
			{
				return this.historyField;
			}
			set
			{
				this.historyField = value;
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x0005CC92 File Offset: 0x0005AE92
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x0005CC9A File Offset: 0x0005AE9A
		[XmlIgnore]
		public bool historySpecified
		{
			get
			{
				return this.historyFieldSpecified;
			}
			set
			{
				this.historyFieldSpecified = value;
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x0005CCA3 File Offset: 0x0005AEA3
		// (set) Token: 0x060023B4 RID: 9140 RVA: 0x0005CCAB File Offset: 0x0005AEAB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string anchor
		{
			get
			{
				return this.anchorField;
			}
			set
			{
				this.anchorField = value;
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x0005CCB4 File Offset: 0x0005AEB4
		// (set) Token: 0x060023B6 RID: 9142 RVA: 0x0005CCBC File Offset: 0x0005AEBC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x0005CCC5 File Offset: 0x0005AEC5
		public IEnumerable<CT_R> GetRList()
		{
			return this.GetObjectList<CT_R>(ItemsChoiceType12.r);
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x0005CCD0 File Offset: 0x0005AED0
		private List<T> GetObjectList<T>(ItemsChoiceType12 type) where T : class
		{
			List<T> result;
			lock (this)
			{
				List<T> list = new List<T>();
				for (int i = 0; i < this.itemsElementNameField.Count; i++)
				{
					if (this.itemsElementNameField[i] == type)
					{
						list.Add(this.itemsField[i] as T);
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x0005CD54 File Offset: 0x0005AF54
		private int SizeOfArray(ItemsChoiceType12 type)
		{
			int result;
			lock (this)
			{
				int num = 0;
				for (int i = 0; i < this.itemsElementNameField.Count; i++)
				{
					if (this.itemsElementNameField[i] == type)
					{
						num++;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x0005CDBC File Offset: 0x0005AFBC
		private T GetObjectArray<T>(int p, ItemsChoiceType12 type) where T : class
		{
			T result;
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				if (objectIndex < 0 || objectIndex >= this.itemsField.Count)
				{
					result = default(T);
				}
				else
				{
					result = (this.itemsField[objectIndex] as T);
				}
			}
			return result;
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x0005CE34 File Offset: 0x0005B034
		private T InsertNewObject<T>(ItemsChoiceType12 type, int p) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				this.itemsElementNameField.Insert(objectIndex, type);
				this.itemsField.Insert(objectIndex, t);
			}
			return t;
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x0005CE98 File Offset: 0x0005B098
		private T AddNewObject<T>(ItemsChoiceType12 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x0005CEF4 File Offset: 0x0005B0F4
		private void SetObject<T>(ItemsChoiceType12 type, int p, T obj) where T : class
		{
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				if (objectIndex >= 0 && objectIndex < this.itemsField.Count)
				{
					if (!(this.itemsField[objectIndex] is T))
					{
						throw new Exception(string.Format("object types are difference, itemsField[{0}] is {1}, and parameter obj is {2}", objectIndex, this.itemsField[objectIndex].GetType().Name, typeof(T).Name));
					}
					this.itemsField[objectIndex] = obj;
				}
			}
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x0005CFA8 File Offset: 0x0005B1A8
		private int GetObjectIndex(ItemsChoiceType12 type, int p)
		{
			int result = -1;
			int num = 0;
			for (int i = 0; i < this.itemsElementNameField.Count; i++)
			{
				if (this.itemsElementNameField[i] == type)
				{
					if (num == p)
					{
						result = i;
						break;
					}
					num++;
				}
			}
			return result;
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x0005CFEC File Offset: 0x0005B1EC
		private void RemoveObject(ItemsChoiceType12 type, int p)
		{
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				if (objectIndex >= 0 && objectIndex < this.itemsField.Count)
				{
					this.itemsElementNameField.RemoveAt(objectIndex);
					this.itemsField.RemoveAt(objectIndex);
				}
			}
		}

		// Token: 0x04001468 RID: 5224
		private ArrayList itemsField;

		// Token: 0x04001469 RID: 5225
		private List<ItemsChoiceType12> itemsElementNameField;

		// Token: 0x0400146A RID: 5226
		private string tgtFrameField;

		// Token: 0x0400146B RID: 5227
		private string tooltipField;

		// Token: 0x0400146C RID: 5228
		private string docLocationField;

		// Token: 0x0400146D RID: 5229
		private ST_OnOff historyField;

		// Token: 0x0400146E RID: 5230
		private bool historyFieldSpecified;

		// Token: 0x0400146F RID: 5231
		private string anchorField;

		// Token: 0x04001470 RID: 5232
		private string idField;
	}
}
