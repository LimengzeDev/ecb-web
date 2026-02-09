using System;
using System.Text.RegularExpressions;
using System.Web;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x0200001C RID: 28
	internal class QuickUploadCommandHandler : FileUploadCommandHandler
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000648C File Offset: 0x0000548C
		protected override string GetJavaScriptCode(int errorNumber, string fileName, string fileUrl)
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = request.QueryString["CKEditor"];
			string text2 = request.QueryString["CKEditorFuncNum"];
			string text3 = "";
			string result;
			if (text == null || text2 == null)
			{
				if (errorNumber != 0 && errorNumber != 201 && errorNumber != 207)
				{
					result = "window.parent.OnUploadCompleted(" + errorNumber + ") ;";
				}
				else
				{
					result = string.Concat(new object[]
					{
						"window.parent.OnUploadCompleted(",
						errorNumber,
						",'",
						fileUrl.Replace("'", "\\'"),
						"','",
						fileName.Replace("'", "\\'"),
						"') ;"
					});
				}
			}
			else
			{
				text2 = Regex.Replace(text2, "[^0-9]", "", RegexOptions.None);
				if (errorNumber > 0)
				{
					text3 = Lang.getErrorMessage(errorNumber).Replace("%1", fileName);
					if (errorNumber != 201)
					{
						fileUrl = "";
					}
				}
				result = string.Concat(new string[]
				{
					"window.parent.CKEDITOR.tools.callFunction(",
					text2,
					",'",
					fileUrl.Replace("'", "\\'"),
					"','",
					text3.Replace("'", "\\'"),
					"') ;"
				});
			}
			return result;
		}
	}
}
