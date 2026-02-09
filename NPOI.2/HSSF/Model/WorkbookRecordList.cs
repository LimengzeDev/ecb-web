using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.Model
{
	// Token: 0x020000DA RID: 218
	public class WorkbookRecordList : IDisposable
	{
		// Token: 0x0600070C RID: 1804 RVA: 0x00010720 File Offset: 0x0000E920
		public void Dispose()
		{
			if (this.records != null)
			{
				this.records.Clear();
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00010735 File Offset: 0x0000E935
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0001073D File Offset: 0x0000E93D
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

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00010746 File Offset: 0x0000E946
		public int Count
		{
			get
			{
				return this.records.Count;
			}
		}

		// Token: 0x1700025B RID: 603
		public Record this[int index]
		{
			get
			{
				return this.records[index];
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00010764 File Offset: 0x0000E964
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

		// Token: 0x06000712 RID: 1810 RVA: 0x0001086D File Offset: 0x0000EA6D
		public IEnumerator GetEnumerator()
		{
			return this.records.GetEnumerator();
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00010880 File Offset: 0x0000EA80
		public void Remove(Record record)
		{
			int pos = this.records.IndexOf(record);
			this.Remove(pos);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000108A4 File Offset: 0x0000EAA4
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

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x000109AC File Offset: 0x0000EBAC
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x000109B4 File Offset: 0x0000EBB4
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

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x000109BD File Offset: 0x0000EBBD
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x000109C5 File Offset: 0x0000EBC5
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

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x000109CE File Offset: 0x0000EBCE
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x000109D6 File Offset: 0x0000EBD6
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

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x000109DF File Offset: 0x0000EBDF
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x000109E7 File Offset: 0x0000EBE7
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

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x000109F0 File Offset: 0x0000EBF0
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x000109F8 File Offset: 0x0000EBF8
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

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00010A01 File Offset: 0x0000EC01
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00010A09 File Offset: 0x0000EC09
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

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00010A12 File Offset: 0x0000EC12
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00010A1A File Offset: 0x0000EC1A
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

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00010A23 File Offset: 0x0000EC23
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00010A2B File Offset: 0x0000EC2B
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

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00010A34 File Offset: 0x0000EC34
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00010A3C File Offset: 0x0000EC3C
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

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00010A45 File Offset: 0x0000EC45
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00010A4D File Offset: 0x0000EC4D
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

		// Token: 0x04000325 RID: 805
		private List<Record> records = new List<Record>();

		// Token: 0x04000326 RID: 806
		private int protpos;

		// Token: 0x04000327 RID: 807
		private int bspos;

		// Token: 0x04000328 RID: 808
		private int tabpos;

		// Token: 0x04000329 RID: 809
		private int fontpos;

		// Token: 0x0400032A RID: 810
		private int xfpos;

		// Token: 0x0400032B RID: 811
		private int backuppos;

		// Token: 0x0400032C RID: 812
		private int namepos;

		// Token: 0x0400032D RID: 813
		private int supbookpos;

		// Token: 0x0400032E RID: 814
		private int externsheetPos;

		// Token: 0x0400032F RID: 815
		private int palettepos = -1;
	}
}
