using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003B2 RID: 946
	[Serializable]
	public class HSSFRichTextString : IComparable<HSSFRichTextString>, IRichTextString
	{
		// Token: 0x06002478 RID: 9336 RVA: 0x0007589C File Offset: 0x00073A9C
		public HSSFRichTextString() : this("")
		{
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x000758A9 File Offset: 0x00073AA9
		public HSSFRichTextString(string str)
		{
			if (str == null)
			{
				this._string = new UnicodeString("");
				return;
			}
			this._string = new UnicodeString(str);
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x000758D1 File Offset: 0x00073AD1
		public HSSFRichTextString(InternalWorkbook book, LabelSSTRecord record)
		{
			this.SetWorkbookReferences(book, record);
			this._string = book.GetSSTString(record.SSTIndex);
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x000758F3 File Offset: 0x00073AF3
		public void SetWorkbookReferences(InternalWorkbook book, LabelSSTRecord record)
		{
			this._book = book;
			this._record = record;
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x00075904 File Offset: 0x00073B04
		private UnicodeString CloneStringIfRequired()
		{
			if (this._book == null)
			{
				return this._string;
			}
			return (UnicodeString)this._string.Clone();
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x00075934 File Offset: 0x00073B34
		private void AddToSSTIfRequired()
		{
			if (this._book != null)
			{
				int num = this._book.AddSSTString(this._string);
				this._record.SSTIndex = num;
				this._string = this._book.GetSSTString(num);
			}
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x0007597C File Offset: 0x00073B7C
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
				fontIndex2 = this.GetFontAtIndex(endIndex);
			}
			this._string = this.CloneStringIfRequired();
			List<UnicodeString.FormatRun> list = this._string.FormatIterator();
			ArrayList arrayList = new ArrayList();
			if (list != null)
			{
				foreach (UnicodeString.FormatRun formatRun in list)
				{
					if ((int)formatRun.CharacterPos >= startIndex && (int)formatRun.CharacterPos < endIndex)
					{
						arrayList.Add(formatRun);
					}
				}
			}
			foreach (object obj in arrayList)
			{
				UnicodeString.FormatRun r = (UnicodeString.FormatRun)obj;
				this._string.RemoveFormatRun(r);
			}
			this._string.AddFormatRun(new UnicodeString.FormatRun((short)startIndex, fontIndex));
			if (endIndex != this.Length)
			{
				this._string.AddFormatRun(new UnicodeString.FormatRun((short)endIndex, fontIndex2));
			}
			this.AddToSSTIfRequired();
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x00075AB0 File Offset: 0x00073CB0
		public void ApplyFont(int startIndex, int endIndex, IFont font)
		{
			this.ApplyFont(startIndex, endIndex, font.Index);
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x00075AC0 File Offset: 0x00073CC0
		public void ApplyFont(IFont font)
		{
			this.ApplyFont(0, this._string.CharCount, font);
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x00075AD5 File Offset: 0x00073CD5
		public void ClearFormatting()
		{
			this._string = this.CloneStringIfRequired();
			this._string.ClearFormatting();
			this.AddToSSTIfRequired();
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x00075AF4 File Offset: 0x00073CF4
		public string String
		{
			get
			{
				return this._string.String;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x00075B01 File Offset: 0x00073D01
		public UnicodeString RawUnicodeString
		{
			get
			{
				return this._string;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x00075B09 File Offset: 0x00073D09
		// (set) Token: 0x06002485 RID: 9349 RVA: 0x00075B11 File Offset: 0x00073D11
		public UnicodeString UnicodeString
		{
			get
			{
				return this.CloneStringIfRequired();
			}
			set
			{
				this._string = value;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002486 RID: 9350 RVA: 0x00075B1A File Offset: 0x00073D1A
		public int Length
		{
			get
			{
				return this._string.CharCount;
			}
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x00075B28 File Offset: 0x00073D28
		public short GetFontAtIndex(int index)
		{
			int formatRunCount = this._string.FormatRunCount;
			UnicodeString.FormatRun formatRun = null;
			for (int i = 0; i < formatRunCount; i++)
			{
				UnicodeString.FormatRun formatRun2 = this._string.GetFormatRun(i);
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

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x00075B72 File Offset: 0x00073D72
		public int NumFormattingRuns
		{
			get
			{
				return this._string.FormatRunCount;
			}
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x00075B80 File Offset: 0x00073D80
		public int GetIndexOfFormattingRun(int index)
		{
			UnicodeString.FormatRun formatRun = this._string.GetFormatRun(index);
			return (int)formatRun.CharacterPos;
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x00075BA0 File Offset: 0x00073DA0
		public short GetFontOfFormattingRun(int index)
		{
			UnicodeString.FormatRun formatRun = this._string.GetFormatRun(index);
			return formatRun.FontIndex;
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x00075BC0 File Offset: 0x00073DC0
		public int CompareTo(HSSFRichTextString other)
		{
			return this._string.CompareTo(other._string);
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x00075BD3 File Offset: 0x00073DD3
		public override bool Equals(object o)
		{
			return o is HSSFRichTextString && this._string.Equals(((HSSFRichTextString)o)._string);
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x00075BF5 File Offset: 0x00073DF5
		public override int GetHashCode()
		{
			return this._string.GetHashCode();
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00075C02 File Offset: 0x00073E02
		public override string ToString()
		{
			return this._string.ToString();
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00075C0F File Offset: 0x00073E0F
		public void ApplyFont(short fontIndex)
		{
			this.ApplyFont(0, this._string.CharCount, fontIndex);
		}

		// Token: 0x0400126F RID: 4719
		public const short NO_FONT = 0;

		// Token: 0x04001270 RID: 4720
		[NonSerialized]
		private UnicodeString _string;

		// Token: 0x04001271 RID: 4721
		private InternalWorkbook _book;

		// Token: 0x04001272 RID: 4722
		private LabelSSTRecord _record;
	}
}
