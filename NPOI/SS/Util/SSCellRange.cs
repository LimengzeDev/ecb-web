using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x02000570 RID: 1392
	public class SSCellRange<K> : ICellRange<K>, IEnumerable<K>, IEnumerable where K : ICell
	{
		// Token: 0x06002E9A RID: 11930 RVA: 0x000950DA File Offset: 0x000932DA
		private SSCellRange(int firstRow, int firstColumn, int height, int width, K[] flattenedArray)
		{
			this._firstRow = firstRow;
			this._firstColumn = firstColumn;
			this._height = height;
			this._width = width;
			this._flattenedArray = flattenedArray;
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x00095108 File Offset: 0x00093308
		public static SSCellRange<K> Create(int firstRow, int firstColumn, int height, int width, List<K> flattenedList, Type cellClass)
		{
			int count = flattenedList.Count;
			if (height * width != count)
			{
				throw new ArgumentException("Array size mismatch.");
			}
			K[] flattenedArray = (K[])Array.CreateInstance(cellClass, count);
			flattenedArray = flattenedList.ToArray();
			return new SSCellRange<K>(firstRow, firstColumn, height, width, flattenedArray);
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x00095150 File Offset: 0x00093350
		public K GetCell(int relativeRowIndex, int relativeColumnIndex)
		{
			if (relativeRowIndex < 0 || relativeRowIndex >= this._height)
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"Specified row ",
					relativeRowIndex,
					" is outside the allowable range (0..",
					this._height - 1,
					")."
				}));
			}
			if (relativeColumnIndex < 0 || relativeColumnIndex >= this._width)
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"Specified colummn ",
					relativeColumnIndex,
					" is outside the allowable range (0..",
					this._width - 1,
					")."
				}));
			}
			int num = this._width * relativeRowIndex + relativeColumnIndex;
			return this._flattenedArray[num];
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002E9D RID: 11933 RVA: 0x00095216 File Offset: 0x00093416
		public K TopLeftCell
		{
			get
			{
				return this._flattenedArray[0];
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06002E9E RID: 11934 RVA: 0x00095224 File Offset: 0x00093424
		public K[] FlattenedCells
		{
			get
			{
				return (K[])this._flattenedArray.Clone();
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x00095238 File Offset: 0x00093438
		public K[][] Cells
		{
			get
			{
				Type type = this._flattenedArray.GetType();
				K[][] result = (K[][])Array.CreateInstance(type, this._height);
				type = type.GetElementType();
				for (int i = this._height - 1; i >= 0; i--)
				{
					K[] destinationArray = (K[])Array.CreateInstance(type, this._width);
					int sourceIndex = this._width * i;
					Array.Copy(this._flattenedArray, sourceIndex, destinationArray, 0, this._width);
				}
				return result;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x000952AF File Offset: 0x000934AF
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x000952B7 File Offset: 0x000934B7
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x000952BF File Offset: 0x000934BF
		public int Size
		{
			get
			{
				return this._height * this._width;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000952D0 File Offset: 0x000934D0
		public string ReferenceText
		{
			get
			{
				CellRangeAddress cellRangeAddress = new CellRangeAddress(this._firstRow, this._firstRow + this._height - 1, this._firstColumn, this._firstColumn + this._width - 1);
				return cellRangeAddress.FormatAsString();
			}
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x00095313 File Offset: 0x00093513
		public IEnumerator<K> GetEnumerator()
		{
			return new SSCellRange<K>.ArrayIterator<K>(this._flattenedArray);
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x00095320 File Offset: 0x00093520
		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400176C RID: 5996
		private int _height;

		// Token: 0x0400176D RID: 5997
		private int _width;

		// Token: 0x0400176E RID: 5998
		private K[] _flattenedArray;

		// Token: 0x0400176F RID: 5999
		private int _firstRow;

		// Token: 0x04001770 RID: 6000
		private int _firstColumn;

		// Token: 0x02000571 RID: 1393
		internal class ArrayIterator<D> : IEnumerator<D>, IDisposable, IEnumerator
		{
			// Token: 0x06002EA6 RID: 11942 RVA: 0x00095327 File Offset: 0x00093527
			public ArrayIterator(D[] array)
			{
				this._array = array;
				this._index = 0;
			}

			// Token: 0x06002EA7 RID: 11943 RVA: 0x0009533D File Offset: 0x0009353D
			public bool MoveNext()
			{
				return this._index < this._array.Length;
			}

			// Token: 0x06002EA8 RID: 11944 RVA: 0x0009534F File Offset: 0x0009354F
			public void Remove()
			{
				throw new NotSupportedException("Cannot remove cells from this CellRange.");
			}

			// Token: 0x06002EA9 RID: 11945 RVA: 0x0009535B File Offset: 0x0009355B
			public void Reset()
			{
			}

			// Token: 0x17000CEC RID: 3308
			// (get) Token: 0x06002EAA RID: 11946 RVA: 0x00095360 File Offset: 0x00093560
			public D Current
			{
				get
				{
					if (this._index >= this._array.Length)
					{
						throw new ArgumentNullException(this._index.ToString(CultureInfo.CurrentCulture));
					}
					return this._array[this._index++];
				}
			}

			// Token: 0x06002EAB RID: 11947 RVA: 0x000953AF File Offset: 0x000935AF
			public void Dispose()
			{
			}

			// Token: 0x17000CED RID: 3309
			// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000953B1 File Offset: 0x000935B1
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04001771 RID: 6001
			private D[] _array;

			// Token: 0x04001772 RID: 6002
			private int _index;
		}
	}
}
