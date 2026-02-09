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
	// Token: 0x020002BA RID: 698
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Comment : CT_TrackChange
	{
		// Token: 0x06001F08 RID: 7944 RVA: 0x00049972 File Offset: 0x00047B72
		public CT_Comment()
		{
			this.itemsElementNameField = new List<ItemsChoiceType50>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x00049990 File Offset: 0x00047B90
		public new static CT_Comment Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Comment ct_Comment = new CT_Comment();
			ct_Comment.initials = XmlHelper.ReadString(node.Attributes["w:initials"]);
			ct_Comment.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_Comment.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_Comment.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "permStart")
				{
					ct_Comment.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.permStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Comment.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Comment.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_Comment.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.permEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Comment.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_Comment.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_Comment.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.sdt);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ct_Comment.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.tbl);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Comment.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Comment.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_Comment.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_Comment.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.oMathPara);
				}
				else if (xmlNode.LocalName == "altChunk")
				{
					ct_Comment.Items.Add(CT_AltChunk.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.altChunk);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Comment.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Comment.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.bookmarkStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Comment.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Comment.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Comment.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.commentRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_Comment.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.moveTo);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Comment.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Comment.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_Comment.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXml);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Comment.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_Comment.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.p);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Comment.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_Comment.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_Comment.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_Comment.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.moveFrom);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Comment.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Comment.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Comment.ItemsElementName.Add(ItemsChoiceType50.moveFromRangeEnd);
				}
			}
			return ct_Comment;
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x0004A0CC File Offset: 0x000482CC
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:initials", this.initials);
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "w:id", base.id);
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_SdtBlock)
				{
					((CT_SdtBlock)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Tbl)
				{
					((CT_Tbl)obj).Write(sw, "tbl");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_AltChunk)
				{
					((CT_AltChunk)obj).Write(sw, "altChunk");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_CustomXmlBlock)
				{
					((CT_CustomXmlBlock)obj).Write(sw, "customXml");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_P)
				{
					((CT_P)obj).Write(sw, "p");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06001F0B RID: 7947 RVA: 0x0004A510 File Offset: 0x00048710
		// (set) Token: 0x06001F0C RID: 7948 RVA: 0x0004A518 File Offset: 0x00048718
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("p", typeof(CT_P), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("altChunk", typeof(CT_AltChunk), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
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

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x0004A521 File Offset: 0x00048721
		// (set) Token: 0x06001F0E RID: 7950 RVA: 0x0004A529 File Offset: 0x00048729
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<ItemsChoiceType50> ItemsElementName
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

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06001F0F RID: 7951 RVA: 0x0004A532 File Offset: 0x00048732
		// (set) Token: 0x06001F10 RID: 7952 RVA: 0x0004A53A File Offset: 0x0004873A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string initials
		{
			get
			{
				return this.initialsField;
			}
			set
			{
				this.initialsField = value;
			}
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x0004A543 File Offset: 0x00048743
		public IList<CT_P> GetPList()
		{
			return this.GetObjectList<CT_P>(ItemsChoiceType50.p);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0004A550 File Offset: 0x00048750
		private List<T> GetObjectList<T>(ItemsChoiceType50 type) where T : class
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

		// Token: 0x06001F13 RID: 7955 RVA: 0x0004A5D4 File Offset: 0x000487D4
		private int SizeOfArray(ItemsChoiceType50 type)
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

		// Token: 0x06001F14 RID: 7956 RVA: 0x0004A63C File Offset: 0x0004883C
		private T GetObjectArray<T>(int p, ItemsChoiceType50 type) where T : class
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

		// Token: 0x06001F15 RID: 7957 RVA: 0x0004A6B4 File Offset: 0x000488B4
		private T InsertNewObject<T>(ItemsChoiceType50 type, int p) where T : class, new()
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

		// Token: 0x06001F16 RID: 7958 RVA: 0x0004A718 File Offset: 0x00048918
		private T AddNewObject<T>(ItemsChoiceType50 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0004A774 File Offset: 0x00048974
		private void SetObject<T>(ItemsChoiceType50 type, int p, T obj) where T : class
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

		// Token: 0x06001F18 RID: 7960 RVA: 0x0004A828 File Offset: 0x00048A28
		private int GetObjectIndex(ItemsChoiceType50 type, int p)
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

		// Token: 0x06001F19 RID: 7961 RVA: 0x0004A86C File Offset: 0x00048A6C
		private void RemoveObject(ItemsChoiceType50 type, int p)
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

		// Token: 0x04000FAD RID: 4013
		private ArrayList itemsField;

		// Token: 0x04000FAE RID: 4014
		private List<ItemsChoiceType50> itemsElementNameField;

		// Token: 0x04000FAF RID: 4015
		private string initialsField;
	}
}
