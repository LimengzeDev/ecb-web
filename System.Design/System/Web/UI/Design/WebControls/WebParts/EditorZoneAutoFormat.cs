using System;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	// Token: 0x0200014B RID: 331
	internal sealed class EditorZoneAutoFormat : ReflectionBasedAutoFormat
	{
		// Token: 0x06000BBF RID: 3007 RVA: 0x0004B0D2 File Offset: 0x000492D2
		public EditorZoneAutoFormat(string schemeName, string schemes) : base(schemeName, schemes)
		{
			base.Style.Height = 275;
			base.Style.Width = 300;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0004B108 File Offset: 0x00049308
		public override Control GetPreviewControl(Control runtimeControl)
		{
			EditorZone editorZone = (EditorZone)base.GetPreviewControl(runtimeControl);
			if (editorZone != null && editorZone.EditorParts.Count == 0)
			{
				editorZone.ZoneTemplate = new EditorZoneAutoFormat.AutoFormatTemplate();
			}
			editorZone.ID = "AutoFormatPreviewControl";
			return editorZone;
		}

		// Token: 0x04000710 RID: 1808
		internal const string PreviewControlID = "AutoFormatPreviewControl";

		// Token: 0x0200045D RID: 1117
		private sealed class AutoFormatTemplate : ITemplate
		{
			// Token: 0x06002985 RID: 10629 RVA: 0x000FAA34 File Offset: 0x000F8C34
			public void InstantiateIn(Control container)
			{
				LayoutEditorPart layoutEditorPart = new LayoutEditorPart();
				layoutEditorPart.ID = "LayoutEditorPart";
				container.Controls.Add(layoutEditorPart);
			}
		}
	}
}
