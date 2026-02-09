using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200053C RID: 1340
	[ToolboxItem(false)]
	public class ErrorWebPart : ProxyWebPart, ITrackingPersonalizable
	{
		// Token: 0x0600447B RID: 17531 RVA: 0x000E2ED4 File Offset: 0x000E10D4
		public ErrorWebPart(string originalID, string originalTypeName, string originalPath, string genericWebPartID) : base(originalID, originalTypeName, originalPath, genericWebPartID)
		{
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x0600447C RID: 17532 RVA: 0x000E2EE1 File Offset: 0x000E10E1
		// (set) Token: 0x0600447D RID: 17533 RVA: 0x000E2EF7 File Offset: 0x000E10F7
		public string ErrorMessage
		{
			get
			{
				if (this._errorMessage == null)
				{
					return string.Empty;
				}
				return this._errorMessage;
			}
			set
			{
				this._errorMessage = value;
			}
		}

		// Token: 0x0600447E RID: 17534 RVA: 0x000E2F00 File Offset: 0x000E1100
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			WebPartZoneBase zone = base.Zone;
			if (zone != null && !zone.ErrorStyle.IsEmpty)
			{
				zone.ErrorStyle.AddAttributesToRender(writer, this);
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x000E2F38 File Offset: 0x000E1138
		protected virtual void EndLoadPersonalization()
		{
			this.AllowEdit = false;
			this.ChromeState = PartChromeState.Normal;
			this.Hidden = false;
			this.AllowHide = false;
			this.AllowMinimize = false;
			this.ExportMode = WebPartExportMode.None;
			this.AuthorizationFilter = string.Empty;
		}

		// Token: 0x06004480 RID: 17536 RVA: 0x000E2F70 File Offset: 0x000E1170
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string errorMessage = this.ErrorMessage;
			if (!string.IsNullOrEmpty(errorMessage))
			{
				writer.WriteEncodedText(SR.GetString("ErrorWebPart_ErrorText", new object[]
				{
					errorMessage
				}));
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06004481 RID: 17537 RVA: 0x000098C3 File Offset: 0x00007AC3
		bool ITrackingPersonalizable.TracksChanges
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004482 RID: 17538 RVA: 0x00003A85 File Offset: 0x00001C85
		void ITrackingPersonalizable.BeginLoad()
		{
		}

		// Token: 0x06004483 RID: 17539 RVA: 0x00003A85 File Offset: 0x00001C85
		void ITrackingPersonalizable.BeginSave()
		{
		}

		// Token: 0x06004484 RID: 17540 RVA: 0x000E2FA6 File Offset: 0x000E11A6
		void ITrackingPersonalizable.EndLoad()
		{
			this.EndLoadPersonalization();
		}

		// Token: 0x06004485 RID: 17541 RVA: 0x00003A85 File Offset: 0x00001C85
		void ITrackingPersonalizable.EndSave()
		{
		}

		// Token: 0x04002633 RID: 9779
		private string _errorMessage;
	}
}
