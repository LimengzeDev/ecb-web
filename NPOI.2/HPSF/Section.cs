using System;
using System.Collections;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200027E RID: 638
	public class Section
	{
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x0003ED84 File Offset: 0x0003CF84
		public ClassID FormatID
		{
			get
			{
				return this.formatID;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x0003ED8C File Offset: 0x0003CF8C
		public long OffSet
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x0003ED94 File Offset: 0x0003CF94
		public virtual int Size
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001715 RID: 5909 RVA: 0x0003ED9C File Offset: 0x0003CF9C
		public virtual int PropertyCount
		{
			get
			{
				return this.properties.Length;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x0003EDA6 File Offset: 0x0003CFA6
		public virtual Property[] Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x0003EDAE File Offset: 0x0003CFAE
		protected Section()
		{
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0003EDB8 File Offset: 0x0003CFB8
		public Section(byte[] src, int offset)
		{
			this.formatID = new ClassID(src, offset);
			int num = offset + ClassID.LENGTH;
			this.offset = (long)((ulong)LittleEndian.GetUInt(src, num));
			num = (int)this.offset;
			this.size = (int)LittleEndian.GetUInt(src, num);
			num += 4;
			int @uint = (int)LittleEndian.GetUInt(src, num);
			num += 4;
			this.properties = new Property[@uint];
			int num2 = num;
			ArrayList arrayList = new ArrayList(@uint);
			for (int i = 0; i < this.properties.Length; i++)
			{
				Section.PropertyListEntry propertyListEntry = new Section.PropertyListEntry();
				propertyListEntry.id = (int)LittleEndian.GetUInt(src, num2);
				num2 += 4;
				propertyListEntry.offset = (int)LittleEndian.GetUInt(src, num2);
				num2 += 4;
				arrayList.Add(propertyListEntry);
			}
			arrayList.Sort();
			for (int j = 0; j < @uint - 1; j++)
			{
				Section.PropertyListEntry propertyListEntry2 = (Section.PropertyListEntry)arrayList[j];
				Section.PropertyListEntry propertyListEntry3 = (Section.PropertyListEntry)arrayList[j + 1];
				propertyListEntry2.Length = propertyListEntry3.offset - propertyListEntry2.offset;
			}
			if (@uint > 0)
			{
				Section.PropertyListEntry propertyListEntry = (Section.PropertyListEntry)arrayList[@uint - 1];
				propertyListEntry.Length = this.size - propertyListEntry.offset;
				if (propertyListEntry.Length <= 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("The property Set claims To have a size of ");
					stringBuilder.Append(this.size);
					stringBuilder.Append(" bytes. However, it exceeds ");
					stringBuilder.Append(propertyListEntry.offset);
					stringBuilder.Append(" bytes.");
					throw new IllegalPropertySetDataException(stringBuilder.ToString());
				}
			}
			int num3 = -1;
			IEnumerator enumerator = arrayList.GetEnumerator();
			while (num3 == -1 && enumerator.MoveNext())
			{
				Section.PropertyListEntry propertyListEntry = (Section.PropertyListEntry)enumerator.Current;
				if (propertyListEntry.id == 1)
				{
					int num4 = (int)(this.offset + (long)propertyListEntry.offset);
					long num5 = (long)((ulong)LittleEndian.GetUInt(src, num4));
					num4 += 4;
					if (num5 != 2L)
					{
						throw new HPSFRuntimeException("Value type of property ID 1 is not VT_I2 but " + num5 + ".");
					}
					num3 = (int)LittleEndian.GetUShort(src, num4);
				}
			}
			int num6 = 0;
			foreach (object obj in arrayList)
			{
				Section.PropertyListEntry propertyListEntry = (Section.PropertyListEntry)obj;
				Property property = new Property((long)propertyListEntry.id, src, this.offset + (long)propertyListEntry.offset, propertyListEntry.Length, num3);
				if (property.ID == 1L)
				{
					property = new Property(property.ID, property.Type, num3);
				}
				this.properties[num6++] = property;
			}
			this.dictionary = (IDictionary)this.GetProperty(0L);
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0003F06C File Offset: 0x0003D26C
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

		// Token: 0x0600171A RID: 5914 RVA: 0x0003F0BC File Offset: 0x0003D2BC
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

		// Token: 0x0600171B RID: 5915 RVA: 0x0003F10C File Offset: 0x0003D30C
		public virtual bool GetPropertyBooleanValue(int id)
		{
			object property = this.GetProperty((long)id);
			return property != null && (bool)this.GetProperty((long)id);
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x0003F134 File Offset: 0x0003D334
		public virtual bool WasNull
		{
			get
			{
				return this.wasNull;
			}
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0003F13C File Offset: 0x0003D33C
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
				text = SectionIDMap.UNDEFINED;
			}
			return text;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x0003F18C File Offset: 0x0003D38C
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

		// Token: 0x0600171F RID: 5919 RVA: 0x0003F2FC File Offset: 0x0003D4FC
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

		// Token: 0x06001720 RID: 5920 RVA: 0x0003F334 File Offset: 0x0003D534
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

		// Token: 0x06001721 RID: 5921 RVA: 0x0003F37C File Offset: 0x0003D57C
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

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x0003F462 File Offset: 0x0003D662
		// (set) Token: 0x06001723 RID: 5923 RVA: 0x0003F47D File Offset: 0x0003D67D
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

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x0003F488 File Offset: 0x0003D688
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

		// Token: 0x04000A1A RID: 2586
		protected IDictionary dictionary;

		// Token: 0x04000A1B RID: 2587
		protected ClassID formatID;

		// Token: 0x04000A1C RID: 2588
		protected long offset;

		// Token: 0x04000A1D RID: 2589
		protected int size;

		// Token: 0x04000A1E RID: 2590
		protected Property[] properties;

		// Token: 0x04000A1F RID: 2591
		private bool wasNull;

		// Token: 0x0200027F RID: 639
		private class PropertyListEntry : IComparable
		{
			// Token: 0x06001725 RID: 5925 RVA: 0x0003F4B0 File Offset: 0x0003D6B0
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

			// Token: 0x06001726 RID: 5926 RVA: 0x0003F4F4 File Offset: 0x0003D6F4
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

			// Token: 0x04000A20 RID: 2592
			public int id;

			// Token: 0x04000A21 RID: 2593
			public int offset;

			// Token: 0x04000A22 RID: 2594
			public int Length;
		}
	}
}
