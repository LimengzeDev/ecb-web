using System;

namespace NPOI.Util
{
	// Token: 0x02000583 RID: 1411
	public class IntList
	{
		// Token: 0x06002FD3 RID: 12243 RVA: 0x0009BD35 File Offset: 0x00099F35
		public IntList() : this(IntList._default_size)
		{
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x0009BD42 File Offset: 0x00099F42
		public IntList(int InitialCapacity) : this(InitialCapacity, 0)
		{
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x0009BD4C File Offset: 0x00099F4C
		public IntList(IntList list) : this(list._array.Length)
		{
			Array.Copy(list._array, 0, this._array, 0, this._array.Length);
			this._limit = list._limit;
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x0009BD83 File Offset: 0x00099F83
		public IntList(int initialCapacity, int fillvalue)
		{
			this._array = new int[initialCapacity];
			if (this.fillval != 0)
			{
				this.fillval = fillvalue;
				this.FillArray(this.fillval, this._array, 0);
			}
			this._limit = 0;
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x0009BDC0 File Offset: 0x00099FC0
		private void FillArray(int val, int[] array, int index)
		{
			for (int i = index; i < array.Length; i++)
			{
				array[i] = val;
			}
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x0009BDE0 File Offset: 0x00099FE0
		public void Add(int index, int value)
		{
			if (index > this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			if (index == this._limit)
			{
				this.Add(value);
				return;
			}
			if (this._limit == this._array.Length)
			{
				this.growArray(this._limit * 2);
			}
			Array.Copy(this._array, index, this._array, index + 1, this._limit - index);
			this._array[index] = value;
			this._limit++;
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x0009BE60 File Offset: 0x0009A060
		public bool Add(int value)
		{
			if (this._limit == this._array.Length)
			{
				this.growArray(this._limit * 2);
			}
			this._array[this._limit++] = value;
			return true;
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x0009BEA8 File Offset: 0x0009A0A8
		public bool AddAll(IntList c)
		{
			if (c._limit != 0)
			{
				if (this._limit + c._limit > this._array.Length)
				{
					this.growArray(this._limit + c._limit);
				}
				Array.Copy(c._array, 0, this._array, this._limit, c._limit);
				this._limit += c._limit;
			}
			return true;
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x0009BF1C File Offset: 0x0009A11C
		public bool AddAll(int index, IntList c)
		{
			if (index > this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			if (c._limit != 0)
			{
				if (this._limit + c._limit > this._array.Length)
				{
					this.growArray(this._limit + c._limit);
				}
				Array.Copy(this._array, index, this._array, index + c._limit, this._limit - index);
				Array.Copy(c._array, 0, this._array, index, c._limit);
				this._limit += c._limit;
			}
			return true;
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x0009BFB9 File Offset: 0x0009A1B9
		public void Clear()
		{
			this._limit = 0;
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x0009BFC4 File Offset: 0x0009A1C4
		public bool Contains(int o)
		{
			bool flag = false;
			int num = 0;
			while (!flag && num < this._limit)
			{
				if (this._array[num] == o)
				{
					flag = true;
				}
				num++;
			}
			return flag;
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x0009BFF8 File Offset: 0x0009A1F8
		public bool ContainsAll(IntList c)
		{
			bool flag = true;
			if (this != c)
			{
				int num = 0;
				while (flag && num < c._limit)
				{
					if (!this.Contains(c._array[num]))
					{
						flag = false;
					}
					num++;
				}
			}
			return flag;
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x0009C034 File Offset: 0x0009A234
		public override bool Equals(object o)
		{
			bool flag = this == o;
			if (!flag && o != null && o.GetType() == base.GetType())
			{
				IntList intList = (IntList)o;
				if (intList._limit == this._limit)
				{
					flag = true;
					int num = 0;
					while (flag && num < this._limit)
					{
						flag = (this._array[num] == intList._array[num]);
						num++;
					}
				}
			}
			return flag;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x0009C09E File Offset: 0x0009A29E
		public int Get(int index)
		{
			if (index >= this._limit)
			{
				throw new IndexOutOfRangeException(index + " not accessible in a list of length " + this._limit);
			}
			return this._array[index];
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x0009C0D4 File Offset: 0x0009A2D4
		public override int GetHashCode()
		{
			int num = 0;
			for (int i = 0; i < this._limit; i++)
			{
				num = 31 * num + this._array[i];
			}
			return num;
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x0009C104 File Offset: 0x0009A304
		public int IndexOf(int o)
		{
			int num = 0;
			while (num < this._limit && o != this._array[num])
			{
				num++;
			}
			if (num == this._limit)
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x0009C139 File Offset: 0x0009A339
		public bool IsEmpty()
		{
			return this._limit == 0;
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x0009C144 File Offset: 0x0009A344
		public int LastIndexOf(int o)
		{
			int num = this._limit - 1;
			while (num >= 0 && o != this._array[num])
			{
				num--;
			}
			return num;
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x0009C170 File Offset: 0x0009A370
		public int Remove(int index)
		{
			if (index >= this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			int result = this._array[index];
			Array.Copy(this._array, index + 1, this._array, index, this._limit - index);
			this._limit--;
			return result;
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x0009C1C4 File Offset: 0x0009A3C4
		public bool RemoveValue(int o)
		{
			bool flag = false;
			int num = 0;
			while (!flag && num < this._limit)
			{
				if (o == this._array[num])
				{
					if (num + 1 < this._limit)
					{
						Array.Copy(this._array, num + 1, this._array, num, this._limit - num);
					}
					this._limit--;
					flag = true;
				}
				num++;
			}
			return flag;
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x0009C22C File Offset: 0x0009A42C
		public bool RemoveAll(IntList c)
		{
			bool result = false;
			for (int i = 0; i < c._limit; i++)
			{
				if (this.RemoveValue(c._array[i]))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x0009C260 File Offset: 0x0009A460
		public bool RetainAll(IntList c)
		{
			bool result = false;
			int i = 0;
			while (i < this._limit)
			{
				if (!c.Contains(this._array[i]))
				{
					this.Remove(i);
					result = true;
				}
				else
				{
					i++;
				}
			}
			return result;
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x0009C2A0 File Offset: 0x0009A4A0
		public int Set(int index, int element)
		{
			if (index >= this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			int result = this._array[index];
			this._array[index] = element;
			return result;
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x0009C2CF File Offset: 0x0009A4CF
		public int Size()
		{
			return this._limit;
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x0009C2D7 File Offset: 0x0009A4D7
		public int Count
		{
			get
			{
				return this._limit;
			}
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x0009C2E0 File Offset: 0x0009A4E0
		public int[] ToArray()
		{
			int[] array = new int[this._limit];
			Array.Copy(this._array, 0, array, 0, this._limit);
			return array;
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x0009C310 File Offset: 0x0009A510
		public int[] ToArray(int[] a)
		{
			int[] result;
			if (a.Length == this._limit)
			{
				Array.Copy(this._array, 0, a, 0, this._limit);
				result = a;
			}
			else
			{
				result = this.ToArray();
			}
			return result;
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x0009C348 File Offset: 0x0009A548
		private void growArray(int new_size)
		{
			int num = (new_size == this._array.Length) ? (new_size + 1) : new_size;
			int[] array = new int[num];
			if (this.fillval != 0)
			{
				this.FillArray(this.fillval, array, this._array.Length);
			}
			Array.Copy(this._array, 0, array, 0, this._limit);
			this._array = array;
		}

		// Token: 0x040017DE RID: 6110
		private int[] _array;

		// Token: 0x040017DF RID: 6111
		private int _limit;

		// Token: 0x040017E0 RID: 6112
		private int fillval;

		// Token: 0x040017E1 RID: 6113
		private static int _default_size = 128;
	}
}
