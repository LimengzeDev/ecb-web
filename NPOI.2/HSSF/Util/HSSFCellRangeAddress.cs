using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.HSSF.Util
{
	// Token: 0x020003BA RID: 954
	public class HSSFCellRangeAddress
	{
		// Token: 0x060022B1 RID: 8881 RVA: 0x00066043 File Offset: 0x00064243
		public HSSFCellRangeAddress()
		{
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0006604B File Offset: 0x0006424B
		public HSSFCellRangeAddress(RecordInputStream in1)
		{
			this.FillFields(in1);
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0006605C File Offset: 0x0006425C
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
					HSSFCellRangeAddress.logger.Log(POILogger.WARN, "Ran out of data reading cell references for DVRecord");
					i = (int)this.field_Addr_number;
				}
				HSSFCellRangeAddress.AddrStructure value = new HSSFCellRangeAddress.AddrStructure(num, num2, first_col, last_col);
				this.field_regions_list.Add(value);
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060022B4 RID: 8884 RVA: 0x000660F9 File Offset: 0x000642F9
		public short AddRStructureNumber
		{
			get
			{
				return this.field_Addr_number;
			}
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x00066104 File Offset: 0x00064304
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

		// Token: 0x060022B6 RID: 8886 RVA: 0x0006615A File Offset: 0x0006435A
		public void RemoveAddRStructureAt(int index)
		{
			this.field_regions_list.Remove(index);
			this.field_Addr_number -= 1;
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x0006617C File Offset: 0x0006437C
		public HSSFCellRangeAddress.AddrStructure GetAddRStructureAt(int index)
		{
			return (HSSFCellRangeAddress.AddrStructure)this.field_regions_list[index];
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x00066190 File Offset: 0x00064390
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

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060022B9 RID: 8889 RVA: 0x00066217 File Offset: 0x00064417
		public int Size
		{
			get
			{
				return (int)(2 + this.field_Addr_number * 8);
			}
		}

		// Token: 0x04001061 RID: 4193
		private static POILogger logger = POILogFactory.GetLogger(typeof(HSSFCellRangeAddress));

		// Token: 0x04001062 RID: 4194
		private short field_Addr_number;

		// Token: 0x04001063 RID: 4195
		private ArrayList field_regions_list;

		// Token: 0x020003BB RID: 955
		public class AddrStructure
		{
			// Token: 0x060022BB RID: 8891 RVA: 0x00066239 File Offset: 0x00064439
			public AddrStructure(short first_row, short last_row, short first_col, short last_col)
			{
				this._first_row = first_row;
				this._last_row = last_row;
				this._first_col = first_col;
				this._last_col = last_col;
			}

			// Token: 0x170009A1 RID: 2465
			// (get) Token: 0x060022BC RID: 8892 RVA: 0x0006625E File Offset: 0x0006445E
			// (set) Token: 0x060022BD RID: 8893 RVA: 0x00066266 File Offset: 0x00064466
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

			// Token: 0x170009A2 RID: 2466
			// (get) Token: 0x060022BE RID: 8894 RVA: 0x0006626F File Offset: 0x0006446F
			// (set) Token: 0x060022BF RID: 8895 RVA: 0x00066277 File Offset: 0x00064477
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

			// Token: 0x170009A3 RID: 2467
			// (get) Token: 0x060022C0 RID: 8896 RVA: 0x00066280 File Offset: 0x00064480
			// (set) Token: 0x060022C1 RID: 8897 RVA: 0x00066288 File Offset: 0x00064488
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

			// Token: 0x170009A4 RID: 2468
			// (get) Token: 0x060022C2 RID: 8898 RVA: 0x00066291 File Offset: 0x00064491
			// (set) Token: 0x060022C3 RID: 8899 RVA: 0x00066299 File Offset: 0x00064499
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

			// Token: 0x04001064 RID: 4196
			private short _first_row;

			// Token: 0x04001065 RID: 4197
			private short _first_col;

			// Token: 0x04001066 RID: 4198
			private short _last_row;

			// Token: 0x04001067 RID: 4199
			private short _last_col;
		}
	}
}
