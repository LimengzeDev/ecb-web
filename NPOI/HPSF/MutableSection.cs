using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000154 RID: 340
	public class MutableSection : Section
	{
		// Token: 0x060009C0 RID: 2496 RVA: 0x000267EF File Offset: 0x000249EF
		public MutableSection()
		{
			this.dirty = true;
			this.formatID = null;
			this.offset = -1L;
			this.preprops = new ArrayList();
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00026820 File Offset: 0x00024A20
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

		// Token: 0x060009C2 RID: 2498 RVA: 0x00026882 File Offset: 0x00024A82
		public void SetFormatID(ClassID formatID)
		{
			this.formatID = formatID;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002688C File Offset: 0x00024A8C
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

		// Token: 0x060009C4 RID: 2500 RVA: 0x000268B8 File Offset: 0x00024AB8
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

		// Token: 0x060009C5 RID: 2501 RVA: 0x000268FB File Offset: 0x00024AFB
		public void SetProperty(int id, string value)
		{
			this.SetProperty(id, 31L, value);
			this.dirty = true;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002690F File Offset: 0x00024B0F
		public void SetProperty(int id, int value)
		{
			this.SetProperty(id, 3L, value);
			this.dirty = true;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00026927 File Offset: 0x00024B27
		public void SetProperty(int id, long value)
		{
			this.SetProperty(id, 20L, value);
			this.dirty = true;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00026940 File Offset: 0x00024B40
		public void SetProperty(int id, bool value)
		{
			this.SetProperty(id, 11L, value);
			this.dirty = true;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002695C File Offset: 0x00024B5C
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

		// Token: 0x060009CA RID: 2506 RVA: 0x00026994 File Offset: 0x00024B94
		public void SetProperty(Property p)
		{
			long id = p.ID;
			this.RemoveProperty(id);
			this.preprops.Add(p);
			this.dirty = true;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000269C4 File Offset: 0x00024BC4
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

		// Token: 0x060009CC RID: 2508 RVA: 0x00026A14 File Offset: 0x00024C14
		protected void SetPropertyBooleanValue(int id, bool value)
		{
			this.SetProperty(id, 11L, value);
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00026A28 File Offset: 0x00024C28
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

		// Token: 0x060009CE RID: 2510 RVA: 0x00026A6C File Offset: 0x00024C6C
		private int CalcSize()
		{
			int result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				this.Write(memoryStream);
				this.sectionBytes = Util.Pad4(memoryStream.ToArray());
				result = this.sectionBytes.Length;
			}
			return result;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00026AC0 File Offset: 0x00024CC0
		public int Write(Stream out1)
		{
			if (!this.dirty && this.sectionBytes != null)
			{
				out1.Write(this.sectionBytes, 0, this.sectionBytes.Length);
				return this.sectionBytes.Length;
			}
			int result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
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
					memoryStream.Flush();
					memoryStream2.Flush();
					byte[] array = memoryStream2.ToArray();
					byte[] array2 = memoryStream.ToArray();
					TypeWriter.WriteToStream(out1, 8 + array.Length + array2.Length);
					TypeWriter.WriteToStream(out1, this.PropertyCount);
					out1.Write(array, 0, array.Length);
					out1.Write(array2, 0, array2.Length);
					int num3 = 8 + array.Length + array2.Length;
					result = num3;
				}
			}
			return result;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00026CAC File Offset: 0x00024EAC
		private static int WriteDictionary(Stream out1, IDictionary dictionary, int codepage)
		{
			int num = TypeWriter.WriteUIntToStream(out1, (uint)dictionary.Count);
			foreach (object value in dictionary.Keys)
			{
				long num2 = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
					for (int j = 0; j < bytes.Length; j++)
					{
						out1.WriteByte(bytes[j]);
						num++;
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00026E24 File Offset: 0x00025024
		public override int PropertyCount
		{
			get
			{
				return this.preprops.Count;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00026E31 File Offset: 0x00025031
		public override Property[] Properties
		{
			get
			{
				this.EnsureProperties();
				return this.properties;
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00026E3F File Offset: 0x0002503F
		public void EnsureProperties()
		{
			this.properties = (Property[])this.preprops.ToArray(typeof(Property));
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00026E61 File Offset: 0x00025061
		public override object GetProperty(long id)
		{
			this.EnsureProperties();
			return base.GetProperty(id);
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00026E70 File Offset: 0x00025070
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x00026E78 File Offset: 0x00025078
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

		// Token: 0x060009D7 RID: 2519 RVA: 0x00026F3C File Offset: 0x0002513C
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

		// Token: 0x060009D8 RID: 2520 RVA: 0x00026FE8 File Offset: 0x000251E8
		public void Clear()
		{
			foreach (Property property in this.Properties)
			{
				this.RemoveProperty(property.ID);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0002701A File Offset: 0x0002521A
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x00027022 File Offset: 0x00025222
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

		// Token: 0x040006FB RID: 1787
		private bool dirty = true;

		// Token: 0x040006FC RID: 1788
		private ArrayList preprops;

		// Token: 0x040006FD RID: 1789
		private byte[] sectionBytes;

		// Token: 0x02000155 RID: 341
		private class PropertyComparer : IComparer
		{
			// Token: 0x060009DB RID: 2523 RVA: 0x00027034 File Offset: 0x00025234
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
