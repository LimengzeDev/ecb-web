using System;
using System.IO;
using System.Reflection;
using Microsoft.Office.Interop.Word;

namespace YunEdu.Common
{
	// Token: 0x02000020 RID: 32
	public class DataToWord
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x0000CD5C File Offset: 0x0000BD5C
		public object CreateWordApplication()
		{
			return new ApplicationClass();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000CD78 File Offset: 0x0000BD78
		public object CreateWordDoc(object fileName, object wordApplication, bool isReadonly)
		{
			Document result = null;
			Application application = null;
			bool flag = wordApplication != null;
			if (flag)
			{
				application = (wordApplication as ApplicationClass);
			}
			bool flag2 = File.Exists(fileName.ToString()) && application != null;
			if (flag2)
			{
				object obj = isReadonly;
				object obj2 = true;
				object value = Missing.Value;
				result = application.Documents.Open(ref fileName, ref value, ref obj, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref obj2, ref value, ref value, ref value, ref value);
			}
			return result;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000CE00 File Offset: 0x0000BE00
		public bool CloseWordDoc(object wordDocument, bool canSaveChange)
		{
			bool result = false;
			bool flag = wordDocument != null;
			if (flag)
			{
				object value = Missing.Value;
				object obj = null;
				if (canSaveChange)
				{
					obj = WdSaveOptions.wdSaveChanges;
				}
				else
				{
					obj = WdSaveOptions.wdDoNotSaveChanges;
				}
				Document document = wordDocument as Document;
				document.Close(ref obj, ref value, ref value);
				result = true;
			}
			return result;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000CE5C File Offset: 0x0000BE5C
		public DataToWord(string template, string newWord)
		{
			bool flag = template.Trim() != "";
			if (flag)
			{
				this._template = template;
			}
			else
			{
				this._template = this.defaultV;
			}
			this._newWord = newWord;
			this.wordApp = new ApplicationClass();
			this.documentType = WdDocumentType.wdTypeDocument;
			this._wordDocument = this.wordApp.Documents.Add(ref this._template, ref this.defaultV, ref this.documentType, ref this.defaultV);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000CF0D File Offset: 0x0000BF0D
		public DataToWord()
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000CF3A File Offset: 0x0000BF3A
		public void ActiveDocument()
		{
			this._wordDocument.Activate();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000CF49 File Offset: 0x0000BF49
		public void SetLinesPage(int size)
		{
			this.wordApp.ActiveDocument.PageSetup.LinesPage = 40f;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000CF68 File Offset: 0x0000BF68
		public void SetBookMark(string markName, string markValue)
		{
			object obj = markName;
			try
			{
				this._wordDocument.Bookmarks[ref obj].Range.Text = markValue;
			}
			catch
			{
				throw new Exception(markName + "未找到!!");
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000CFC0 File Offset: 0x0000BFC0
		public void SetPageHeader(string context)
		{
			this.wordApp.ActiveWindow.View.Type = WdViewType.wdOutlineView;
			this.wordApp.ActiveWindow.View.SeekView = WdSeekView.wdSeekPrimaryHeader;
			this.wordApp.ActiveWindow.ActivePane.Selection.InsertAfter(context);
			this.wordApp.Selection.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
			this.wordApp.ActiveWindow.View.SeekView = WdSeekView.wdSeekMainDocument;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000D046 File Offset: 0x0000C046
		public void SetParagraphLineSpacing(float fLineSpacing)
		{
			this.wordApp.Selection.ParagraphFormat.LineSpacing = fLineSpacing;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000D060 File Offset: 0x0000C060
		public void InsertText(string context, int fontSize, WdColor fontColor, int fontBold, string familyName, WdParagraphAlignment align)
		{
			this.wordApp.Application.Selection.Font.Size = (float)fontSize;
			this.wordApp.Application.Selection.Font.Bold = fontBold;
			this.wordApp.Application.Selection.Font.Color = fontColor;
			this.wordApp.Selection.Font.Name = familyName;
			this.wordApp.Application.Selection.ParagraphFormat.Alignment = align;
			this.wordApp.Application.Selection.TypeText(context);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000D110 File Offset: 0x0000C110
		public void ToNextPage()
		{
			object obj = WdBreakType.wdPageBreak;
			this.wordApp.Selection.InsertBreak(ref obj);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000D138 File Offset: 0x0000C138
		public void CollapseTable(int tbcount, object dirction)
		{
			this._wordDocument.Tables[tbcount].Range.Select();
			this._wordDocument.Application.Selection.Collapse(ref dirction);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000D170 File Offset: 0x0000C170
		public void MoveCell(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdCell;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000D1A4 File Offset: 0x0000C1A4
		public void MoveTable(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdTable;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000D1D8 File Offset: 0x0000C1D8
		public void MoveParagraph(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdParagraph;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000D20C File Offset: 0x0000C20C
		public void MoveRow(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdLine;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000D240 File Offset: 0x0000C240
		public void MoveCharacter(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdCharacter;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000D271 File Offset: 0x0000C271
		public void ToNextParagraph()
		{
			this.wordApp.Selection.TypeParagraph();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000D271 File Offset: 0x0000C271
		public void ToNextLine()
		{
			this.wordApp.Selection.TypeParagraph();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000D288 File Offset: 0x0000C288
		public void InsertPicture(string picture)
		{
			this.wordApp.Selection.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
			this.wordApp.Application.Selection.InlineShapes.AddPicture(picture, ref this.defaultV, ref this.defaultV, ref this.defaultV);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000D2DC File Offset: 0x0000C2DC
		public Table CreatTable(int rowNum, int cellNum)
		{
			return this._wordDocument.Tables.Add(this.wordApp.Selection.Range, rowNum, cellNum, ref this.defaultV, ref this.defaultV);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000D31C File Offset: 0x0000C31C
		public void SetColumnWidth(float[] widths, Table tb)
		{
			bool flag = widths.Length != 0;
			if (flag)
			{
				int num = widths.Length;
				for (int i = 0; i < num; i++)
				{
					tb.Columns[i].Width = widths[i];
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000D360 File Offset: 0x0000C360
		public void MergeColumn(Table tb, Cell[] cells)
		{
			bool flag = cells.Length > 1;
			if (flag)
			{
				Cell cell = cells[0];
				int num = cells.Length;
				for (int i = 1; i < num; i++)
				{
					cell.Merge(cells[i]);
				}
			}
			this.wordApp.Selection.Cells.VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000D3B7 File Offset: 0x0000C3B7
		public void MergeColumn(Cell startCell, Cell endCell)
		{
			startCell.Merge(endCell);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000D3C2 File Offset: 0x0000C3C2
		public void SetCellValue(Cell _c, string v, WdParagraphAlignment align)
		{
			this.wordApp.Selection.ParagraphFormat.Alignment = align;
			_c.Range.Text = v;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000D3EC File Offset: 0x0000C3EC
		public void GotoEnd()
		{
			object obj = this._wordDocument.Content.End - 1;
			Range range = this._wordDocument.Range(ref obj, ref obj);
			range.Select();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000D42C File Offset: 0x0000C42C
		public void SaveAsWord()
		{
			object obj = WdSaveOptions.wdDoNotSaveChanges;
			try
			{
				object obj2 = WdSaveFormat.wdFormatRTF;
				this._wordDocument.SaveAs(ref this._newWord, ref obj2, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV, ref this.defaultV);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
			finally
			{
				this.disponse();
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000D4EC File Offset: 0x0000C4EC
		private void disponse()
		{
			object missing = Type.Missing;
			object obj = WdSaveOptions.wdDoNotSaveChanges;
			this._wordDocument.Close(ref obj, ref missing, ref missing);
			this.wordApp.Application.Quit(ref this.defaultV, ref this.defaultV, ref this.defaultV);
			this._wordDocument = null;
			this.wordApp = null;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000D54C File Offset: 0x0000C54C
		public Document WordDocument
		{
			get
			{
				return this._wordDocument;
			}
		}

		// Token: 0x04000039 RID: 57
		private object _template;

		// Token: 0x0400003A RID: 58
		private object _newWord;

		// Token: 0x0400003B RID: 59
		private Application wordApp;

		// Token: 0x0400003C RID: 60
		private Document _wordDocument;

		// Token: 0x0400003D RID: 61
		private object defaultV = Missing.Value;

		// Token: 0x0400003E RID: 62
		private object documentType;

		// Token: 0x0400003F RID: 63
		private object oTrue = true;

		// Token: 0x04000040 RID: 64
		private object oFalse = false;
	}
}
