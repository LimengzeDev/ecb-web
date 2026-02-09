using System;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200032A RID: 810
	internal class SelectedPathEditor : FolderNameEditor
	{
		// Token: 0x06001FEB RID: 8171 RVA: 0x000C1361 File Offset: 0x000BF561
		protected override void InitializeDialog(FolderNameEditor.FolderBrowser folderBrowser)
		{
			folderBrowser.Description = SR.GetString("SelectedPathEditorLabel");
		}
	}
}
