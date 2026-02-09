using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x020003B2 RID: 946
	public class CustomProperties : Hashtable
	{
		// Token: 0x0600224E RID: 8782 RVA: 0x00064328 File Offset: 0x00062528
		public object Put(object name, object customProperty)
		{
			CustomProperty customProperty2 = (CustomProperty)customProperty;
			if (name == null || (string)name == "")
			{
				this.isPure = false;
				return null;
			}
			if (!(name is string))
			{
				throw new ArgumentException("The name of a custom property must be a String, but it is a " + name.GetType().Name);
			}
			if (!name.Equals(customProperty2.Name))
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Parameter \"name\" (",
					name,
					") and custom property's name (",
					customProperty2.Name,
					") do not match."
				}));
			}
			long id = customProperty2.ID;
			object obj = this.dictionaryNameToID[name];
			if (obj != null)
			{
				this.dictionaryIDToName.Remove(obj);
			}
			this.dictionaryNameToID[name] = id;
			this.dictionaryIDToName[id] = name;
			if (obj != null)
			{
				object obj2 = base[obj];
				base.Remove(obj);
			}
			base[id] = customProperty2;
			return customProperty2;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0006442C File Offset: 0x0006262C
		private object Put(CustomProperty customProperty)
		{
			string name = customProperty.Name;
			if (this.dictionaryNameToID.Contains(name))
			{
				long id = (long)this.dictionaryNameToID[name];
				customProperty.ID = id;
			}
			else
			{
				long num = 1L;
				foreach (object obj in this.dictionaryIDToName.Keys)
				{
					long num2 = (long)obj;
					if (num2 > num)
					{
						num = num2;
					}
				}
				customProperty.ID = num + 1L;
			}
			return this.Put(name, customProperty);
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000644B0 File Offset: 0x000626B0
		public CustomProperty Remove(string name)
		{
			if (this.dictionaryNameToID[name] == null)
			{
				throw new ArgumentException();
			}
			long num = (long)this.dictionaryNameToID[name];
			this.dictionaryIDToName.Remove(num);
			this.dictionaryNameToID.Remove(name);
			CustomProperty result = (CustomProperty)this[num];
			this.Remove(num);
			return result;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x00064520 File Offset: 0x00062720
		public object Put(string name, string value)
		{
			CustomProperty customProperty = new CustomProperty(new MutableProperty
			{
				ID = -1L,
				Type = 31L,
				Value = value
			}, name);
			return this.Put(customProperty);
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0006455C File Offset: 0x0006275C
		public object Put(string name, long value)
		{
			CustomProperty customProperty = new CustomProperty(new MutableProperty
			{
				ID = -1L,
				Type = 20L,
				Value = value
			}, name);
			return this.Put(customProperty);
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0006459C File Offset: 0x0006279C
		public object Put(string name, double value)
		{
			CustomProperty customProperty = new CustomProperty(new MutableProperty
			{
				ID = -1L,
				Type = 5L,
				Value = value
			}, name);
			return this.Put(customProperty);
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x000645DC File Offset: 0x000627DC
		public object Put(string name, int value)
		{
			CustomProperty customProperty = new CustomProperty(new MutableProperty
			{
				ID = -1L,
				Type = 3L,
				Value = value
			}, name);
			return this.Put(customProperty);
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x0006461C File Offset: 0x0006281C
		public object Put(string name, bool value)
		{
			CustomProperty customProperty = new CustomProperty(new MutableProperty
			{
				ID = -1L,
				Type = 11L,
				Value = value
			}, name);
			return this.Put(customProperty);
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0006465C File Offset: 0x0006285C
		public object Put(string name, DateTime value)
		{
			CustomProperty customProperty = new CustomProperty(new MutableProperty
			{
				ID = -1L,
				Type = 64L,
				Value = value
			}, name);
			return this.Put(customProperty);
		}

		// Token: 0x17000991 RID: 2449
		public object this[string name]
		{
			get
			{
				object obj = this.dictionaryNameToID[name];
				if (obj == null)
				{
					foreach (object obj2 in this.dictionaryNameToID)
					{
						string s = ((DictionaryEntry)obj2).Key as string;
						byte[] bytes = Encoding.UTF8.GetBytes(s);
						byte[] bytes2 = Encoding.UTF8.GetBytes(name);
						if (Arrays.Equals(bytes, bytes2))
						{
							IEnumerator enumerator;
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							obj = dictionaryEntry.Value;
						}
					}
					if (obj == null)
					{
						return null;
					}
				}
				long num = (long)obj;
				CustomProperty customProperty = (CustomProperty)base[num];
				if (customProperty == null)
				{
					return null;
				}
				return customProperty.Value;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06002258 RID: 8792 RVA: 0x0006474F File Offset: 0x0006294F
		public IDictionary Dictionary
		{
			get
			{
				return this.dictionaryIDToName;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x00064758 File Offset: 0x00062958
		// (set) Token: 0x0600225A RID: 8794 RVA: 0x000647A4 File Offset: 0x000629A4
		public int Codepage
		{
			get
			{
				int num = -1;
				IEnumerator enumerator = this.Values.GetEnumerator();
				while (num == -1 && enumerator.MoveNext())
				{
					CustomProperty customProperty = (CustomProperty)enumerator.Current;
					if (customProperty.ID == 1L)
					{
						num = (int)customProperty.Value;
					}
				}
				return num;
			}
			set
			{
				this.Put(new CustomProperty(new MutableProperty
				{
					ID = 1L,
					Type = 2L,
					Value = value
				}));
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x000647E0 File Offset: 0x000629E0
		// (set) Token: 0x0600225C RID: 8796 RVA: 0x000647E8 File Offset: 0x000629E8
		public bool IsPure
		{
			get
			{
				return this.isPure;
			}
			set
			{
				this.isPure = value;
			}
		}

		// Token: 0x0400102F RID: 4143
		private Hashtable dictionaryIDToName = new Hashtable();

		// Token: 0x04001030 RID: 4144
		private Hashtable dictionaryNameToID = new Hashtable();

		// Token: 0x04001031 RID: 4145
		private bool isPure = true;
	}
}
