using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000334 RID: 820
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtContentBlock
	{
		// Token: 0x0600225F RID: 8799 RVA: 0x000562CA File Offset: 0x000544CA
		public CT_SdtContentBlock()
		{
			this.itemsElementNameField = new List<ItemsChoiceType19>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x000562E8 File Offset: 0x000544E8
		public static CT_SdtContentBlock Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtContentBlock ct_SdtContentBlock = new CT_SdtContentBlock();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_SdtContentBlock.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.bookmarkStart);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_SdtContentBlock.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_SdtContentBlock.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_SdtContentBlock.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_SdtContentBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_SdtContentBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_SdtContentBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_SdtContentBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_SdtContentBlock.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_SdtContentBlock.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.p);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_SdtContentBlock.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_SdtContentBlock.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_SdtContentBlock.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_SdtContentBlock.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.sdt);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ct_SdtContentBlock.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ct_SdtContentBlock.ItemsElementName.Add(ItemsChoiceType19.tbl);
				}
			}
			return ct_SdtContentBlock;
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x00056980 File Offset: 0x00054B80
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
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
				else if (obj is CT_CustomXmlBlock)
				{
					((CT_CustomXmlBlock)obj).Write(sw, "customXml");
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
				else if (obj is CT_P)
				{
					((CT_P)obj).Write(sw, "p");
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
				else if (obj is CT_SdtBlock)
				{
					((CT_SdtBlock)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Tbl)
				{
					((CT_Tbl)obj).Write(sw, "tbl");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x00056D64 File Offset: 0x00054F64
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x00056D6C File Offset: 0x00054F6C
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("p", typeof(CT_P), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 0)]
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

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x00056D75 File Offset: 0x00054F75
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x00056D7D File Offset: 0x00054F7D
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType19> ItemsElementName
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

		// Token: 0x06002266 RID: 8806 RVA: 0x00056D86 File Offset: 0x00054F86
		public CT_P AddNewP()
		{
			return this.AddNewObject<CT_P>(ItemsChoiceType19.p);
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x00056D90 File Offset: 0x00054F90
		private List<T> GetObjectList<T>(ItemsChoiceType19 type) where T : class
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

		// Token: 0x06002268 RID: 8808 RVA: 0x00056E14 File Offset: 0x00055014
		private int SizeOfArray(ItemsChoiceType19 type)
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

		// Token: 0x06002269 RID: 8809 RVA: 0x00056E7C File Offset: 0x0005507C
		private T GetObjectArray<T>(int p, ItemsChoiceType19 type) where T : class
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

		// Token: 0x0600226A RID: 8810 RVA: 0x00056EF4 File Offset: 0x000550F4
		private T InsertNewObject<T>(ItemsChoiceType19 type, int p) where T : class, new()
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

		// Token: 0x0600226B RID: 8811 RVA: 0x00056F58 File Offset: 0x00055158
		private T AddNewObject<T>(ItemsChoiceType19 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x00056FB4 File Offset: 0x000551B4
		private void SetObject<T>(ItemsChoiceType19 type, int p, T obj) where T : class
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

		// Token: 0x0600226D RID: 8813 RVA: 0x00057068 File Offset: 0x00055268
		private int GetObjectIndex(ItemsChoiceType19 type, int p)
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

		// Token: 0x0600226E RID: 8814 RVA: 0x000570AC File Offset: 0x000552AC
		private void RemoveObject(ItemsChoiceType19 type, int p)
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

		// Token: 0x04001314 RID: 4884
		private ArrayList itemsField;

		// Token: 0x04001315 RID: 4885
		private List<ItemsChoiceType19> itemsElementNameField;
	}
}
