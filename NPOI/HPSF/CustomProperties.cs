using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200013F RID: 319
	public class CustomProperties : Hashtable
	{
		// Token: 0x060008CF RID: 2255 RVA: 0x00023E54 File Offset: 0x00022054
		public CustomProperty Put(string name, CustomProperty cp)
		{
			if (string.IsNullOrEmpty(name))
			{
				this.isPure = false;
				return null;
			}
			if (name == null)
			{
				throw new ArgumentException("The name of a custom property must be a String, but it is a " + name.GetType().Name);
			}
			if (!name.Equals(cp.Name))
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Parameter \"name\" (",
					name,
					") and custom property's name (",
					cp.Name,
					") do not match."
				}));
			}
			long id = cp.ID;
			object obj = this.dictionaryNameToID[name];
			if (obj != null)
			{
				this.dictionaryIDToName.Remove(obj);
			}
			this.dictionaryNameToID[name] = id;
			this.dictionaryIDToName[id] = name;
			if (obj != null)
			{
				base.Remove(obj);
			}
			base[id] = cp;
			return cp;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00023F35 File Offset: 0x00022135
		public ICollection KeySet()
		{
			return this.dictionaryNameToID.Keys;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00023F42 File Offset: 0x00022142
		public ICollection NameSet()
		{
			return this.dictionaryNameToID.Keys;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00023F4F File Offset: 0x0002214F
		public ICollection IdSet()
		{
			return this.dictionaryNameToID.Keys;
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00023F5C File Offset: 0x0002215C
		private object Put(CustomProperty customProperty)
		{
			string name = customProperty.Name;
			object obj = this.dictionaryNameToID[name];
			if (obj != null)
			{
				customProperty.ID = (long)obj;
			}
			else
			{
				long num = 1L;
				foreach (object obj2 in this.dictionaryIDToName.Keys)
				{
					long num2 = (long)obj2;
					if (num2 > num)
					{
						num = num2;
					}
				}
				customProperty.ID = num + 1L;
			}
			return this.Put(name, customProperty);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00023FD4 File Offset: 0x000221D4
		public object Remove(string name)
		{
			if (this.dictionaryNameToID[name] == null)
			{
				return null;
			}
			long num = (long)this.dictionaryNameToID[name];
			this.dictionaryIDToName.Remove(num);
			this.dictionaryNameToID.Remove(name);
			CustomProperty result = (CustomProperty)this[num];
			this.Remove(num);
			return result;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00024040 File Offset: 0x00022240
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

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002407C File Offset: 0x0002227C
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x000240BC File Offset: 0x000222BC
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

		// Token: 0x060008D8 RID: 2264 RVA: 0x000240FC File Offset: 0x000222FC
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

		// Token: 0x060008D9 RID: 2265 RVA: 0x0002413C File Offset: 0x0002233C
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

		// Token: 0x060008DA RID: 2266 RVA: 0x0002417C File Offset: 0x0002237C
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

		// Token: 0x17000297 RID: 663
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
						int num = this.Codepage;
						if (num < 0)
						{
							num = 1200;
						}
						byte[] bytes = Encoding.GetEncoding(num).GetBytes(s);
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
				long num2 = (long)obj;
				CustomProperty customProperty = (CustomProperty)base[num2];
				if (customProperty == null)
				{
					return null;
				}
				return customProperty.Value;
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00024288 File Offset: 0x00022488
		public override bool ContainsKey(object key)
		{
			if (key is long)
			{
				return base.ContainsKey((long)key);
			}
			return key is string && base.ContainsKey((long)this.dictionaryNameToID[key]);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x000242D8 File Offset: 0x000224D8
		public override bool ContainsValue(object value)
		{
			if (value is CustomProperty)
			{
				return base.ContainsValue(value);
			}
			foreach (object obj in base.Values)
			{
				if ((obj as CustomProperty).Value == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0002434C File Offset: 0x0002254C
		public IDictionary Dictionary
		{
			get
			{
				return this.dictionaryIDToName;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00024354 File Offset: 0x00022554
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x000243A0 File Offset: 0x000225A0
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x000243DC File Offset: 0x000225DC
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x000243E4 File Offset: 0x000225E4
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

		// Token: 0x040006DB RID: 1755
		private Hashtable dictionaryIDToName = new Hashtable();

		// Token: 0x040006DC RID: 1756
		private Hashtable dictionaryNameToID = new Hashtable();

		// Token: 0x040006DD RID: 1757
		private bool isPure = true;
	}
}
