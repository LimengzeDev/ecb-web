using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200066A RID: 1642
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlInclude(typeof(CT_TrPr))]
	[Serializable]
	public class CT_TrPrBase
	{
		// Token: 0x06004548 RID: 17736 RVA: 0x000A62DF File Offset: 0x000A44DF
		public CT_TrPrBase()
		{
			this.itemsElementNameField = new List<ItemsChoiceType2>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06004549 RID: 17737 RVA: 0x000A6300 File Offset: 0x000A4500
		public static CT_TrPrBase Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TrPrBase ct_TrPrBase = new CT_TrPrBase();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "gridBefore")
				{
					ct_TrPrBase.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.gridBefore);
				}
				else if (xmlNode.LocalName == "cantSplit")
				{
					ct_TrPrBase.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.cantSplit);
				}
				else if (xmlNode.LocalName == "cnfStyle")
				{
					ct_TrPrBase.Items.Add(CT_Cnf.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.cnfStyle);
				}
				else if (xmlNode.LocalName == "divId")
				{
					ct_TrPrBase.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.divId);
				}
				else if (xmlNode.LocalName == "gridAfter")
				{
					ct_TrPrBase.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.gridAfter);
				}
				else if (xmlNode.LocalName == "trHeight")
				{
					ct_TrPrBase.Items.Add(CT_Height.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.trHeight);
				}
				else if (xmlNode.LocalName == "hidden")
				{
					ct_TrPrBase.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.hidden);
				}
				else if (xmlNode.LocalName == "tblCellSpacing")
				{
					ct_TrPrBase.Items.Add(CT_TblWidth.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.tblCellSpacing);
				}
				else if (xmlNode.LocalName == "tblHeader")
				{
					ct_TrPrBase.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.tblHeader);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_TrPrBase.Items.Add(CT_Jc.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.jc);
				}
				else if (xmlNode.LocalName == "wAfter")
				{
					ct_TrPrBase.Items.Add(CT_TblWidth.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.wAfter);
				}
				else if (xmlNode.LocalName == "wBefore")
				{
					ct_TrPrBase.Items.Add(CT_TblWidth.Parse(xmlNode, namespaceManager));
					ct_TrPrBase.ItemsElementName.Add(ItemsChoiceType2.wBefore);
				}
			}
			return ct_TrPrBase;
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x000A65F0 File Offset: 0x000A47F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			for (int i = 0; i < this.Items.Count; i++)
			{
				object obj = this.Items[i];
				if (obj is CT_DecimalNumber && this.ItemsElementName[i] == ItemsChoiceType2.gridBefore)
				{
					((CT_DecimalNumber)obj).Write(sw, "gridBefore");
				}
				else if (obj is CT_OnOff && this.ItemsElementName[i] == ItemsChoiceType2.cantSplit)
				{
					((CT_OnOff)obj).Write(sw, "cantSplit");
				}
				else if (obj is CT_Cnf && this.ItemsElementName[i] == ItemsChoiceType2.cnfStyle)
				{
					((CT_Cnf)obj).Write(sw, "cnfStyle");
				}
				else if (obj is CT_DecimalNumber && this.ItemsElementName[i] == ItemsChoiceType2.divId)
				{
					((CT_DecimalNumber)obj).Write(sw, "divId");
				}
				else if (obj is CT_DecimalNumber && this.ItemsElementName[i] == ItemsChoiceType2.gridAfter)
				{
					((CT_DecimalNumber)obj).Write(sw, "gridAfter");
				}
				else if (obj is CT_Height && this.ItemsElementName[i] == ItemsChoiceType2.trHeight)
				{
					((CT_Height)obj).Write(sw, "trHeight");
				}
				else if (obj is CT_OnOff && this.ItemsElementName[i] == ItemsChoiceType2.hidden)
				{
					((CT_OnOff)obj).Write(sw, "hidden");
				}
				else if (obj is CT_TblWidth && this.ItemsElementName[i] == ItemsChoiceType2.tblCellSpacing)
				{
					((CT_TblWidth)obj).Write(sw, "tblCellSpacing");
				}
				else if (obj is CT_OnOff && this.ItemsElementName[i] == ItemsChoiceType2.tblHeader)
				{
					((CT_OnOff)obj).Write(sw, "tblHeader");
				}
				else if (obj is CT_Jc && this.ItemsElementName[i] == ItemsChoiceType2.jc)
				{
					((CT_Jc)obj).Write(sw, "jc");
				}
				else if (obj is CT_TblWidth && this.ItemsElementName[i] == ItemsChoiceType2.wAfter)
				{
					((CT_TblWidth)obj).Write(sw, "wAfter");
				}
				else if (obj is CT_TblWidth && this.ItemsElementName[i] == ItemsChoiceType2.wBefore)
				{
					((CT_TblWidth)obj).Write(sw, "wBefore");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A54 RID: 6740
		// (get) Token: 0x0600454B RID: 17739 RVA: 0x000A6863 File Offset: 0x000A4A63
		// (set) Token: 0x0600454C RID: 17740 RVA: 0x000A686B File Offset: 0x000A4A6B
		[XmlElement("gridBefore", typeof(CT_DecimalNumber), Order = 0)]
		[XmlElement("tblCellSpacing", typeof(CT_TblWidth), Order = 0)]
		[XmlElement("cantSplit", typeof(CT_OnOff), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("divId", typeof(CT_DecimalNumber), Order = 0)]
		[XmlElement("gridAfter", typeof(CT_DecimalNumber), Order = 0)]
		[XmlElement("hidden", typeof(CT_OnOff), Order = 0)]
		[XmlElement("jc", typeof(CT_Jc), Order = 0)]
		[XmlElement("cnfStyle", typeof(CT_Cnf), Order = 0)]
		[XmlElement("tblHeader", typeof(CT_OnOff), Order = 0)]
		[XmlElement("trHeight", typeof(CT_Height), Order = 0)]
		[XmlElement("wAfter", typeof(CT_TblWidth), Order = 0)]
		[XmlElement("wBefore", typeof(CT_TblWidth), Order = 0)]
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

		// Token: 0x17001A55 RID: 6741
		// (get) Token: 0x0600454D RID: 17741 RVA: 0x000A6874 File Offset: 0x000A4A74
		// (set) Token: 0x0600454E RID: 17742 RVA: 0x000A687C File Offset: 0x000A4A7C
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType2> ItemsElementName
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

		// Token: 0x0600454F RID: 17743 RVA: 0x000A6885 File Offset: 0x000A4A85
		public int SizeOfTrHeightArray()
		{
			return this.SizeOfArray(ItemsChoiceType2.trHeight);
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x000A688F File Offset: 0x000A4A8F
		public CT_Height GetTrHeightArray(int p)
		{
			return this.GetObjectArray<CT_Height>(p, ItemsChoiceType2.trHeight);
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x000A689A File Offset: 0x000A4A9A
		public CT_Height AddNewTrHeight()
		{
			return this.AddNewObject<CT_Height>(ItemsChoiceType2.trHeight);
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x000A68A4 File Offset: 0x000A4AA4
		public CT_OnOff AddNewCantSplit()
		{
			return this.AddNewObject<CT_OnOff>(ItemsChoiceType2.cantSplit);
		}

		// Token: 0x06004553 RID: 17747 RVA: 0x000A68AD File Offset: 0x000A4AAD
		public List<CT_OnOff> GetCantSplitList()
		{
			return this.GetObjectList<CT_OnOff>(ItemsChoiceType2.cantSplit);
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x000A68B6 File Offset: 0x000A4AB6
		public CT_OnOff AddNewTblHeader()
		{
			return this.AddNewObject<CT_OnOff>(ItemsChoiceType2.tblHeader);
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x000A68BF File Offset: 0x000A4ABF
		public List<CT_OnOff> GetTblHeaderList()
		{
			return this.GetObjectList<CT_OnOff>(ItemsChoiceType2.tblHeader);
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x000A68C8 File Offset: 0x000A4AC8
		public int SizeOfTblHeaderArray()
		{
			return this.SizeOfArray(ItemsChoiceType2.tblHeader);
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x000A68D1 File Offset: 0x000A4AD1
		public int SizeOfCantSplitArray()
		{
			return this.SizeOfArray(ItemsChoiceType2.cantSplit);
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x000A68DC File Offset: 0x000A4ADC
		private List<T> GetObjectList<T>(ItemsChoiceType2 type) where T : class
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

		// Token: 0x06004559 RID: 17753 RVA: 0x000A6960 File Offset: 0x000A4B60
		private int SizeOfArray(ItemsChoiceType2 type)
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

		// Token: 0x0600455A RID: 17754 RVA: 0x000A69C8 File Offset: 0x000A4BC8
		private T GetObjectArray<T>(int p, ItemsChoiceType2 type) where T : class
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

		// Token: 0x0600455B RID: 17755 RVA: 0x000A6A40 File Offset: 0x000A4C40
		private T InsertNewObject<T>(ItemsChoiceType2 type, int p) where T : class, new()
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

		// Token: 0x0600455C RID: 17756 RVA: 0x000A6AA4 File Offset: 0x000A4CA4
		private T AddNewObject<T>(ItemsChoiceType2 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x0600455D RID: 17757 RVA: 0x000A6B00 File Offset: 0x000A4D00
		private void SetObject<T>(ItemsChoiceType2 type, int p, T obj) where T : class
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

		// Token: 0x0600455E RID: 17758 RVA: 0x000A6BB4 File Offset: 0x000A4DB4
		private int GetObjectIndex(ItemsChoiceType2 type, int p)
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

		// Token: 0x0600455F RID: 17759 RVA: 0x000A6BF8 File Offset: 0x000A4DF8
		private void RemoveObject(ItemsChoiceType2 type, int p)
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

		// Token: 0x04002B9E RID: 11166
		private ArrayList itemsField;

		// Token: 0x04002B9F RID: 11167
		private List<ItemsChoiceType2> itemsElementNameField;
	}
}
