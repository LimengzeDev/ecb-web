using System;

namespace NPOI.SS.Formula
{
	// Token: 0x0200000C RID: 12
	internal class FormulaCellCacheEntrySet
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002A28 File Offset: 0x00000C28
		public FormulaCellCacheEntrySet()
		{
			this._arr = FormulaCellCacheEntry.EMPTY_ARRAY;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002A3C File Offset: 0x00000C3C
		public FormulaCellCacheEntry[] ToArray()
		{
			int size = this._size;
			if (size < 1)
			{
				return FormulaCellCacheEntry.EMPTY_ARRAY;
			}
			FormulaCellCacheEntry[] array = new FormulaCellCacheEntry[size];
			int num = 0;
			for (int i = 0; i < this._arr.Length; i++)
			{
				FormulaCellCacheEntry formulaCellCacheEntry = this._arr[i];
				if (formulaCellCacheEntry != null)
				{
					array[num++] = formulaCellCacheEntry;
				}
			}
			if (num != size)
			{
				throw new InvalidOperationException("size mismatch");
			}
			return array;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002AA0 File Offset: 0x00000CA0
		public void Add(CellCacheEntry cce)
		{
			if (this._size * 3 >= this._arr.Length * 2)
			{
				FormulaCellCacheEntry[] arr = this._arr;
				FormulaCellCacheEntry[] arr2 = new FormulaCellCacheEntry[4 + this._arr.Length * 3 / 2];
				for (int i = 0; i < arr.Length; i++)
				{
					FormulaCellCacheEntry formulaCellCacheEntry = this._arr[i];
					if (formulaCellCacheEntry != null)
					{
						FormulaCellCacheEntrySet.AddInternal(arr2, formulaCellCacheEntry);
					}
				}
				this._arr = arr2;
			}
			if (FormulaCellCacheEntrySet.AddInternal(this._arr, cce))
			{
				this._size++;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002B24 File Offset: 0x00000D24
		private static bool AddInternal(CellCacheEntry[] arr, CellCacheEntry cce)
		{
			int num = cce.GetHashCode() % arr.Length;
			for (int i = num; i < arr.Length; i++)
			{
				CellCacheEntry cellCacheEntry = arr[i];
				if (cellCacheEntry == cce)
				{
					return false;
				}
				if (cellCacheEntry == null)
				{
					arr[i] = cce;
					return true;
				}
			}
			for (int j = 0; j < num; j++)
			{
				CellCacheEntry cellCacheEntry2 = arr[j];
				if (cellCacheEntry2 == cce)
				{
					return false;
				}
				if (cellCacheEntry2 == null)
				{
					arr[j] = cce;
					return true;
				}
			}
			throw new InvalidOperationException("No empty space found");
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002B8C File Offset: 0x00000D8C
		public bool Remove(CellCacheEntry cce)
		{
			FormulaCellCacheEntry[] arr = this._arr;
			if (this._size * 3 < this._arr.Length && this._arr.Length > 8)
			{
				bool result = false;
				FormulaCellCacheEntry[] arr2 = this._arr;
				FormulaCellCacheEntry[] arr3 = new FormulaCellCacheEntry[this._arr.Length / 2];
				for (int i = 0; i < arr2.Length; i++)
				{
					FormulaCellCacheEntry formulaCellCacheEntry = this._arr[i];
					if (formulaCellCacheEntry != null)
					{
						if (formulaCellCacheEntry == cce)
						{
							result = true;
							this._size--;
						}
						else
						{
							FormulaCellCacheEntrySet.AddInternal(arr3, formulaCellCacheEntry);
						}
					}
				}
				this._arr = arr3;
				return result;
			}
			int num = cce.GetHashCode() % arr.Length;
			for (int j = num; j < arr.Length; j++)
			{
				FormulaCellCacheEntry formulaCellCacheEntry2 = arr[j];
				if (formulaCellCacheEntry2 == cce)
				{
					arr[j] = null;
					this._size--;
					return true;
				}
			}
			for (int k = 0; k < num; k++)
			{
				FormulaCellCacheEntry formulaCellCacheEntry3 = arr[k];
				if (formulaCellCacheEntry3 == cce)
				{
					arr[k] = null;
					this._size--;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400005F RID: 95
		private int _size;

		// Token: 0x04000060 RID: 96
		private FormulaCellCacheEntry[] _arr;
	}
}
