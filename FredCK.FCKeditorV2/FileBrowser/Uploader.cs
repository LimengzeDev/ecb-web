using System;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x02000005 RID: 5
	public class Uploader : FileWorkerBase
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002D40 File Offset: 0x00001D40
		protected override void OnLoad(EventArgs e)
		{
			this.Config.LoadConfig();
			if (!this.Config.Enabled)
			{
				base.SendFileUploadResponse(1, true, "", "", "您是普通用户,没有文件上传功能!");
				return;
			}
			string text = base.Request.QueryString["Type"];
			if (text == null)
			{
				base.SendFileUploadResponse(1, true, "", "", "Invalid request.");
				return;
			}
			if (!this.Config.CheckIsTypeAllowed(text))
			{
				base.SendFileUploadResponse(1, true, "", "", "Invalid resource type specified.");
				return;
			}
			base.FileUpload(text, "/", true);
		}
	}
}
