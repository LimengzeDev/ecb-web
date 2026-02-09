using System;
using System.Text;

namespace NPOI.SS.Formula
{
	// Token: 0x020000D5 RID: 213
	public class SheetIdentifier
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x0001279F File Offset: 0x0001099F
		public SheetIdentifier(string bookName, NameIdentifier sheetIdentifier)
		{
			this._bookName = bookName;
			this._sheetIdentifier = sheetIdentifier;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x000127B5 File Offset: 0x000109B5
		public string BookName
		{
			get
			{
				return this._bookName;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x000127BD File Offset: 0x000109BD
		public NameIdentifier SheetId
		{
			get
			{
				return this._sheetIdentifier;
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000127C8 File Offset: 0x000109C8
		protected virtual void AsFormulaString(StringBuilder sb)
		{
			if (this._bookName != null)
			{
				sb.Append(" [").Append(this._sheetIdentifier.Name).Append("]");
			}
			if (this._sheetIdentifier.IsQuoted)
			{
				sb.Append("'").Append(this._sheetIdentifier.Name).Append("'");
				return;
			}
			sb.Append(this._sheetIdentifier.Name);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001284C File Offset: 0x00010A4C
		public string AsFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			this.AsFormulaString(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00012870 File Offset: 0x00010A70
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			this.AsFormulaString(stringBuilder);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0400039C RID: 924
		public string _bookName;

		// Token: 0x0400039D RID: 925
		public NameIdentifier _sheetIdentifier;
	}
}
