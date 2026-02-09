using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200033A RID: 826
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtContentRun
	{
		// Token: 0x0600228C RID: 8844 RVA: 0x00058774 File Offset: 0x00056974
		public CT_SdtContentRun()
		{
			this.itemsElementNameField = new List<ItemsChoiceType18>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x00058794 File Offset: 0x00056994
		public static CT_SdtContentRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtContentRun ct_SdtContentRun = new CT_SdtContentRun();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "permStart")
				{
					ct_SdtContentRun.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.permStart);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_SdtContentRun.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_SdtContentRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.del);
				}
				else if (xmlNode.LocalName == "fldSimple")
				{
					ct_SdtContentRun.Items.Add(CT_SimpleField.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.fldSimple);
				}
				else if (xmlNode.LocalName == "hyperlink")
				{
					ct_SdtContentRun.Items.Add(CT_Hyperlink1.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.hyperlink);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_SdtContentRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_SdtContentRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.moveFrom);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_SdtContentRun.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.bookmarkStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_SdtContentRun.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_SdtContentRun.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.moveTo);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_SdtContentRun.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.permEnd);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_SdtContentRun.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.oMath);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_SdtContentRun.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.proofErr);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_SdtContentRun.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.r);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_SdtContentRun.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_SdtContentRun.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.smartTag);
				}
				else if (xmlNode.LocalName == "subDoc")
				{
					ct_SdtContentRun.Items.Add(CT_Rel.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.subDoc);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_SdtContentRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_SdtContentRun.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_SdtContentRun.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRun.ItemsElementName.Add(ItemsChoiceType18.bookmarkEnd);
				}
			}
			return ct_SdtContentRun;
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x00058ED0 File Offset: 0x000570D0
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
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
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
				else if (obj is CT_Bookmark)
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
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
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
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x0005930C File Offset: 0x0005750C
		// (set) Token: 0x06002290 RID: 8848 RVA: 0x00059314 File Offset: 0x00057514
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("r", typeof(CT_R), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("fldSimple", typeof(CT_SimpleField), Order = 0)]
		[XmlElement("hyperlink", typeof(CT_Hyperlink1), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 0)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 0)]
		[XmlElement("subDoc", typeof(CT_Rel), Order = 0)]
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

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x0005931D File Offset: 0x0005751D
		// (set) Token: 0x06002292 RID: 8850 RVA: 0x00059325 File Offset: 0x00057525
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<ItemsChoiceType18> ItemsElementName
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

		// Token: 0x06002293 RID: 8851 RVA: 0x0005932E File Offset: 0x0005752E
		public IEnumerable<CT_R> GetRList()
		{
			return this.GetObjectList<CT_R>(ItemsChoiceType18.r);
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x00059338 File Offset: 0x00057538
		private List<T> GetObjectList<T>(ItemsChoiceType18 type) where T : class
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

		// Token: 0x06002295 RID: 8853 RVA: 0x000593BC File Offset: 0x000575BC
		private int SizeOfArray(ItemsChoiceType18 type)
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

		// Token: 0x06002296 RID: 8854 RVA: 0x00059424 File Offset: 0x00057624
		private T GetObjectArray<T>(int p, ItemsChoiceType18 type) where T : class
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

		// Token: 0x06002297 RID: 8855 RVA: 0x0005949C File Offset: 0x0005769C
		private T InsertNewObject<T>(ItemsChoiceType18 type, int p) where T : class, new()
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

		// Token: 0x06002298 RID: 8856 RVA: 0x00059500 File Offset: 0x00057700
		private T AddNewObject<T>(ItemsChoiceType18 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0005955C File Offset: 0x0005775C
		private void SetObject<T>(ItemsChoiceType18 type, int p, T obj) where T : class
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

		// Token: 0x0600229A RID: 8858 RVA: 0x00059610 File Offset: 0x00057810
		private int GetObjectIndex(ItemsChoiceType18 type, int p)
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

		// Token: 0x0600229B RID: 8859 RVA: 0x00059654 File Offset: 0x00057854
		private void RemoveObject(ItemsChoiceType18 type, int p)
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

		// Token: 0x0400134F RID: 4943
		private ArrayList itemsField;

		// Token: 0x04001350 RID: 4944
		private List<ItemsChoiceType18> itemsElementNameField;
	}
}
