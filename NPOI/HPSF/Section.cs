using System;
using System.Collections;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000152 RID: 338
	public class Section
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00026061 File Offset: 0x00024261
		public ClassID FormatID
		{
			get
			{
				return this.formatID;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00026069 File Offset: 0x00024269
		public long OffSet
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00026071 File Offset: 0x00024271
		public virtual int Size
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00026079 File Offset: 0x00024279
		public virtual int PropertyCount
		{
			get
			{
				return this.properties.Length;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00026083 File Offset: 0x00024283
		public virtual Property[] Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002608B File Offset: 0x0002428B
		protected Section()
		{
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00026094 File Offset: 0x00024294
		public Section(byte[] src, int offset)
		{
			this.formatID = new ClassID(src, offset);
			int num = offset + 16;
			this.offset = LittleEndian.GetUInt(src, num);
			num = (int)this.offset;
			this.size = (int)LittleEndian.GetUInt(src, num);
			num += 4;
			int num2 = (int)LittleEndian.GetUInt(src, num);
			num += 4;
			this.properties = new Property[num2];
			int num3 = num;
			ArrayList arrayList = new ArrayList(num2);
			for (int i = 0; i < this.properties.Length; i++)
			{
				Section.PropertyListEntry propertyListEntry = new Section.PropertyListEntry();
				propertyListEntry.id = (int)LittleEndian.GetUInt(src, num3);
				num3 += 4;
				propertyListEntry.offset = (int)LittleEndian.GetUInt(src, num3);
				num3 += 4;
				arrayList.Add(propertyListEntry);
			}
			arrayList.Sort();
			for (int j = 0; j < num2 - 1; j++)
			{
				Section.PropertyListEntry propertyListEntry2 = (Section.PropertyListEntry)arrayList[j];
				Section.PropertyListEntry propertyListEntry3 = (Section.PropertyListEntry)arrayList[j + 1];
				propertyListEntry2.Length = propertyListEntry3.offset - propertyListEntry2.offset;
			}
			if (num2 > 0)
			{
				Section.PropertyListEntry propertyListEntry = (Section.PropertyListEntry)arrayList[num2 - 1];
				propertyListEntry.Length = this.size - propertyListEntry.offset;
			}
			int num4 = -1;
			IEnumerator enumerator = arrayList.GetEnumerator();
			while (num4 == -1 && enumerator.MoveNext())
			{
				Section.PropertyListEntry propertyListEntry = (Section.PropertyListEntry)enumerator.Current;
				if (propertyListEntry.id == 1)
				{
					int num5 = (int)(this.offset + (long)propertyListEntry.offset);
					long @uint = LittleEndian.GetUInt(src, num5);
					num5 += 4;
					if (@uint != 2L)
					{
						throw new HPSFRuntimeException("Value type of property ID 1 is not VT_I2 but " + @uint + ".");
					}
					num4 = LittleEndian.GetUShort(src, num5);
				}
			}
			int num6 = 0;
			foreach (object obj in arrayList)
			{
				Section.PropertyListEntry propertyListEntry = (Section.PropertyListEntry)obj;
				Property property = new Property((long)propertyListEntry.id, src, this.offset + (long)propertyListEntry.offset, propertyListEntry.Length, num4);
				if (property.ID == 1L)
				{
					property = new Property(property.ID, property.Type, num4);
				}
				this.properties[num6++] = property;
			}
			this.dictionary = (IDictionary)this.GetProperty(0L);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x000262E0 File Offset: 0x000244E0
		public virtual object GetProperty(long id)
		{
			this.wasNull = false;
			for (int i = 0; i < this.properties.Length; i++)
			{
				if (id == this.properties[i].ID)
				{
					return this.properties[i].Value;
				}
			}
			this.wasNull = true;
			return null;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00026330 File Offset: 0x00024530
		public virtual int GetPropertyIntValue(long id)
		{
			object property = this.GetProperty(id);
			if (property == null)
			{
				return 0;
			}
			if (!(property is long) && !(property is int))
			{
				throw new HPSFRuntimeException("This property is not an integer type, but " + property.GetType().Name + ".");
			}
			return (int)property;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00026380 File Offset: 0x00024580
		public virtual bool GetPropertyBooleanValue(int id)
		{
			object property = this.GetProperty((long)id);
			return property != null && (bool)this.GetProperty((long)id);
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x000263A8 File Offset: 0x000245A8
		public virtual bool WasNull
		{
			get
			{
				return this.wasNull;
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x000263B0 File Offset: 0x000245B0
		public string GetPIDString(long pid)
		{
			string text = null;
			if (this.dictionary != null)
			{
				text = (string)this.dictionary[pid];
			}
			if (text == null)
			{
				text = SectionIDMap.GetPIDString(this.FormatID.Bytes, pid);
			}
			if (text == null)
			{
				text = "[undefined]";
			}
			return text;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00026400 File Offset: 0x00024600
		public override bool Equals(object o)
		{
			if (o == null || !(o is Section))
			{
				return false;
			}
			Section section = (Section)o;
			if (!section.FormatID.Equals(this.FormatID))
			{
				return false;
			}
			Property[] array = new Property[this.Properties.Length];
			Property[] array2 = new Property[section.Properties.Length];
			Array.Copy(this.Properties, 0, array, 0, array.Length);
			Array.Copy(section.Properties, 0, array2, 0, array2.Length);
			Property property = null;
			Property property2 = null;
			for (int i = 0; i < array.Length; i++)
			{
				long id = array[i].ID;
				if (id == 0L)
				{
					property = array[i];
					array = this.Remove(array, i);
					i--;
				}
				if (id == 1L)
				{
					array = this.Remove(array, i);
					i--;
				}
			}
			for (int j = 0; j < array2.Length; j++)
			{
				long id2 = array2[j].ID;
				if (id2 == 0L)
				{
					property2 = array2[j];
					array2 = this.Remove(array2, j);
					j--;
				}
				if (id2 == 1L)
				{
					array2 = this.Remove(array2, j);
					j--;
				}
			}
			if (array.Length != array2.Length)
			{
				return false;
			}
			bool flag = true;
			if (property != null && property2 != null)
			{
				Hashtable hashtable = (Hashtable)property.Value;
				Hashtable hashtable2 = (Hashtable)property2.Value;
				flag = (hashtable.Count == hashtable2.Count);
			}
			else if (property != null || property2 != null)
			{
				flag = false;
			}
			return flag && Util.AreEqual(array, array2);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00026570 File Offset: 0x00024770
		private Property[] Remove(Property[] pa, int i)
		{
			Property[] array = new Property[pa.Length - 1];
			if (i > 0)
			{
				Array.Copy(pa, 0, array, 0, i);
			}
			Array.Copy(pa, i + 1, array, i, array.Length - i);
			return array;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x000265A8 File Offset: 0x000247A8
		public override int GetHashCode()
		{
			long num = 0L;
			num += (long)this.FormatID.GetHashCode();
			Property[] array = this.Properties;
			for (int i = 0; i < array.Length; i++)
			{
				num += (long)array[i].GetHashCode();
			}
			return (int)(num & (long)((ulong)-1));
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x000265F0 File Offset: 0x000247F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Property[] array = this.Properties;
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append('[');
			stringBuilder.Append("formatID: ");
			stringBuilder.Append(this.FormatID);
			stringBuilder.Append(", offset: ");
			stringBuilder.Append(this.OffSet);
			stringBuilder.Append(", propertyCount: ");
			stringBuilder.Append(this.PropertyCount);
			stringBuilder.Append(", size: ");
			stringBuilder.Append(this.Size);
			stringBuilder.Append(", properties: [\n");
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString());
				stringBuilder.Append(",\n");
			}
			stringBuilder.Append(']');
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000266D6 File Offset: 0x000248D6
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000266F1 File Offset: 0x000248F1
		public virtual IDictionary Dictionary
		{
			get
			{
				if (this.dictionary == null)
				{
					this.dictionary = new Hashtable();
				}
				return this.dictionary;
			}
			set
			{
				this.dictionary = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x000266FC File Offset: 0x000248FC
		public int Codepage
		{
			get
			{
				if (this.GetProperty(1L) == null)
				{
					return -1;
				}
				return (int)this.GetProperty(1L);
			}
		}

		// Token: 0x040006F2 RID: 1778
		protected IDictionary dictionary;

		// Token: 0x040006F3 RID: 1779
		protected ClassID formatID;

		// Token: 0x040006F4 RID: 1780
		protected long offset;

		// Token: 0x040006F5 RID: 1781
		protected int size;

		// Token: 0x040006F6 RID: 1782
		protected Property[] properties;

		// Token: 0x040006F7 RID: 1783
		private bool wasNull;

		// Token: 0x02000153 RID: 339
		private class PropertyListEntry : IComparable
		{
			// Token: 0x060009BD RID: 2493 RVA: 0x00026724 File Offset: 0x00024924
			public int CompareTo(object o)
			{
				if (!(o is Section.PropertyListEntry))
				{
					throw new InvalidCastException(o.ToString());
				}
				int num = ((Section.PropertyListEntry)o).offset;
				if (this.offset < num)
				{
					return -1;
				}
				if (this.offset == num)
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x060009BE RID: 2494 RVA: 0x00026768 File Offset: 0x00024968
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append("[id=");
				stringBuilder.Append(this.id);
				stringBuilder.Append(", offset=");
				stringBuilder.Append(this.offset);
				stringBuilder.Append(", Length=");
				stringBuilder.Append(this.Length);
				stringBuilder.Append(']');
				return stringBuilder.ToString();
			}

			// Token: 0x040006F8 RID: 1784
			public int id;

			// Token: 0x040006F9 RID: 1785
			public int offset;

			// Token: 0x040006FA RID: 1786
			public int Length;
		}
	}
}
