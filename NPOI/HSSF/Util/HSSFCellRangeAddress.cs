using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.HSSF.Util
{
	// Token: 0x020003BE RID: 958
	public class HSSFCellRangeAddress
	{
		// Token: 0x0600264F RID: 9807 RVA: 0x0007A772 File Offset: 0x00078972
		public HSSFCellRangeAddress()
		{
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x0007A77A File Offset: 0x0007897A
		public HSSFCellRangeAddress(RecordInputStream in1)
		{
			this.FillFields(in1);
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x0007A78C File Offset: 0x0007898C
		public void FillFields(RecordInputStream in1)
		{
			this.field_Addr_number = in1.ReadShort();
			this.field_regions_list = new ArrayList((int)this.field_Addr_number);
			for (int i = 0; i < (int)this.field_Addr_number; i++)
			{
				short num = in1.ReadShort();
				short num2 = in1.ReadShort();
				short first_col = num;
				short last_col = num2;
				if (in1.Remaining >= 4)
				{
					first_col = in1.ReadShort();
					last_col = in1.ReadShort();
				}
				else
				{
					HSSFCellRangeAddress.logger.Log(5, "Ran out of data reading cell references for DVRecord");
					i = (int)this.field_Addr_number;
				}
				HSSFCellRangeAddress.AddrStructure value = new HSSFCellRangeAddress.AddrStructure(num, num2, first_col, last_col);
				this.field_regions_list.Add(value);
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0007A825 File Offset: 0x00078A25
		public short AddRStructureNumber
		{
			get
			{
				return this.field_Addr_number;
			}
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x0007A830 File Offset: 0x00078A30
		public int AddAddRStructure(short first_row, short first_col, short last_row, short last_col)
		{
			if (this.field_regions_list == null)
			{
				this.field_Addr_number = 0;
				this.field_regions_list = new ArrayList(10);
			}
			HSSFCellRangeAddress.AddrStructure value = new HSSFCellRangeAddress.AddrStructure(first_row, last_row, first_col, last_col);
			this.field_regions_list.Add(value);
			this.field_Addr_number += 1;
			return (int)this.field_Addr_number;
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0007A886 File Offset: 0x00078A86
		public void RemoveAddRStructureAt(int index)
		{
			this.field_regions_list.Remove(index);
			this.field_Addr_number -= 1;
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x0007A8A8 File Offset: 0x00078AA8
		public HSSFCellRangeAddress.AddrStructure GetAddRStructureAt(int index)
		{
			return (HSSFCellRangeAddress.AddrStructure)this.field_regions_list[index];
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x0007A8BC File Offset: 0x00078ABC
		public int Serialize(int offSet, byte[] data)
		{
			int num = 2;
			LittleEndian.PutShort(data, offSet, this.AddRStructureNumber);
			for (int i = 0; i < (int)this.AddRStructureNumber; i++)
			{
				HSSFCellRangeAddress.AddrStructure addRStructureAt = this.GetAddRStructureAt(i);
				LittleEndian.PutShort(data, offSet + num, addRStructureAt.FirstRow);
				num += 2;
				LittleEndian.PutShort(data, offSet + num, addRStructureAt.LastRow);
				num += 2;
				LittleEndian.PutShort(data, offSet + num, addRStructureAt.FirstColumn);
				num += 2;
				LittleEndian.PutShort(data, offSet + num, addRStructureAt.LastColumn);
				num += 2;
			}
			return this.Size;
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x0007A943 File Offset: 0x00078B43
		public int Size
		{
			get
			{
				return (int)(2 + this.field_Addr_number * 8);
			}
		}

		// Token: 0x04001295 RID: 4757
		private static POILogger logger = POILogFactory.GetLogger(typeof(HSSFCellRangeAddress));

		// Token: 0x04001296 RID: 4758
		private short field_Addr_number;

		// Token: 0x04001297 RID: 4759
		private ArrayList field_regions_list;

		// Token: 0x020003BF RID: 959
		public class AddrStructure
		{
			// Token: 0x06002659 RID: 9817 RVA: 0x0007A965 File Offset: 0x00078B65
			public AddrStructure(short first_row, short last_row, short first_col, short last_col)
			{
				this._first_row = first_row;
				this._last_row = last_row;
				this._first_col = first_col;
				this._last_col = last_col;
			}

			// Token: 0x17000B79 RID: 2937
			// (get) Token: 0x0600265A RID: 9818 RVA: 0x0007A98A File Offset: 0x00078B8A
			// (set) Token: 0x0600265B RID: 9819 RVA: 0x0007A992 File Offset: 0x00078B92
			public short FirstColumn
			{
				get
				{
					return this._first_col;
				}
				set
				{
					this._first_col = value;
				}
			}

			// Token: 0x17000B7A RID: 2938
			// (get) Token: 0x0600265C RID: 9820 RVA: 0x0007A99B File Offset: 0x00078B9B
			// (set) Token: 0x0600265D RID: 9821 RVA: 0x0007A9A3 File Offset: 0x00078BA3
			public short FirstRow
			{
				get
				{
					return this._first_row;
				}
				set
				{
					this._first_row = value;
				}
			}

			// Token: 0x17000B7B RID: 2939
			// (get) Token: 0x0600265E RID: 9822 RVA: 0x0007A9AC File Offset: 0x00078BAC
			// (set) Token: 0x0600265F RID: 9823 RVA: 0x0007A9B4 File Offset: 0x00078BB4
			public short LastColumn
			{
				get
				{
					return this._last_col;
				}
				set
				{
					this._last_col = value;
				}
			}

			// Token: 0x17000B7C RID: 2940
			// (get) Token: 0x06002660 RID: 9824 RVA: 0x0007A9BD File Offset: 0x00078BBD
			// (set) Token: 0x06002661 RID: 9825 RVA: 0x0007A9C5 File Offset: 0x00078BC5
			public short LastRow
			{
				get
				{
					return this._last_row;
				}
				set
				{
					this._last_row = value;
				}
			}

			// Token: 0x04001298 RID: 4760
			private short _first_row;

			// Token: 0x04001299 RID: 4761
			private short _first_col;

			// Token: 0x0400129A RID: 4762
			private short _last_row;

			// Token: 0x0400129B RID: 4763
			private short _last_col;
		}
	}
}
