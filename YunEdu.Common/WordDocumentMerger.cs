using System;
using System.IO;
using System.Reflection;
using Microsoft.Office.Interop.Word;

namespace YunEdu.Common
{
	// Token: 0x02000021 RID: 33
	public class WordDocumentMerger
	{
		// Token: 0x06000117 RID: 279 RVA: 0x0000D564 File Offset: 0x0000C564
		public WordDocumentMerger()
		{
			this.objApp = new ApplicationClass();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000D590 File Offset: 0x0000C590
		private void Open(string tempDoc)
		{
			object obj = tempDoc;
			object value = Missing.Value;
			this.objDocLast = this.objApp.Documents.Open(ref obj, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value);
			this.objDocLast.Activate();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000D5E8 File Offset: 0x0000C5E8
		private void SaveAs(string outDoc)
		{
			object value = Missing.Value;
			object obj = outDoc;
			this.objDocLast.SaveAs(ref obj, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000D62C File Offset: 0x0000C62C
		public void CopyMerge(string tempDoc, string[] arrCopies, string outDoc)
		{
			object value = Missing.Value;
			object obj = false;
			object obj2 = WdMergeTarget.wdMergeTargetSelected;
			object obj3 = WdUseFormattingFrom.wdFormattingFromSelected;
			try
			{
				this.Open(tempDoc);
				foreach (string fileName in arrCopies)
				{
					this.objDocLast.Merge(fileName, ref obj2, ref value, ref obj3, ref value);
					this.objDocBeforeLast = this.objDocLast;
					this.objDocLast = this.objApp.ActiveDocument;
					bool flag = this.objDocBeforeLast != null;
					if (flag)
					{
						this.objDocBeforeLast.Close(ref obj, ref value, ref value);
					}
				}
				this.SaveAs(outDoc);
				foreach (object obj4 in this.objApp.Documents)
				{
					Document document = (Document)obj4;
					document.Close(ref obj, ref value, ref value);
				}
			}
			finally
			{
				this.objApp.Quit(ref value, ref value, ref value);
				this.objApp = null;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000D76C File Offset: 0x0000C76C
		public void CopyMerge(string tempDoc, string strCopyFolder, string outDoc)
		{
			string[] files = Directory.GetFiles(strCopyFolder);
			this.CopyMerge(tempDoc, files, outDoc);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000D78C File Offset: 0x0000C78C
		public void InsertMerge(string tempDoc, string[] arrCopies, string outDoc)
		{
			object value = Missing.Value;
			object obj = false;
			object obj2 = false;
			object obj3 = false;
			object obj4 = false;
			try
			{
				this.Open(tempDoc);
				foreach (string fileName in arrCopies)
				{
					this.objApp.Selection.InsertFile(fileName, ref value, ref obj2, ref obj3, ref obj4);
				}
				this.SaveAs(outDoc);
				foreach (object obj5 in this.objApp.Documents)
				{
					Document document = (Document)obj5;
					document.Close(ref obj, ref value, ref value);
				}
			}
			finally
			{
				this.objApp.Quit(ref value, ref value, ref value);
				this.objApp = null;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000D898 File Offset: 0x0000C898
		public void InsertMerge(string tempDoc, string strCopyFolder, string outDoc)
		{
			string[] files = Directory.GetFiles(strCopyFolder);
			this.InsertMerge(tempDoc, files, outDoc);
		}

		// Token: 0x04000041 RID: 65
		private ApplicationClass objApp = null;

		// Token: 0x04000042 RID: 66
		private Document objDocLast = null;

		// Token: 0x04000043 RID: 67
		private Document objDocBeforeLast = null;
	}
}
