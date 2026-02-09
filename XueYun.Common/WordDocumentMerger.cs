using System;
using System.IO;
using System.Reflection;
using Microsoft.Office.Interop.Word;

namespace XueYun.Common
{
	// Token: 0x0200001A RID: 26
	public class WordDocumentMerger
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00005B98 File Offset: 0x00003D98
		public WordDocumentMerger()
		{
			this.objApp = new ApplicationClass();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005BC4 File Offset: 0x00003DC4
		private void Open(string tempDoc)
		{
			object obj = tempDoc;
			object value = Missing.Value;
			this.objDocLast = this.objApp.Documents.Open(ref obj, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value);
			this.objDocLast.Activate();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00005C1C File Offset: 0x00003E1C
		private void SaveAs(string outDoc)
		{
			object value = Missing.Value;
			object obj = outDoc;
			this.objDocLast.SaveAs(ref obj, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value, ref value);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00005C60 File Offset: 0x00003E60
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
					if (this.objDocBeforeLast != null)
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

		// Token: 0x06000077 RID: 119 RVA: 0x00005DB4 File Offset: 0x00003FB4
		public void CopyMerge(string tempDoc, string strCopyFolder, string outDoc)
		{
			string[] files = Directory.GetFiles(strCopyFolder);
			this.CopyMerge(tempDoc, files, outDoc);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005DD4 File Offset: 0x00003FD4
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

		// Token: 0x06000079 RID: 121 RVA: 0x00005EF4 File Offset: 0x000040F4
		public void InsertMerge(string tempDoc, string strCopyFolder, string outDoc)
		{
			string[] files = Directory.GetFiles(strCopyFolder);
			this.InsertMerge(tempDoc, files, outDoc);
		}

		// Token: 0x04000081 RID: 129
		private ApplicationClass objApp = null;

		// Token: 0x04000082 RID: 130
		private Document objDocLast = null;

		// Token: 0x04000083 RID: 131
		private Document objDocBeforeLast = null;
	}
}
