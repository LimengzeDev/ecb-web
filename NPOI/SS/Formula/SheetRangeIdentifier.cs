using System;
using System.Text;

namespace NPOI.SS.Formula
{
	// Token: 0x020000D7 RID: 215
	public class SheetRangeIdentifier : SheetIdentifier
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00012A6A File Offset: 0x00010C6A
		public SheetRangeIdentifier(string bookName, NameIdentifier firstSheetIdentifier, NameIdentifier lastSheetIdentifier) : base(bookName, firstSheetIdentifier)
		{
			this._lastSheetIdentifier = lastSheetIdentifier;
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00012A7B File Offset: 0x00010C7B
		public NameIdentifier FirstSheetIdentifier
		{
			get
			{
				return base.SheetId;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00012A83 File Offset: 0x00010C83
		public NameIdentifier LastSheetIdentifier
		{
			get
			{
				return this._lastSheetIdentifier;
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00012A8C File Offset: 0x00010C8C
		protected override void AsFormulaString(StringBuilder sb)
		{
			base.AsFormulaString(sb);
			sb.Append(':');
			if (this._lastSheetIdentifier.IsQuoted)
			{
				sb.Append("'").Append(this._lastSheetIdentifier.Name).Append("'");
				return;
			}
			sb.Append(this._lastSheetIdentifier.Name);
		}

		// Token: 0x040003A1 RID: 929
		public NameIdentifier _lastSheetIdentifier;
	}
}
