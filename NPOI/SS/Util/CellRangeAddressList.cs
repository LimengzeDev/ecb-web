using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000552 RID: 1362
	public class CellRangeAddressList
	{
		// Token: 0x06002DB8 RID: 11704 RVA: 0x000919AB File Offset: 0x0008FBAB
		public CellRangeAddressList()
		{
			this._list = new ArrayList();
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000919BE File Offset: 0x0008FBBE
		public CellRangeAddressList(int firstRow, int lastRow, int firstCol, int lastCol) : this()
		{
			this.AddCellRangeAddress(firstRow, firstCol, lastRow, lastCol);
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000919D4 File Offset: 0x0008FBD4
		public CellRangeAddressList(RecordInputStream in1)
		{
			int num = in1.ReadUShort();
			this._list = new ArrayList(num);
			for (int i = 0; i < num; i++)
			{
				this._list.Add(new CellRangeAddress(in1));
			}
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x00091A18 File Offset: 0x0008FC18
		public int CountRanges()
		{
			return this._list.Count;
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x00091A28 File Offset: 0x0008FC28
		public void AddCellRangeAddress(int firstRow, int firstCol, int lastRow, int lastCol)
		{
			CellRangeAddress cra = new CellRangeAddress(firstRow, lastRow, firstCol, lastCol);
			this.AddCellRangeAddress(cra);
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x00091A47 File Offset: 0x0008FC47
		public void AddCellRangeAddress(CellRangeAddress cra)
		{
			this._list.Add(cra);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x00091A58 File Offset: 0x0008FC58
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

		// Token: 0x06002DBF RID: 11711 RVA: 0x00091AFC File Offset: 0x0008FCFC
		public CellRangeAddress GetCellRangeAddress(int index)
		{
			return (CellRangeAddress)this._list[index];
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x00091B10 File Offset: 0x0008FD10
		public int Serialize(int offset, byte[] data)
		{
			int size = this.Size;
			this.Serialize(new LittleEndianByteArrayOutputStream(data, offset, size));
			return size;
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x00091B34 File Offset: 0x0008FD34
		public void Serialize(ILittleEndianOutput out1)
		{
			int count = this._list.Count;
			out1.WriteShort(count);
			for (int i = 0; i < count; i++)
			{
				CellRangeAddress cellRangeAddress = (CellRangeAddress)this._list[i];
				cellRangeAddress.Serialize(out1);
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06002DC2 RID: 11714 RVA: 0x00091B79 File Offset: 0x0008FD79
		public int Size
		{
			get
			{
				return CellRangeAddressList.GetEncodedSize(this._list.Count);
			}
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x00091B8B File Offset: 0x0008FD8B
		public static int GetEncodedSize(int numberOfRanges)
		{
			return 2 + CellRangeAddress.GetEncodedSize(numberOfRanges);
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x00091B98 File Offset: 0x0008FD98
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

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002DC5 RID: 11717 RVA: 0x00091BE4 File Offset: 0x0008FDE4
		public CellRangeAddress[] CellRangeAddresses
		{
			get
			{
				return (CellRangeAddress[])this._list.ToArray(typeof(CellRangeAddress));
			}
		}

		// Token: 0x040016F1 RID: 5873
		private ArrayList _list;
	}
}
