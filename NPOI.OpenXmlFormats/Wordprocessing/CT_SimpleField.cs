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
	// Token: 0x0200036A RID: 874
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SimpleField
	{
		// Token: 0x0600237F RID: 9087 RVA: 0x0005ADEE File Offset: 0x00058FEE
		public CT_SimpleField()
		{
			this.itemsElementNameField = new List<ItemsChoiceType13>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x0005AE0C File Offset: 0x0005900C
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x0005AE14 File Offset: 0x00059014
		[XmlElement(Order = 0)]
		public CT_Text fldData
		{
			get
			{
				return this.fldDataField;
			}
			set
			{
				this.fldDataField = value;
			}
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x0005AE20 File Offset: 0x00059020
		public static CT_SimpleField Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SimpleField ct_SimpleField = new CT_SimpleField();
			ct_SimpleField.instr = XmlHelper.ReadString(node.Attributes["w:instr"]);
			if (node.Attributes["w:fldLock"] != null)
			{
				ct_SimpleField.fldLock = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:fldLock"].Value);
			}
			if (node.Attributes["w:dirty"] != null)
			{
				ct_SimpleField.dirty = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:dirty"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "subDoc")
				{
					ct_SimpleField.Items.Add(CT_Rel.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.subDoc);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_SimpleField.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_SimpleField.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_SimpleField.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_SimpleField.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_SimpleField.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.smartTag);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_SimpleField.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_SimpleField.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.del);
				}
				else if (xmlNode.LocalName == "fldSimple")
				{
					ct_SimpleField.Items.Add(CT_SimpleField.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.fldSimple);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_SimpleField.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_SimpleField.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_SimpleField.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_SimpleField.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_SimpleField.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_SimpleField.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.proofErr);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_SimpleField.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.r);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_SimpleField.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.ins);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "hyperlink")
				{
					ct_SimpleField.Items.Add(CT_Hyperlink1.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.hyperlink);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_SimpleField.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_SimpleField.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_SimpleField.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_SimpleField.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_SimpleField.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_SimpleField.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_SimpleField.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_SimpleField.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SimpleField.ItemsElementName.Add(ItemsChoiceType13.customXmlInsRangeEnd);
				}
			}
			return ct_SimpleField;
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x0005B5FC File Offset: 0x000597FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:instr", this.instr);
			XmlHelper.WriteAttribute(sw, "w:fldLock", this.fldLock.ToString());
			XmlHelper.WriteAttribute(sw, "w:dirty", this.dirty.ToString());
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Rel)
				{
					((CT_Rel)obj).Write(sw, "subDoc");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_SdtRun)
				{
					((CT_SdtRun)obj).Write(sw, "sdt");
				}
				else if (obj is CT_SmartTagRun)
				{
					((CT_SmartTagRun)obj).Write(sw, "smartTag");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_SimpleField)
				{
					((CT_SimpleField)obj).Write(sw, "fldSimple");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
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
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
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
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_Hyperlink1)
				{
					((CT_Hyperlink1)obj).Write(sw, "hyperlink");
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
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x0005BA80 File Offset: 0x00059C80
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x0005BA88 File Offset: 0x00059C88
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("fldSimple", typeof(CT_SimpleField), Order = 1)]
		[XmlElement("hyperlink", typeof(CT_Hyperlink1), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("subDoc", typeof(CT_Rel), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("r", typeof(CT_R), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 1)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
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

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x0005BA91 File Offset: 0x00059C91
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x0005BA99 File Offset: 0x00059C99
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceType13> ItemsElementName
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

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x0005BAA2 File Offset: 0x00059CA2
		// (set) Token: 0x06002389 RID: 9097 RVA: 0x0005BAAA File Offset: 0x00059CAA
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string instr
		{
			get
			{
				return this.instrField;
			}
			set
			{
				this.instrField = value;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x0005BAB3 File Offset: 0x00059CB3
		// (set) Token: 0x0600238B RID: 9099 RVA: 0x0005BABB File Offset: 0x00059CBB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff fldLock
		{
			get
			{
				return this.fldLockField;
			}
			set
			{
				this.fldLockField = value;
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x0005BAC4 File Offset: 0x00059CC4
		// (set) Token: 0x0600238D RID: 9101 RVA: 0x0005BACC File Offset: 0x00059CCC
		[XmlIgnore]
		public bool fldLockSpecified
		{
			get
			{
				return this.fldLockFieldSpecified;
			}
			set
			{
				this.fldLockFieldSpecified = value;
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x0005BAD5 File Offset: 0x00059CD5
		// (set) Token: 0x0600238F RID: 9103 RVA: 0x0005BADD File Offset: 0x00059CDD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff dirty
		{
			get
			{
				return this.dirtyField;
			}
			set
			{
				this.dirtyField = value;
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x0005BAE6 File Offset: 0x00059CE6
		// (set) Token: 0x06002391 RID: 9105 RVA: 0x0005BAEE File Offset: 0x00059CEE
		[XmlIgnore]
		public bool dirtySpecified
		{
			get
			{
				return this.dirtyFieldSpecified;
			}
			set
			{
				this.dirtyFieldSpecified = value;
			}
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x0005BAF7 File Offset: 0x00059CF7
		public IEnumerable<CT_R> GetRList()
		{
			return this.GetObjectList<CT_R>(ItemsChoiceType13.r);
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x0005BB04 File Offset: 0x00059D04
		private List<T> GetObjectList<T>(ItemsChoiceType13 type) where T : class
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

		// Token: 0x06002394 RID: 9108 RVA: 0x0005BB88 File Offset: 0x00059D88
		private int SizeOfArray(ItemsChoiceType13 type)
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

		// Token: 0x06002395 RID: 9109 RVA: 0x0005BBF0 File Offset: 0x00059DF0
		private T GetObjectArray<T>(int p, ItemsChoiceType13 type) where T : class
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

		// Token: 0x06002396 RID: 9110 RVA: 0x0005BC68 File Offset: 0x00059E68
		private T InsertNewObject<T>(ItemsChoiceType13 type, int p) where T : class, new()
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

		// Token: 0x06002397 RID: 9111 RVA: 0x0005BCCC File Offset: 0x00059ECC
		private T AddNewObject<T>(ItemsChoiceType13 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0005BD28 File Offset: 0x00059F28
		private void SetObject<T>(ItemsChoiceType13 type, int p, T obj) where T : class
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

		// Token: 0x06002399 RID: 9113 RVA: 0x0005BDDC File Offset: 0x00059FDC
		private int GetObjectIndex(ItemsChoiceType13 type, int p)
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

		// Token: 0x0600239A RID: 9114 RVA: 0x0005BE20 File Offset: 0x0005A020
		private void RemoveObject(ItemsChoiceType13 type, int p)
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

		// Token: 0x0400145E RID: 5214
		private CT_Text fldDataField;

		// Token: 0x0400145F RID: 5215
		private ArrayList itemsField;

		// Token: 0x04001460 RID: 5216
		private List<ItemsChoiceType13> itemsElementNameField;

		// Token: 0x04001461 RID: 5217
		private string instrField;

		// Token: 0x04001462 RID: 5218
		private ST_OnOff fldLockField;

		// Token: 0x04001463 RID: 5219
		private bool fldLockFieldSpecified;

		// Token: 0x04001464 RID: 5220
		private ST_OnOff dirtyField;

		// Token: 0x04001465 RID: 5221
		private bool dirtyFieldSpecified;
	}
}
