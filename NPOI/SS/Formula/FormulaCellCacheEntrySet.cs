using System;

namespace NPOI.SS.Formula
{
	// Token: 0x02000401 RID: 1025
	internal class FormulaCellCacheEntrySet
	{
		// Token: 0x060027B7 RID: 10167 RVA: 0x0007FCE9 File Offset: 0x0007DEE9
		public FormulaCellCacheEntrySet()
		{
			this._arr = FormulaCellCacheEntry.EMPTY_ARRAY;
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x0007FCFC File Offset: 0x0007DEFC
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

		// Token: 0x060027B9 RID: 10169 RVA: 0x0007FD60 File Offset: 0x0007DF60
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

		// Token: 0x060027BA RID: 10170 RVA: 0x0007FDE4 File Offset: 0x0007DFE4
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

		// Token: 0x060027BB RID: 10171 RVA: 0x0007FE4C File Offset: 0x0007E04C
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

		// Token: 0x0400131A RID: 4890
		private int _size;

		// Token: 0x0400131B RID: 4891
		private FormulaCellCacheEntry[] _arr;
	}
}
