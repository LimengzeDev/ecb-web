using System;
using System.IO;
using System.Reflection;
using Microsoft.Office.Interop.Word;

namespace XueYun.Common
{
	// Token: 0x02000019 RID: 25
	public class DataToWord
	{
		// Token: 0x06000055 RID: 85 RVA: 0x0000536C File Offset: 0x0000356C
		public object CreateWordApplication()
		{
			return new ApplicationClass();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00005388 File Offset: 0x00003588
		public object CreateWordDoc(object fileName, object wordApplication, bool isReadonly)
		{
			Document result = null;
			Application application = null;
			if (wordApplication != null)
			{
				application = (wordApplication as ApplicationClass);
			}
			if (File.Exists(fileName.ToString()) && application != null)
			{
				object obj = isReadonly;
				object obj2 = true;
				object value = Missing.Value;
				result = application.Documents.Open(ref fileName, ref value, ref obj, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref obj2, ref value, ref value, ref value, ref value);
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00005414 File Offset: 0x00003614
		public bool CloseWordDoc(object wordDocument, bool canSaveChange)
		{
			bool result = false;
			if (wordDocument != null)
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

		// Token: 0x06000058 RID: 88 RVA: 0x00005474 File Offset: 0x00003674
		public DataToWord(string template, string newWord)
		{
			if (template.Trim() != "")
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

		// Token: 0x06000059 RID: 89 RVA: 0x00005529 File Offset: 0x00003729
		public DataToWord()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005557 File Offset: 0x00003757
		public void ActiveDocument()
		{
			this._wordDocument.Activate();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005566 File Offset: 0x00003766
		public void SetLinesPage(int size)
		{
			this.wordApp.ActiveDocument.PageSetup.LinesPage = 40f;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005584 File Offset: 0x00003784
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

		// Token: 0x0600005D RID: 93 RVA: 0x000055DC File Offset: 0x000037DC
		public void SetPageHeader(string context)
		{
			this.wordApp.ActiveWindow.View.Type = WdViewType.wdOutlineView;
			this.wordApp.ActiveWindow.View.SeekView = WdSeekView.wdSeekPrimaryHeader;
			this.wordApp.ActiveWindow.ActivePane.Selection.InsertAfter(context);
			this.wordApp.Selection.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
			this.wordApp.ActiveWindow.View.SeekView = WdSeekView.wdSeekMainDocument;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005662 File Offset: 0x00003862
		public void SetParagraphLineSpacing(float fLineSpacing)
		{
			this.wordApp.Selection.ParagraphFormat.LineSpacing = fLineSpacing;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000567C File Offset: 0x0000387C
		public void InsertText(string context, int fontSize, WdColor fontColor, int fontBold, string familyName, WdParagraphAlignment align)
		{
			this.wordApp.Application.Selection.Font.Size = (float)fontSize;
			this.wordApp.Application.Selection.Font.Bold = fontBold;
			this.wordApp.Application.Selection.Font.Color = fontColor;
			this.wordApp.Selection.Font.Name = familyName;
			this.wordApp.Application.Selection.ParagraphFormat.Alignment = align;
			this.wordApp.Application.Selection.TypeText(context);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000572C File Offset: 0x0000392C
		public void ToNextPage()
		{
			object obj = WdBreakType.wdPageBreak;
			this.wordApp.Selection.InsertBreak(ref obj);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005754 File Offset: 0x00003954
		public void CollapseTable(int tbcount, object dirction)
		{
			this._wordDocument.Tables[tbcount].Range.Select();
			this._wordDocument.Application.Selection.Collapse(ref dirction);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000578C File Offset: 0x0000398C
		public void MoveCell(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdCell;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000057C0 File Offset: 0x000039C0
		public void MoveTable(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdTable;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000057F4 File Offset: 0x000039F4
		public void MoveParagraph(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdParagraph;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005828 File Offset: 0x00003A28
		public void MoveRow(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdLine;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000585C File Offset: 0x00003A5C
		public void MoveCharacter(int count)
		{
			object obj = count;
			object obj2 = WdUnits.wdCharacter;
			this.wordApp.Selection.Move(ref obj2, ref obj);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000588D File Offset: 0x00003A8D
		public void ToNextParagraph()
		{
			this.wordApp.Selection.TypeParagraph();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000058A1 File Offset: 0x00003AA1
		public void ToNextLine()
		{
			this.wordApp.Selection.TypeParagraph();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000058B8 File Offset: 0x00003AB8
		public void InsertPicture(string picture)
		{
			this.wordApp.Selection.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
			this.wordApp.Application.Selection.InlineShapes.AddPicture(picture, ref this.defaultV, ref this.defaultV, ref this.defaultV);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000590C File Offset: 0x00003B0C
		public Table CreatTable(int rowNum, int cellNum)
		{
			return this._wordDocument.Tables.Add(this.wordApp.Selection.Range, rowNum, cellNum, ref this.defaultV, ref this.defaultV);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000594C File Offset: 0x00003B4C
		public void SetColumnWidth(float[] widths, Table tb)
		{
			if (widths.Length > 0)
			{
				int num = widths.Length;
				for (int i = 0; i < num; i++)
				{
					tb.Columns[i].Width = widths[i];
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00005994 File Offset: 0x00003B94
		public void MergeColumn(Table tb, Cell[] cells)
		{
			if (cells.Length > 1)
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

		// Token: 0x0600006D RID: 109 RVA: 0x000059EC File Offset: 0x00003BEC
		public void MergeColumn(Cell startCell, Cell endCell)
		{
			startCell.Merge(endCell);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000059F7 File Offset: 0x00003BF7
		public void SetCellValue(Cell _c, string v, WdParagraphAlignment align)
		{
			this.wordApp.Selection.ParagraphFormat.Alignment = align;
			_c.Range.Text = v;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00005A20 File Offset: 0x00003C20
		public void GotoEnd()
		{
			object obj = this._wordDocument.Content.End - 1;
			Range range = this._wordDocument.Range(ref obj, ref obj);
			range.Select();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005A60 File Offset: 0x00003C60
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

		// Token: 0x06000071 RID: 113 RVA: 0x00005B20 File Offset: 0x00003D20
		private void disponse()
		{
			object missing = Type.Missing;
			object obj = WdSaveOptions.wdDoNotSaveChanges;
			this._wordDocument.Close(ref obj, ref missing, ref missing);
			this.wordApp.Application.Quit(ref this.defaultV, ref this.defaultV, ref this.defaultV);
			this._wordDocument = null;
			this.wordApp = null;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00005B80 File Offset: 0x00003D80
		public Document WordDocument
		{
			get
			{
				return this._wordDocument;
			}
		}

		// Token: 0x04000079 RID: 121
		private object _template;

		// Token: 0x0400007A RID: 122
		private object _newWord;

		// Token: 0x0400007B RID: 123
		private Application wordApp;

		// Token: 0x0400007C RID: 124
		private Document _wordDocument;

		// Token: 0x0400007D RID: 125
		private object defaultV = Missing.Value;

		// Token: 0x0400007E RID: 126
		private object documentType;

		// Token: 0x0400007F RID: 127
		private object oTrue = true;

		// Token: 0x04000080 RID: 128
		private object oFalse = false;
	}
}
