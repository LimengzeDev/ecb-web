using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200011E RID: 286
	public class EscherArrayProperty : EscherComplexProperty, IEnumerable<byte[]>, IEnumerable
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0001A117 File Offset: 0x00018317
		public EscherArrayProperty(short id, byte[] complexData) : base(id, EscherArrayProperty.CheckComplexData(complexData))
		{
			this.emptyComplexPart = (complexData.Length == 0);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001A139 File Offset: 0x00018339
		public EscherArrayProperty(short propertyNumber, bool isBlipId, byte[] complexData) : base(propertyNumber, isBlipId, EscherArrayProperty.CheckComplexData(complexData))
		{
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0001A150 File Offset: 0x00018350
		private static byte[] CheckComplexData(byte[] complexData)
		{
			if (complexData == null || complexData.Length == 0)
			{
				complexData = new byte[6];
			}
			return complexData;
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0001A163 File Offset: 0x00018363
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x0001A17C File Offset: 0x0001837C
		public int NumberOfElementsInArray
		{
			get
			{
				if (this.emptyComplexPart)
				{
					return 0;
				}
				return LittleEndian.GetUShort(this._complexData, 0);
			}
			set
			{
				int num = value * EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements) + 6;
				if (num != this._complexData.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this._complexData, 0, array, 0, this._complexData.Length);
					this._complexData = array;
				}
				LittleEndian.PutShort(this._complexData, 0, (short)value);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0001A1D6 File Offset: 0x000183D6
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x0001A1E4 File Offset: 0x000183E4
		public int NumberOfElementsInMemory
		{
			get
			{
				return LittleEndian.GetUShort(this._complexData, 2);
			}
			set
			{
				int num = value * EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements) + 6;
				if (num != this._complexData.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this._complexData, 0, array, 0, num);
					this._complexData = array;
				}
				LittleEndian.PutShort(this._complexData, 2, (short)value);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0001A237 File Offset: 0x00018437
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x0001A248 File Offset: 0x00018448
		public short SizeOfElements
		{
			get
			{
				return LittleEndian.GetShort(this._complexData, 4);
			}
			set
			{
				LittleEndian.PutShort(this._complexData, 4, value);
				int num = this.NumberOfElementsInArray * EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements) + 6;
				if (num != this._complexData.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this._complexData, 0, array, 0, 6);
					this._complexData = array;
				}
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001A2A0 File Offset: 0x000184A0
		public byte[] GetElement(int index)
		{
			int actualSizeOfElements = EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements);
			byte[] array = new byte[actualSizeOfElements];
			Array.Copy(this._complexData, 6 + index * actualSizeOfElements, array, 0, array.Length);
			return array;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0001A2D8 File Offset: 0x000184D8
		public void SetElement(int index, byte[] element)
		{
			int actualSizeOfElements = EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements);
			Array.Copy(element, 0, this._complexData, 6 + index * actualSizeOfElements, actualSizeOfElements);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0001A304 File Offset: 0x00018504
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("    {EscherArrayProperty:" + newLine);
			stringBuilder.Append("     Num Elements: " + this.NumberOfElementsInArray + newLine);
			stringBuilder.Append("     Num Elements In Memory: " + this.NumberOfElementsInMemory + newLine);
			stringBuilder.Append("     Size of elements: " + this.SizeOfElements + newLine);
			for (int i = 0; i < this.NumberOfElementsInArray; i++)
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"     Element ",
					i,
					": ",
					HexDump.ToHex(this.GetElement(i)),
					newLine
				}));
			}
			stringBuilder.Append("}" + newLine);
			return string.Concat(new object[]
			{
				"propNum: ",
				this.PropertyNumber,
				", propName: ",
				EscherProperties.GetPropertyName(this.PropertyNumber),
				", complex: ",
				this.IsComplex,
				", blipId: ",
				this.IsBlipId,
				", data: ",
				newLine,
				stringBuilder.ToString()
			});
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0001A474 File Offset: 0x00018674
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(" id=\"0x").Append(HexDump.ToHex(this.Id)).Append("\" name=\"").Append(this.Name).Append("\" blipId=\"").Append(this.IsBlipId).Append("\">\n");
			for (int i = 0; i < this.NumberOfElementsInArray; i++)
			{
				stringBuilder.Append("\t").Append(tab).Append("<Element>").Append(HexDump.ToHex(this.GetElement(i))).Append("</Element>\n");
			}
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0001A574 File Offset: 0x00018774
		public int SetArrayData(byte[] data, int offset)
		{
			if (this.emptyComplexPart)
			{
				this._complexData = new byte[0];
			}
			else
			{
				short @short = LittleEndian.GetShort(data, offset);
				LittleEndian.GetShort(data, offset + 2);
				short short2 = LittleEndian.GetShort(data, offset + 4);
				int num = EscherArrayProperty.GetActualSizeOfElements(short2) * (int)@short;
				if (num == this._complexData.Length)
				{
					this._complexData = new byte[num + 6];
					this.sizeIncludesHeaderSize = false;
				}
				Array.Copy(data, offset, this._complexData, 0, this._complexData.Length);
			}
			return this._complexData.Length;
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0001A5FC File Offset: 0x000187FC
		public override int SerializeSimplePart(byte[] data, int pos)
		{
			LittleEndian.PutShort(data, pos, this.Id);
			int num = this._complexData.Length;
			if (!this.sizeIncludesHeaderSize)
			{
				num -= 6;
			}
			LittleEndian.PutInt(data, pos + 2, num);
			return 6;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001A636 File Offset: 0x00018836
		public static int GetActualSizeOfElements(short sizeOfElements)
		{
			if (sizeOfElements < 0)
			{
				return (int)((short)(-sizeOfElements >> 2));
			}
			return (int)sizeOfElements;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001A643 File Offset: 0x00018843
		public IEnumerator<byte[]> GetEnumerator()
		{
			return new EscherArrayProperty.EscherArrayEnumerator(this);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001A64B File Offset: 0x0001884B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040004CA RID: 1226
		private const int FIXED_SIZE = 6;

		// Token: 0x040004CB RID: 1227
		private bool sizeIncludesHeaderSize = true;

		// Token: 0x040004CC RID: 1228
		private bool emptyComplexPart;

		// Token: 0x0200011F RID: 287
		private class EscherArrayEnumerator : IEnumerator<byte[]>, IDisposable, IEnumerator
		{
			// Token: 0x06000775 RID: 1909 RVA: 0x0001A653 File Offset: 0x00018853
			public EscherArrayEnumerator(EscherArrayProperty eap)
			{
				this.dataHolder = eap;
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x06000776 RID: 1910 RVA: 0x0001A669 File Offset: 0x00018869
			public byte[] Current
			{
				get
				{
					if (this.idx < 0 || this.idx > this.dataHolder.NumberOfElementsInArray)
					{
						throw new IndexOutOfRangeException();
					}
					return this.dataHolder.GetElement(this.idx);
				}
			}

			// Token: 0x06000777 RID: 1911 RVA: 0x0001A69E File Offset: 0x0001889E
			public void Dispose()
			{
				throw new NotImplementedException();
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x06000778 RID: 1912 RVA: 0x0001A6A5 File Offset: 0x000188A5
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000779 RID: 1913 RVA: 0x0001A6AD File Offset: 0x000188AD
			public bool MoveNext()
			{
				this.idx++;
				return this.idx < this.dataHolder.NumberOfElementsInArray;
			}

			// Token: 0x0600077A RID: 1914 RVA: 0x0001A6D0 File Offset: 0x000188D0
			public void Reset()
			{
				throw new NotImplementedException();
			}

			// Token: 0x040004CD RID: 1229
			private EscherArrayProperty dataHolder;

			// Token: 0x040004CE RID: 1230
			private int idx = -1;
		}
	}
}
