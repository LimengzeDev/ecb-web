using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000280 RID: 640
	public class MutableSection : Section
	{
		// Token: 0x06001728 RID: 5928 RVA: 0x0003F57B File Offset: 0x0003D77B
		public MutableSection()
		{
			this.dirty = true;
			this.formatID = null;
			this.offset = -1L;
			this.preprops = new ArrayList();
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x0003F5AC File Offset: 0x0003D7AC
		public MutableSection(Section s)
		{
			this.SetFormatID(s.FormatID);
			Property[] properties = s.Properties;
			MutableProperty[] array = new MutableProperty[properties.Length];
			for (int i = 0; i < properties.Length; i++)
			{
				array[i] = new MutableProperty(properties[i]);
			}
			this.SetProperties(array);
			this.Dictionary = s.Dictionary;
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x0003F60E File Offset: 0x0003D80E
		public void SetFormatID(ClassID formatID)
		{
			this.formatID = formatID;
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x0003F618 File Offset: 0x0003D818
		public void SetFormatID(byte[] formatID)
		{
			ClassID classID = base.FormatID;
			if (classID == null)
			{
				classID = new ClassID();
				this.SetFormatID(classID);
			}
			classID.Bytes = formatID;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x0003F644 File Offset: 0x0003D844
		public void SetProperties(Property[] properties)
		{
			this.properties = properties;
			this.preprops = new ArrayList();
			for (int i = 0; i < properties.Length; i++)
			{
				this.preprops.Add(properties[i]);
			}
			this.dirty = true;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x0003F687 File Offset: 0x0003D887
		public void SetProperty(int id, string value)
		{
			this.SetProperty(id, 31L, value);
			this.dirty = true;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x0003F69B File Offset: 0x0003D89B
		public void SetProperty(int id, int value)
		{
			this.SetProperty(id, 3L, value);
			this.dirty = true;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x0003F6B3 File Offset: 0x0003D8B3
		public void SetProperty(int id, long value)
		{
			this.SetProperty(id, 20L, value);
			this.dirty = true;
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x0003F6CC File Offset: 0x0003D8CC
		public void SetProperty(int id, bool value)
		{
			this.SetProperty(id, 11L, value);
			this.dirty = true;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x0003F6E8 File Offset: 0x0003D8E8
		public void SetProperty(int id, long variantType, object value)
		{
			this.SetProperty(new MutableProperty
			{
				ID = (long)id,
				Type = variantType,
				Value = value
			});
			this.dirty = true;
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0003F720 File Offset: 0x0003D920
		public void SetProperty(Property p)
		{
			long id = p.ID;
			this.RemoveProperty(id);
			this.preprops.Add(p);
			this.dirty = true;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x0003F750 File Offset: 0x0003D950
		public void RemoveProperty(long id)
		{
			IEnumerator enumerator = this.preprops.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (((Property)enumerator.Current).ID == id)
				{
					this.preprops.Remove(enumerator.Current);
					break;
				}
			}
			this.dirty = true;
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x0003F7A0 File Offset: 0x0003D9A0
		protected void SetPropertyBooleanValue(int id, bool value)
		{
			this.SetProperty(id, 11L, value);
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x0003F7B4 File Offset: 0x0003D9B4
		public override int Size
		{
			get
			{
				if (this.dirty)
				{
					try
					{
						this.size = this.CalcSize();
						this.dirty = false;
					}
					catch (Exception)
					{
						throw;
					}
				}
				return this.size;
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x0003F7F8 File Offset: 0x0003D9F8
		private int CalcSize()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Write(memoryStream);
			this.sectionBytes = Util.Pad4(memoryStream.ToArray());
			memoryStream.Close();
			return this.sectionBytes.Length;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x0003F834 File Offset: 0x0003DA34
		public int Write(Stream out1)
		{
			if (!this.dirty && this.sectionBytes != null)
			{
				out1.Write(this.sectionBytes, 0, this.sectionBytes.Length);
				return this.sectionBytes.Length;
			}
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			int num = 0;
			num += 8 + this.PropertyCount * 2 * 4;
			int num2 = -1;
			if (this.GetProperty(0L) != null)
			{
				object property = this.GetProperty(1L);
				if (property != null)
				{
					if (!(property is int))
					{
						throw new IllegalPropertySetDataException("The codepage property (ID = 1) must be an Integer object.");
					}
				}
				else
				{
					this.SetProperty(1, 2L, 1200);
				}
				num2 = this.Codepage;
			}
			this.preprops.Sort(new MutableSection.PropertyComparer());
			for (int i = 0; i < this.preprops.Count; i++)
			{
				MutableProperty mutableProperty = (MutableProperty)this.preprops[i];
				long id = mutableProperty.ID;
				TypeWriter.WriteUIntToStream(memoryStream2, (uint)mutableProperty.ID);
				TypeWriter.WriteUIntToStream(memoryStream2, (uint)num);
				if (id != 0L)
				{
					num += mutableProperty.Write(memoryStream, this.Codepage);
				}
				else
				{
					if (num2 == -1)
					{
						throw new IllegalPropertySetDataException("Codepage (property 1) is undefined.");
					}
					num += MutableSection.WriteDictionary(memoryStream, this.dictionary, num2);
				}
			}
			memoryStream.Close();
			memoryStream2.Close();
			byte[] array = memoryStream2.ToArray();
			byte[] array2 = memoryStream.ToArray();
			TypeWriter.WriteToStream(out1, 8 + array.Length + array2.Length);
			TypeWriter.WriteToStream(out1, this.PropertyCount);
			out1.Write(array, 0, array.Length);
			out1.Write(array2, 0, array2.Length);
			return 8 + array.Length + array2.Length;
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x0003F9D4 File Offset: 0x0003DBD4
		private static int WriteDictionary(Stream out1, IDictionary dictionary, int codepage)
		{
			int num = TypeWriter.WriteUIntToStream(out1, (uint)dictionary.Count);
			foreach (object value in dictionary.Keys)
			{
				long num2 = Convert.ToInt64(value);
				string text = (string)dictionary[num2];
				if (text == null)
				{
					text = (string)dictionary[(int)num2];
				}
				if (codepage == 1200)
				{
					int i = text.Length + 1;
					if (i % 2 == 1)
					{
						i++;
					}
					num += TypeWriter.WriteUIntToStream(out1, (uint)num2);
					num += TypeWriter.WriteUIntToStream(out1, (uint)i);
					byte[] bytes = Encoding.GetEncoding(codepage).GetBytes(text);
					for (int j = 0; j < bytes.Length; j += 2)
					{
						out1.WriteByte(bytes[j + 1]);
						out1.WriteByte(bytes[j]);
						num += 2;
					}
					for (i -= text.Length; i > 0; i--)
					{
						out1.WriteByte(0);
						out1.WriteByte(0);
						num += 2;
					}
				}
				else
				{
					num += TypeWriter.WriteUIntToStream(out1, (uint)num2);
					num += TypeWriter.WriteUIntToStream(out1, (uint)(text.Length + 1));
					try
					{
						byte[] bytes2 = Encoding.GetEncoding(codepage).GetBytes(text);
						for (int k = 0; k < bytes2.Length; k++)
						{
							out1.WriteByte(bytes2[k]);
							num++;
						}
					}
					catch (Exception reason)
					{
						throw new IllegalPropertySetDataException(reason);
					}
					out1.WriteByte(0);
					num++;
				}
			}
			return num;
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x0003FB54 File Offset: 0x0003DD54
		public override int PropertyCount
		{
			get
			{
				return this.preprops.Count;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x0003FB61 File Offset: 0x0003DD61
		public override Property[] Properties
		{
			get
			{
				this.EnsureProperties();
				return this.properties;
			}
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x0003FB6F File Offset: 0x0003DD6F
		public void EnsureProperties()
		{
			this.properties = (Property[])this.preprops.ToArray(typeof(Property));
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x0003FB91 File Offset: 0x0003DD91
		public override object GetProperty(long id)
		{
			this.EnsureProperties();
			return base.GetProperty(id);
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x0003FBA0 File Offset: 0x0003DDA0
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x0003FBA8 File Offset: 0x0003DDA8
		public override IDictionary Dictionary
		{
			get
			{
				return this.dictionary;
			}
			set
			{
				if (value != null)
				{
					IEnumerator enumerator = value.Keys.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (!(enumerator.Current is long) && !(enumerator.Current is int))
						{
							throw new IllegalPropertySetDataException(string.Concat(new object[]
							{
								"Dictionary keys must be of type long. but it's ",
								enumerator.Current,
								",",
								enumerator.Current.GetType().Name,
								" now"
							}));
						}
					}
					this.dictionary = value;
					this.SetProperty(0, -1L, value);
					if (this.GetProperty(1L) == null)
					{
						this.SetProperty(1, 2L, 1200);
						return;
					}
				}
				else
				{
					this.RemoveProperty(0L);
				}
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0003FC6C File Offset: 0x0003DE6C
		public void SetProperty(int id, object value)
		{
			if (value is string)
			{
				this.SetProperty(id, (string)value);
				return;
			}
			if (value is long)
			{
				this.SetProperty(id, (long)value);
				return;
			}
			if (value is int)
			{
				this.SetProperty(id, value);
				return;
			}
			if (value is short)
			{
				this.SetProperty(id, (int)((short)value));
				return;
			}
			if (value is bool)
			{
				this.SetProperty(id, (bool)value);
				return;
			}
			if (value is DateTime)
			{
				this.SetProperty(id, 64L, value);
				return;
			}
			throw new HPSFRuntimeException("HPSF does not support properties of type " + value.GetType().Name + ".");
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0003FD18 File Offset: 0x0003DF18
		public void Clear()
		{
			foreach (Property property in this.Properties)
			{
				this.RemoveProperty(property.ID);
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001741 RID: 5953 RVA: 0x0003FD4A File Offset: 0x0003DF4A
		// (set) Token: 0x06001742 RID: 5954 RVA: 0x0003FD52 File Offset: 0x0003DF52
		public new int Codepage
		{
			get
			{
				return base.Codepage;
			}
			set
			{
				this.SetProperty(1, 2L, value);
			}
		}

		// Token: 0x04000A23 RID: 2595
		private bool dirty = true;

		// Token: 0x04000A24 RID: 2596
		private ArrayList preprops;

		// Token: 0x04000A25 RID: 2597
		private byte[] sectionBytes;

		// Token: 0x02000281 RID: 641
		private class PropertyComparer : IComparer
		{
			// Token: 0x06001743 RID: 5955 RVA: 0x0003FD64 File Offset: 0x0003DF64
			int IComparer.Compare(object o1, object o2)
			{
				Property property = (Property)o1;
				Property property2 = (Property)o2;
				if (property.ID < property2.ID)
				{
					return -1;
				}
				if (property.ID == property2.ID)
				{
					return 0;
				}
				return 1;
			}
		}
	}
}
