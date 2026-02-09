using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200018C RID: 396
	public class EscherArrayProperty : EscherComplexProperty
	{
		// Token: 0x06000EB2 RID: 3762 RVA: 0x000267B3 File Offset: 0x000249B3
		public EscherArrayProperty(short id, byte[] complexData) : base(id, EscherArrayProperty.CheckComplexData(complexData))
		{
			this.emptyComplexPart = (complexData.Length == 0);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000267D5 File Offset: 0x000249D5
		public EscherArrayProperty(short propertyNumber, bool isBlipId, byte[] complexData) : base(propertyNumber, isBlipId, EscherArrayProperty.CheckComplexData(complexData))
		{
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000267EC File Offset: 0x000249EC
		private static byte[] CheckComplexData(byte[] complexData)
		{
			if (complexData == null || complexData.Length == 0)
			{
				complexData = new byte[6];
			}
			return complexData;
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x000267FF File Offset: 0x000249FF
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00026810 File Offset: 0x00024A10
		public int NumberOfElementsInArray
		{
			get
			{
				return (int)LittleEndian.GetUShort(this.complexData, 0);
			}
			set
			{
				int num = value * EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements) + 6;
				if (num != this.complexData.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this.complexData, 0, array, 0, this.complexData.Length);
					this.complexData = array;
				}
				LittleEndian.PutShort(this.complexData, 0, (short)value);
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0002686A File Offset: 0x00024A6A
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00026878 File Offset: 0x00024A78
		public int NumberOfElementsInMemory
		{
			get
			{
				return (int)LittleEndian.GetUShort(this.complexData, 2);
			}
			set
			{
				int num = value * EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements) + 6;
				if (num != this.complexData.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this.complexData, 0, array, 0, num);
					this.complexData = array;
				}
				LittleEndian.PutShort(this.complexData, 2, (short)value);
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x000268CB File Offset: 0x00024ACB
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x000268DC File Offset: 0x00024ADC
		public short SizeOfElements
		{
			get
			{
				return LittleEndian.GetShort(this.complexData, 4);
			}
			set
			{
				LittleEndian.PutShort(this.complexData, 4, value);
				int num = this.NumberOfElementsInArray * EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements) + 6;
				if (num != this.complexData.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this.complexData, 0, array, 0, 6);
					this.complexData = array;
				}
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00026934 File Offset: 0x00024B34
		public byte[] GetElement(int index)
		{
			int actualSizeOfElements = EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements);
			byte[] array = new byte[actualSizeOfElements];
			Array.Copy(this.complexData, 6 + index * actualSizeOfElements, array, 0, array.Length);
			return array;
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0002696C File Offset: 0x00024B6C
		public void SetElement(int index, byte[] element)
		{
			int actualSizeOfElements = EscherArrayProperty.GetActualSizeOfElements(this.SizeOfElements);
			Array.Copy(element, 0, this.complexData, 6 + index * actualSizeOfElements, actualSizeOfElements);
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00026998 File Offset: 0x00024B98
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

		// Token: 0x06000EBE RID: 3774 RVA: 0x00026B08 File Offset: 0x00024D08
		public int SetArrayData(byte[] data, int offset)
		{
			if (this.emptyComplexPart)
			{
				this.complexData = new byte[0];
			}
			else
			{
				short @short = LittleEndian.GetShort(data, offset);
				LittleEndian.GetShort(data, offset + 2);
				short short2 = LittleEndian.GetShort(data, offset + 4);
				int num = EscherArrayProperty.GetActualSizeOfElements(short2) * (int)@short;
				if (num == this.complexData.Length)
				{
					this.complexData = new byte[num + 6];
					this.sizeIncludesHeaderSize = false;
				}
				Array.Copy(data, offset, this.complexData, 0, this.complexData.Length);
			}
			return this.complexData.Length;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00026B90 File Offset: 0x00024D90
		public override int SerializeSimplePart(byte[] data, int pos)
		{
			LittleEndian.PutShort(data, pos, this.Id);
			int num = this.complexData.Length;
			if (!this.sizeIncludesHeaderSize)
			{
				num -= 6;
			}
			LittleEndian.PutInt(data, pos + 2, num);
			return 6;
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00026BCA File Offset: 0x00024DCA
		public static int GetActualSizeOfElements(short sizeOfElements)
		{
			if (sizeOfElements < 0)
			{
				return (int)((short)(-sizeOfElements >> 2));
			}
			return (int)sizeOfElements;
		}

		// Token: 0x040005E6 RID: 1510
		private const int FIXED_SIZE = 6;

		// Token: 0x040005E7 RID: 1511
		private bool sizeIncludesHeaderSize = true;

		// Token: 0x040005E8 RID: 1512
		private bool emptyComplexPart;
	}
}
