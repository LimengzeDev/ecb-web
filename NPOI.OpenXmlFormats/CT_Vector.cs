using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000485 RID: 1157
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Vector
	{
		// Token: 0x06002DB2 RID: 11698 RVA: 0x00076E63 File Offset: 0x00075063
		public CT_Vector()
		{
			this.itemsElementNameField = new List<ST_VectorBaseType>();
			this.itemsField = new List<object>();
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06002DB3 RID: 11699 RVA: 0x00076E81 File Offset: 0x00075081
		// (set) Token: 0x06002DB4 RID: 11700 RVA: 0x00076E8E File Offset: 0x0007508E
		[XmlElement("ui4", typeof(uint))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("bstr", typeof(string))]
		[XmlElement("cf", typeof(CT_Cf))]
		[XmlElement("clsid", typeof(string))]
		[XmlElement("cy", typeof(string))]
		[XmlElement("date", typeof(DateTime))]
		[XmlElement("error", typeof(string))]
		[XmlElement("filetime", typeof(DateTime))]
		[XmlElement("i1", typeof(sbyte))]
		[XmlElement("variant", typeof(CT_Variant))]
		[XmlElement("i4", typeof(int))]
		[XmlElement("i8", typeof(long))]
		[XmlElement("lpstr", typeof(string))]
		[XmlElement("lpwstr", typeof(string))]
		[XmlElement("r4", typeof(float))]
		[XmlElement("i2", typeof(short))]
		[XmlElement("r8", typeof(double))]
		[XmlElement("ui1", typeof(byte))]
		[XmlElement("ui2", typeof(ushort))]
		[XmlElement("bool", typeof(bool))]
		[XmlElement("ui8", typeof(ulong))]
		public object[] Items
		{
			get
			{
				return this.itemsField.ToArray();
			}
			set
			{
				if (value != null && value.Length > 0)
				{
					this.itemsField = new List<object>(value);
					return;
				}
				this.itemsField = new List<object>();
			}
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06002DB5 RID: 11701 RVA: 0x00076EB1 File Offset: 0x000750B1
		// (set) Token: 0x06002DB6 RID: 11702 RVA: 0x00076EBE File Offset: 0x000750BE
		[XmlIgnore]
		public ST_VectorBaseType[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField.ToArray();
			}
			set
			{
				if (value != null && value.Length > 0)
				{
					this.itemsElementNameField = new List<ST_VectorBaseType>(value);
					return;
				}
				this.itemsElementNameField = new List<ST_VectorBaseType>();
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x00076EE1 File Offset: 0x000750E1
		// (set) Token: 0x06002DB8 RID: 11704 RVA: 0x00076EE9 File Offset: 0x000750E9
		[XmlAttribute]
		public ST_VectorBaseType baseType
		{
			get
			{
				return this.baseTypeField;
			}
			set
			{
				this.baseTypeField = value;
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06002DB9 RID: 11705 RVA: 0x00076EF2 File Offset: 0x000750F2
		// (set) Token: 0x06002DBA RID: 11706 RVA: 0x00076EFA File Offset: 0x000750FA
		[XmlAttribute]
		public uint size
		{
			get
			{
				return this.sizeField;
			}
			set
			{
				this.sizeField = value;
			}
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x00076F03 File Offset: 0x00075103
		public int SizeOfVariantArray()
		{
			return this.SizeOfArray(ST_VectorBaseType.variant);
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x00076F0C File Offset: 0x0007510C
		public CT_Variant GetVariantArray(int p)
		{
			return this.GetObjectArray<CT_Variant>(p, ST_VectorBaseType.variant);
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x00076F16 File Offset: 0x00075116
		public int SizeOfLpstrArray()
		{
			return this.SizeOfArray(ST_VectorBaseType.lpstr);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x00076F20 File Offset: 0x00075120
		public string GetLpstrArray(int p)
		{
			return this.GetObjectArray<string>(p, ST_VectorBaseType.lpstr);
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x00076F2C File Offset: 0x0007512C
		private List<T> GetObjectList<T>(ST_VectorBaseType type) where T : class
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

		// Token: 0x06002DC0 RID: 11712 RVA: 0x00076FB0 File Offset: 0x000751B0
		private int SizeOfArray(ST_VectorBaseType type)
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

		// Token: 0x06002DC1 RID: 11713 RVA: 0x00077018 File Offset: 0x00075218
		private T GetObjectArray<T>(int p, ST_VectorBaseType type) where T : class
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

		// Token: 0x06002DC2 RID: 11714 RVA: 0x00077090 File Offset: 0x00075290
		private T AddNewObject<T>(ST_VectorBaseType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x000770EC File Offset: 0x000752EC
		private void SetObject<T>(ST_VectorBaseType type, int p, T obj) where T : class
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

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000771A0 File Offset: 0x000753A0
		private int GetObjectIndex(ST_VectorBaseType type, int p)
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

		// Token: 0x06002DC5 RID: 11717 RVA: 0x000771E4 File Offset: 0x000753E4
		private void RemoveObject(ST_VectorBaseType type, int p)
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

		// Token: 0x04001D0D RID: 7437
		private List<object> itemsField;

		// Token: 0x04001D0E RID: 7438
		private List<ST_VectorBaseType> itemsElementNameField;

		// Token: 0x04001D0F RID: 7439
		private ST_VectorBaseType baseTypeField;

		// Token: 0x04001D10 RID: 7440
		private uint sizeField;
	}
}
