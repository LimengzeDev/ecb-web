using System;
using System.Collections.Generic;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000198 RID: 408
	public class WorkbookRecordList
	{
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00033CEE File Offset: 0x00031EEE
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00033CF6 File Offset: 0x00031EF6
		public List<Record> Records
		{
			get
			{
				return this.records;
			}
			set
			{
				this.records = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00033CFF File Offset: 0x00031EFF
		public int Count
		{
			get
			{
				return this.records.Count;
			}
		}

		// Token: 0x17000383 RID: 899
		public Record this[int index]
		{
			get
			{
				return this.records[index];
			}
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00033D1C File Offset: 0x00031F1C
		public void Add(int pos, Record r)
		{
			this.records.Insert(pos, r);
			if (this.Protpos >= pos)
			{
				this.Protpos = this.protpos + 1;
			}
			if (this.Bspos >= pos)
			{
				this.Bspos = this.bspos + 1;
			}
			if (this.Tabpos >= pos)
			{
				this.Tabpos = this.tabpos + 1;
			}
			if (this.Fontpos >= pos)
			{
				this.Fontpos = this.fontpos + 1;
			}
			if (this.Xfpos >= pos)
			{
				this.Xfpos = this.xfpos + 1;
			}
			if (this.Backuppos >= pos)
			{
				this.Backuppos = this.backuppos + 1;
			}
			if (this.Namepos >= pos)
			{
				this.Namepos = this.namepos + 1;
			}
			if (this.Supbookpos >= pos)
			{
				this.Supbookpos = this.supbookpos + 1;
			}
			if (this.Palettepos != -1 && this.Palettepos >= pos)
			{
				this.Palettepos = this.palettepos + 1;
			}
			if (this.ExternsheetPos >= pos)
			{
				this.ExternsheetPos++;
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00033E25 File Offset: 0x00032025
		public IEnumerator<Record> GetEnumerator()
		{
			return this.records.GetEnumerator();
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x00033E38 File Offset: 0x00032038
		public void Remove(Record record)
		{
			int pos = this.records.IndexOf(record);
			this.Remove(pos);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00033E5C File Offset: 0x0003205C
		public void Remove(int pos)
		{
			this.records.RemoveAt(pos);
			if (this.Protpos >= pos)
			{
				this.Protpos = this.protpos - 1;
			}
			if (this.Bspos >= pos)
			{
				this.Bspos = this.bspos - 1;
			}
			if (this.Tabpos >= pos)
			{
				this.Tabpos = this.tabpos - 1;
			}
			if (this.Fontpos >= pos)
			{
				this.Fontpos = this.fontpos - 1;
			}
			if (this.Xfpos >= pos)
			{
				this.Xfpos = this.xfpos - 1;
			}
			if (this.Backuppos >= pos)
			{
				this.Backuppos = this.backuppos - 1;
			}
			if (this.Namepos >= pos)
			{
				this.Namepos--;
			}
			if (this.Supbookpos >= pos)
			{
				this.Supbookpos--;
			}
			if (this.Palettepos != -1 && this.Palettepos >= pos)
			{
				this.Palettepos = this.palettepos - 1;
			}
			if (this.ExternsheetPos >= pos)
			{
				this.ExternsheetPos--;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00033F64 File Offset: 0x00032164
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x00033F6C File Offset: 0x0003216C
		public int Protpos
		{
			get
			{
				return this.protpos;
			}
			set
			{
				this.protpos = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00033F75 File Offset: 0x00032175
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x00033F7D File Offset: 0x0003217D
		public int Bspos
		{
			get
			{
				return this.bspos;
			}
			set
			{
				this.bspos = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00033F86 File Offset: 0x00032186
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x00033F8E File Offset: 0x0003218E
		public int Tabpos
		{
			get
			{
				return this.tabpos;
			}
			set
			{
				this.tabpos = value;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00033F97 File Offset: 0x00032197
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x00033F9F File Offset: 0x0003219F
		public int Fontpos
		{
			get
			{
				return this.fontpos;
			}
			set
			{
				this.fontpos = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x00033FA8 File Offset: 0x000321A8
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x00033FB0 File Offset: 0x000321B0
		public int Xfpos
		{
			get
			{
				return this.xfpos;
			}
			set
			{
				this.xfpos = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00033FB9 File Offset: 0x000321B9
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x00033FC1 File Offset: 0x000321C1
		public int Backuppos
		{
			get
			{
				return this.backuppos;
			}
			set
			{
				this.backuppos = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00033FCA File Offset: 0x000321CA
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x00033FD2 File Offset: 0x000321D2
		public int Palettepos
		{
			get
			{
				return this.palettepos;
			}
			set
			{
				this.palettepos = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x00033FDB File Offset: 0x000321DB
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x00033FE3 File Offset: 0x000321E3
		public int Namepos
		{
			get
			{
				return this.namepos;
			}
			set
			{
				this.namepos = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00033FEC File Offset: 0x000321EC
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00033FF4 File Offset: 0x000321F4
		public int Supbookpos
		{
			get
			{
				return this.supbookpos;
			}
			set
			{
				this.supbookpos = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00033FFD File Offset: 0x000321FD
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00034005 File Offset: 0x00032205
		public int ExternsheetPos
		{
			get
			{
				return this.externsheetPos;
			}
			set
			{
				this.externsheetPos = value;
			}
		}

		// Token: 0x04000811 RID: 2065
		private List<Record> records = new List<Record>();

		// Token: 0x04000812 RID: 2066
		private int protpos;

		// Token: 0x04000813 RID: 2067
		private int bspos;

		// Token: 0x04000814 RID: 2068
		private int tabpos;

		// Token: 0x04000815 RID: 2069
		private int fontpos;

		// Token: 0x04000816 RID: 2070
		private int xfpos;

		// Token: 0x04000817 RID: 2071
		private int backuppos;

		// Token: 0x04000818 RID: 2072
		private int namepos;

		// Token: 0x04000819 RID: 2073
		private int supbookpos;

		// Token: 0x0400081A RID: 2074
		private int externsheetPos;

		// Token: 0x0400081B RID: 2075
		private int palettepos = -1;
	}
}
