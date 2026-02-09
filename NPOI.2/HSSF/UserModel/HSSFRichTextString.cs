using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000196 RID: 406
	[Serializable]
	public class HSSFRichTextString : IComparable, RichTextString
	{
		// Token: 0x06000F86 RID: 3974 RVA: 0x000298DC File Offset: 0x00027ADC
		public HSSFRichTextString() : this("")
		{
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000298E9 File Offset: 0x00027AE9
		public HSSFRichTextString(string str)
		{
			if (str == null)
			{
				str = "";
			}
			this.str = new UnicodeString(str);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00029907 File Offset: 0x00027B07
		public HSSFRichTextString(InternalWorkbook book, LabelSSTRecord record)
		{
			this.SetWorkbookReferences(book, record);
			this.str = book.GetSSTString(record.SSTIndex);
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00029929 File Offset: 0x00027B29
		public void SetWorkbookReferences(InternalWorkbook book, LabelSSTRecord record)
		{
			this.book = book;
			this.record = record;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0002993C File Offset: 0x00027B3C
		private UnicodeString CloneStringIfRequired()
		{
			if (this.book == null)
			{
				return this.str;
			}
			return (UnicodeString)this.str.Clone();
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0002996C File Offset: 0x00027B6C
		private void AddToSSTIfRequired()
		{
			if (this.book != null)
			{
				int sstindex = this.book.AddSSTString(this.str);
				this.record.SSTIndex = sstindex;
				this.str = this.book.GetSSTString(sstindex);
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x000299B4 File Offset: 0x00027BB4
		public void ApplyFont(int startIndex, int endIndex, short fontIndex)
		{
			if (startIndex > endIndex)
			{
				throw new ArgumentException("Start index must be less than end index.");
			}
			if (startIndex < 0 || endIndex > this.Length)
			{
				throw new ArgumentException("Start and end index not in range.");
			}
			if (startIndex == endIndex)
			{
				return;
			}
			short fontIndex2 = 0;
			if (endIndex != this.Length)
			{
				fontIndex2 = this.GetFontAtIndex(startIndex);
			}
			this.str = this.CloneStringIfRequired();
			List<FormatRun> list = this.str.FormatIterator();
			ArrayList arrayList = new ArrayList();
			if (list != null)
			{
				foreach (object obj in list)
				{
					FormatRun formatRun = (FormatRun)obj;
					if ((int)formatRun.CharacterPos >= startIndex && (int)formatRun.CharacterPos < endIndex)
					{
						arrayList.Add(formatRun);
					}
				}
			}
			foreach (object obj2 in arrayList)
			{
				FormatRun r = (FormatRun)obj2;
				this.str.RemoveFormatRun(r);
			}
			this.str.AddFormatRun(new FormatRun((short)startIndex, fontIndex));
			if (endIndex != this.Length)
			{
				this.str.AddFormatRun(new FormatRun((short)endIndex, fontIndex2));
			}
			this.AddToSSTIfRequired();
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00029AEC File Offset: 0x00027CEC
		public void ApplyFont(int startIndex, int endIndex, Font font)
		{
			this.ApplyFont(startIndex, endIndex, font.Index);
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00029AFC File Offset: 0x00027CFC
		public void ApplyFont(Font font)
		{
			this.ApplyFont(0, this.str.CharCount, font);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00029B11 File Offset: 0x00027D11
		public void ClearFormatting()
		{
			this.str = this.CloneStringIfRequired();
			this.str.ClearFormatting();
			this.AddToSSTIfRequired();
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00029B30 File Offset: 0x00027D30
		public string String
		{
			get
			{
				return this.str.String;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00029B3D File Offset: 0x00027D3D
		public UnicodeString RawUnicodeString
		{
			get
			{
				return this.str;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00029B45 File Offset: 0x00027D45
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x00029B4D File Offset: 0x00027D4D
		public UnicodeString UnicodeString
		{
			get
			{
				return this.CloneStringIfRequired();
			}
			set
			{
				this.str = value;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x00029B56 File Offset: 0x00027D56
		public int Length
		{
			get
			{
				return this.str.CharCount;
			}
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00029B64 File Offset: 0x00027D64
		public short GetFontAtIndex(int index)
		{
			int formatRunCount = this.str.FormatRunCount;
			FormatRun formatRun = null;
			for (int i = 0; i < formatRunCount; i++)
			{
				FormatRun formatRun2 = this.str.GetFormatRun(i);
				if ((int)formatRun2.CharacterPos > index)
				{
					break;
				}
				formatRun = formatRun2;
			}
			if (formatRun == null)
			{
				return 0;
			}
			return formatRun.FontIndex;
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x00029BAE File Offset: 0x00027DAE
		public int NumFormattingRuns
		{
			get
			{
				return this.str.FormatRunCount;
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00029BBC File Offset: 0x00027DBC
		public int GetIndexOfFormattingRun(int index)
		{
			FormatRun formatRun = this.str.GetFormatRun(index);
			return (int)formatRun.CharacterPos;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00029BDC File Offset: 0x00027DDC
		public short GetFontOfFormattingRun(int index)
		{
			FormatRun formatRun = this.str.GetFormatRun(index);
			return formatRun.FontIndex;
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00029BFC File Offset: 0x00027DFC
		public int CompareTo(object o)
		{
			HSSFRichTextString hssfrichTextString = (HSSFRichTextString)o;
			return this.str.CompareTo(hssfrichTextString.String);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00029C21 File Offset: 0x00027E21
		public override bool Equals(object o)
		{
			return o is HSSFRichTextString && this.str.Equals(((HSSFRichTextString)o).String);
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00029C43 File Offset: 0x00027E43
		public override string ToString()
		{
			return this.str.ToString();
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x00029C50 File Offset: 0x00027E50
		public void ApplyFont(short fontIndex)
		{
			this.ApplyFont(0, this.str.CharCount, fontIndex);
		}

		// Token: 0x040006B9 RID: 1721
		public const short NO_FONT = 0;

		// Token: 0x040006BA RID: 1722
		private UnicodeString str;

		// Token: 0x040006BB RID: 1723
		private InternalWorkbook book;

		// Token: 0x040006BC RID: 1724
		private LabelSSTRecord record;
	}
}
