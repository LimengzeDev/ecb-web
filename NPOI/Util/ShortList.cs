using System;

namespace NPOI.Util
{
	// Token: 0x02000598 RID: 1432
	public class ShortList
	{
		// Token: 0x060030D9 RID: 12505 RVA: 0x0009E66F File Offset: 0x0009C86F
		public ShortList() : this(ShortList._default_size)
		{
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x0009E67C File Offset: 0x0009C87C
		public ShortList(ShortList list) : this(list._array.Length)
		{
			Array.Copy(list._array, 0, this._array, 0, this._array.Length);
			this._limit = list._limit;
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x0009E6B3 File Offset: 0x0009C8B3
		public ShortList(int InitialCapacity)
		{
			this._array = new short[InitialCapacity];
			this._limit = 0;
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x0009E6D0 File Offset: 0x0009C8D0
		public void Add(int index, short value)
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
				this.GrowArray(this._limit * 2);
			}
			Array.Copy(this._array, index, this._array, index + 1, this._limit - index);
			this._array[index] = value;
			this._limit++;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x0009E750 File Offset: 0x0009C950
		public bool Add(short value)
		{
			if (this._limit == this._array.Length)
			{
				this.GrowArray(this._limit * 2);
			}
			this._array[this._limit++] = value;
			return true;
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x0009E798 File Offset: 0x0009C998
		public bool AddAll(ShortList c)
		{
			if (c._limit != 0)
			{
				if (this._limit + c._limit > this._array.Length)
				{
					this.GrowArray(this._limit + c._limit);
				}
				Array.Copy(c._array, 0, this._array, this._limit, c._limit);
				this._limit += c._limit;
			}
			return true;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x0009E80C File Offset: 0x0009CA0C
		public bool AddAll(int index, ShortList c)
		{
			if (index > this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			if (c._limit != 0)
			{
				if (this._limit + c._limit > this._array.Length)
				{
					this.GrowArray(this._limit + c._limit);
				}
				Array.Copy(this._array, index, this._array, index + c._limit, this._limit - index);
				Array.Copy(c._array, 0, this._array, index, c._limit);
				this._limit += c._limit;
			}
			return true;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x0009E8A9 File Offset: 0x0009CAA9
		public void Clear()
		{
			this._limit = 0;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x0009E8B4 File Offset: 0x0009CAB4
		public bool Contains(short o)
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

		// Token: 0x060030E2 RID: 12514 RVA: 0x0009E8E8 File Offset: 0x0009CAE8
		public bool ContainsAll(ShortList c)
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

		// Token: 0x060030E3 RID: 12515 RVA: 0x0009E924 File Offset: 0x0009CB24
		public override bool Equals(object o)
		{
			bool flag = this == o;
			if (!flag && o != null && o.GetType() == base.GetType())
			{
				ShortList shortList = (ShortList)o;
				if (shortList._limit == this._limit)
				{
					flag = true;
					int num = 0;
					while (flag && num < this._limit)
					{
						flag = (this._array[num] == shortList._array[num]);
						num++;
					}
				}
			}
			return flag;
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x0009E98E File Offset: 0x0009CB8E
		public short Get(int index)
		{
			if (index >= this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			return this._array[index];
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x0009E9A8 File Offset: 0x0009CBA8
		public override int GetHashCode()
		{
			int num = 0;
			for (int i = 0; i < this._limit; i++)
			{
				num = 31 * num + (int)this._array[i];
			}
			return num;
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x0009E9D8 File Offset: 0x0009CBD8
		public int IndexOf(short o)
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

		// Token: 0x060030E7 RID: 12519 RVA: 0x0009EA0D File Offset: 0x0009CC0D
		public bool IsEmpty()
		{
			return this._limit == 0;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x0009EA18 File Offset: 0x0009CC18
		public int LastIndexOf(short o)
		{
			int num = this._limit - 1;
			while (num >= 0 && o != this._array[num])
			{
				num--;
			}
			return num;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x0009EA44 File Offset: 0x0009CC44
		public short Remove(int index)
		{
			if (index >= this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			short result = this._array[index];
			Array.Copy(this._array, index + 1, this._array, index, this._limit - index);
			this._limit--;
			return result;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x0009EA98 File Offset: 0x0009CC98
		public bool RemoveValue(short o)
		{
			bool flag = false;
			int num = 0;
			while (!flag && num < this._limit)
			{
				if (o == this._array[num])
				{
					Array.Copy(this._array, num + 1, this._array, num, this._limit - num);
					this._limit--;
					flag = true;
				}
				num++;
			}
			return flag;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x0009EAF4 File Offset: 0x0009CCF4
		public bool RemoveAll(ShortList c)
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

		// Token: 0x060030EC RID: 12524 RVA: 0x0009EB28 File Offset: 0x0009CD28
		public bool RetainAll(ShortList c)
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

		// Token: 0x060030ED RID: 12525 RVA: 0x0009EB68 File Offset: 0x0009CD68
		public short Set(int index, short element)
		{
			if (index >= this._limit)
			{
				throw new IndexOutOfRangeException();
			}
			short result = this._array[index];
			this._array[index] = element;
			return result;
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x0009EB97 File Offset: 0x0009CD97
		public int Size()
		{
			return this._limit;
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x0009EB9F File Offset: 0x0009CD9F
		public int Count
		{
			get
			{
				return this._limit;
			}
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x0009EBA8 File Offset: 0x0009CDA8
		public short[] ToArray()
		{
			short[] array = new short[this._limit];
			Array.Copy(this._array, 0, array, 0, this._limit);
			return array;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x0009EBD8 File Offset: 0x0009CDD8
		public short[] ToArray(short[] a)
		{
			short[] result;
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

		// Token: 0x060030F2 RID: 12530 RVA: 0x0009EC10 File Offset: 0x0009CE10
		private void GrowArray(int new_size)
		{
			int num = (new_size == this._array.Length) ? (new_size + 1) : new_size;
			short[] array = new short[num];
			Array.Copy(this._array, 0, array, 0, this._limit);
			this._array = array;
		}

		// Token: 0x0400180B RID: 6155
		private short[] _array;

		// Token: 0x0400180C RID: 6156
		private int _limit;

		// Token: 0x0400180D RID: 6157
		private static int _default_size = 128;
	}
}
