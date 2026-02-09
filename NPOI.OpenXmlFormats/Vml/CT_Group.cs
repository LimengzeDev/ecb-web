using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005BD RID: 1469
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_Group
	{
		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06003ADC RID: 15068 RVA: 0x0008DE44 File Offset: 0x0008C044
		// (set) Token: 0x06003ADD RID: 15069 RVA: 0x0008DE5B File Offset: 0x0008C05B
		[XmlElement("group", typeof(CT_Group))]
		[XmlElement("arc", typeof(CT_Arc))]
		[XmlElement("curve", typeof(CT_Curve))]
		[XmlElement("fill", typeof(CT_Fill))]
		[XmlElement("formulas", typeof(CT_Formulas))]
		[XmlElement("ClientData", typeof(CT_ClientData), Namespace = "urn:schemas-microsoft-com:office:excel")]
		[XmlElement("handles", typeof(CT_Handles))]
		[XmlElement("image", typeof(CT_Image))]
		[XmlElement("imagedata", typeof(CT_ImageData))]
		[XmlElement("line", typeof(CT_Line))]
		[XmlElement("oval", typeof(CT_Oval))]
		[XmlElement("path", typeof(CT_Path))]
		[XmlElement("wrap", typeof(CT_Wrap), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("rect", typeof(CT_Rect))]
		[XmlElement("roundrect", typeof(CT_RoundRect))]
		[XmlElement("shadow", typeof(CT_Shadow))]
		[XmlElement("shape", typeof(CT_Shape))]
		[XmlElement("shapetype", typeof(CT_Shapetype))]
		[XmlElement("stroke", typeof(CT_Stroke))]
		[XmlElement("textbox", typeof(CT_Textbox))]
		[XmlElement("textpath", typeof(CT_TextPath))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("polyline", typeof(CT_PolyLine))]
		[XmlElement("textdata", typeof(CT_Rel), Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		[XmlElement("anchorlock", typeof(CT_AnchorLock), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderbottom", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderleft", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderright", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("bordertop", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		public object[] Items
		{
			get
			{
				if (this.itemsField == null)
				{
					return null;
				}
				return this.itemsField.ToArray();
			}
			set
			{
				if (value == null)
				{
					this.itemsField = new List<object>();
					return;
				}
				this.itemsField = new List<object>(value);
			}
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06003ADE RID: 15070 RVA: 0x0008DE78 File Offset: 0x0008C078
		// (set) Token: 0x06003ADF RID: 15071 RVA: 0x0008DE85 File Offset: 0x0008C085
		[XmlElement("ItemsElementName")]
		[XmlIgnore]
		public ItemsChoiceType6[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField.ToArray();
			}
			set
			{
				if (value == null)
				{
					this.itemsElementNameField = new List<ItemsChoiceType6>();
					return;
				}
				this.itemsElementNameField = new List<ItemsChoiceType6>(value);
			}
		}

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x0008DEA2 File Offset: 0x0008C0A2
		// (set) Token: 0x06003AE1 RID: 15073 RVA: 0x0008DEAA File Offset: 0x0008C0AA
		[XmlAttribute]
		public ST_TrueFalse filled
		{
			get
			{
				return this.filledField;
			}
			set
			{
				this.filledField = value;
			}
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06003AE2 RID: 15074 RVA: 0x0008DEB3 File Offset: 0x0008C0B3
		// (set) Token: 0x06003AE3 RID: 15075 RVA: 0x0008DEBB File Offset: 0x0008C0BB
		[XmlIgnore]
		public bool filledSpecified
		{
			get
			{
				return this.filledFieldSpecified;
			}
			set
			{
				this.filledFieldSpecified = value;
			}
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06003AE4 RID: 15076 RVA: 0x0008DEC4 File Offset: 0x0008C0C4
		// (set) Token: 0x06003AE5 RID: 15077 RVA: 0x0008DECC File Offset: 0x0008C0CC
		[XmlAttribute]
		public string fillcolor
		{
			get
			{
				return this.fillcolorField;
			}
			set
			{
				this.fillcolorField = value;
			}
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06003AE6 RID: 15078 RVA: 0x0008DED5 File Offset: 0x0008C0D5
		// (set) Token: 0x06003AE7 RID: 15079 RVA: 0x0008DEDD File Offset: 0x0008C0DD
		[XmlAttribute]
		public ST_EditAs editas
		{
			get
			{
				return this.editasField;
			}
			set
			{
				this.editasField = value;
			}
		}

		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x0008DEE6 File Offset: 0x0008C0E6
		// (set) Token: 0x06003AE9 RID: 15081 RVA: 0x0008DEEE File Offset: 0x0008C0EE
		[XmlIgnore]
		public bool editasSpecified
		{
			get
			{
				return this.editasFieldSpecified;
			}
			set
			{
				this.editasFieldSpecified = value;
			}
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x0008DEF7 File Offset: 0x0008C0F7
		public CT_Shapetype AddNewShapetype()
		{
			return this.AddNewObject<CT_Shapetype>(ItemsChoiceType6.shapetype);
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x0008DF04 File Offset: 0x0008C104
		private List<T> GetObjectList<T>(ItemsChoiceType6 type) where T : class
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

		// Token: 0x06003AEC RID: 15084 RVA: 0x0008DF88 File Offset: 0x0008C188
		private int SizeOfObjectArray(ItemsChoiceType6 type)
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

		// Token: 0x06003AED RID: 15085 RVA: 0x0008DFF0 File Offset: 0x0008C1F0
		private T GetObjectArray<T>(int p, ItemsChoiceType6 type) where T : class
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

		// Token: 0x06003AEE RID: 15086 RVA: 0x0008E068 File Offset: 0x0008C268
		private T InsertNewObject<T>(ItemsChoiceType6 type, int p) where T : class, new()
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

		// Token: 0x06003AEF RID: 15087 RVA: 0x0008E0CC File Offset: 0x0008C2CC
		private T AddNewObject<T>(ItemsChoiceType6 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x0008E128 File Offset: 0x0008C328
		private void SetObjectArray<T>(ItemsChoiceType6 type, int p, T obj) where T : class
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

		// Token: 0x06003AF1 RID: 15089 RVA: 0x0008E1DC File Offset: 0x0008C3DC
		private int GetObjectIndex(ItemsChoiceType6 type, int p)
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

		// Token: 0x06003AF2 RID: 15090 RVA: 0x0008E220 File Offset: 0x0008C420
		private void RemoveObject(ItemsChoiceType6 type, int p)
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

		// Token: 0x06003AF3 RID: 15091 RVA: 0x0008E28C File Offset: 0x0008C48C
		public CT_Shape AddNewShape()
		{
			return this.AddNewObject<CT_Shape>(ItemsChoiceType6.shape);
		}

		// Token: 0x04002500 RID: 9472
		private List<object> itemsField = new List<object>();

		// Token: 0x04002501 RID: 9473
		private List<ItemsChoiceType6> itemsElementNameField = new List<ItemsChoiceType6>();

		// Token: 0x04002502 RID: 9474
		private ST_TrueFalse filledField;

		// Token: 0x04002503 RID: 9475
		private bool filledFieldSpecified;

		// Token: 0x04002504 RID: 9476
		private string fillcolorField;

		// Token: 0x04002505 RID: 9477
		private ST_EditAs editasField;

		// Token: 0x04002506 RID: 9478
		private bool editasFieldSpecified;
	}
}
