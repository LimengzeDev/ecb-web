using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.Util.IO;

namespace NPOI.SS.Util
{
	// Token: 0x02000286 RID: 646
	public class CellRangeAddressList
	{
		// Token: 0x06001769 RID: 5993 RVA: 0x000418BE File Offset: 0x0003FABE
		public CellRangeAddressList()
		{
			this._list = new ArrayList();
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000418D1 File Offset: 0x0003FAD1
		public CellRangeAddressList(int firstRow, int lastRow, int firstCol, int lastCol) : this()
		{
			this.AddCellRangeAddress(firstRow, firstCol, lastRow, lastCol);
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x000418E4 File Offset: 0x0003FAE4
		public CellRangeAddressList(RecordInputStream in1)
		{
			int num = in1.ReadUShort();
			this._list = new ArrayList(num);
			for (int i = 0; i < num; i++)
			{
				this._list.Add(new CellRangeAddress(in1));
			}
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x00041928 File Offset: 0x0003FB28
		public int CountRanges()
		{
			return this._list.Count;
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x00041938 File Offset: 0x0003FB38
		public void AddCellRangeAddress(int firstRow, int firstCol, int lastRow, int lastCol)
		{
			CellRangeAddress cra = new CellRangeAddress(firstRow, lastRow, firstCol, lastCol);
			this.AddCellRangeAddress(cra);
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00041957 File Offset: 0x0003FB57
		public void AddCellRangeAddress(CellRangeAddress cra)
		{
			this._list.Add(cra);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00041968 File Offset: 0x0003FB68
		public CellRangeAddress Remove(int rangeIndex)
		{
			if (this._list.Count == 0)
			{
				throw new Exception("List is empty");
			}
			if (rangeIndex < 0 || rangeIndex >= this._list.Count)
			{
				throw new Exception(string.Concat(new object[]
				{
					"Range index (",
					rangeIndex,
					") is outside allowable range (0..",
					this._list.Count - 1,
					")"
				}));
			}
			CellRangeAddress result = (CellRangeAddress)this._list[rangeIndex];
			this._list.Remove(rangeIndex);
			return result;
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00041A0C File Offset: 0x0003FC0C
		public CellRangeAddress GetCellRangeAddress(int index)
		{
			return (CellRangeAddress)this._list[index];
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x00041A20 File Offset: 0x0003FC20
		public int Serialize(int offset, byte[] data)
		{
			int size = this.Size;
			this.Serialize(new LittleEndianByteArrayOutputStream(data, offset, size));
			return size;
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x00041A44 File Offset: 0x0003FC44
		public void Serialize(LittleEndianOutput out1)
		{
			int count = this._list.Count;
			out1.WriteShort(count);
			for (int i = 0; i < count; i++)
			{
				CellRangeAddress cellRangeAddress = (CellRangeAddress)this._list[i];
				cellRangeAddress.Serialize(out1);
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x00041A89 File Offset: 0x0003FC89
		public int Size
		{
			get
			{
				return CellRangeAddressList.GetEncodedSize(this._list.Count);
			}
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00041A9B File Offset: 0x0003FC9B
		public static int GetEncodedSize(int numberOfRanges)
		{
			return 2 + CellRangeAddress.GetEncodedSize(numberOfRanges);
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00041AA8 File Offset: 0x0003FCA8
		public CellRangeAddressList Copy()
		{
			CellRangeAddressList cellRangeAddressList = new CellRangeAddressList();
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				CellRangeAddress cellRangeAddress = (CellRangeAddress)this._list[i];
				cellRangeAddressList.AddCellRangeAddress(cellRangeAddress.Copy());
			}
			return cellRangeAddressList;
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001776 RID: 6006 RVA: 0x00041AF4 File Offset: 0x0003FCF4
		public CellRangeAddress[] CellRangeAddresses
		{
			get
			{
				return (CellRangeAddress[])this._list.ToArray(typeof(CellRangeAddress));
			}
		}

		// Token: 0x04000B41 RID: 2881
		private ArrayList _list;
	}
}
