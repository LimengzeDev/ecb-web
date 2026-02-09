using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000537 RID: 1335
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.WebParts.EditorPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class EditorPart : Part
	{
		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x000E1D24 File Offset: 0x000DFF24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool Display
		{
			get
			{
				return base.DesignMode || (this.WebPartToEdit != null && !(this.WebPartToEdit is ProxyWebPart) && (this.WebPartToEdit.AllowEdit || !this.WebPartToEdit.IsShared || this.WebPartManager == null || this.WebPartManager.Personalization.Scope != PersonalizationScope.User));
			}
		}

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06004433 RID: 17459 RVA: 0x000E1D8C File Offset: 0x000DFF8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DisplayTitle
		{
			get
			{
				string text = this.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = SR.GetString("Part_Untitled");
				}
				return text;
			}
		}

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x000E1DB4 File Offset: 0x000DFFB4
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06004435 RID: 17461 RVA: 0x000E1DBC File Offset: 0x000DFFBC
		protected WebPart WebPartToEdit
		{
			get
			{
				return this._webPartToEdit;
			}
		}

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x000E1DC4 File Offset: 0x000DFFC4
		protected EditorZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		// Token: 0x06004437 RID: 17463
		public abstract bool ApplyChanges();

		// Token: 0x06004438 RID: 17464 RVA: 0x000E1DCC File Offset: 0x000DFFCC
		internal string CreateErrorMessage(string exceptionMessage)
		{
			if (this.Context != null && this.Context.IsCustomErrorEnabled)
			{
				return SR.GetString("EditorPart_ErrorSettingProperty");
			}
			return SR.GetString("EditorPart_ErrorSettingPropertyWithExceptionMessage", new object[]
			{
				exceptionMessage
			});
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x000E1E04 File Offset: 0x000E0004
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary dictionary = new HybridDictionary(1);
			dictionary["Zone"] = this.Zone;
			return dictionary;
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x000E1E2A File Offset: 0x000E002A
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Zone == null)
			{
				throw new InvalidOperationException(SR.GetString("EditorPart_MustBeInZone", new object[]
				{
					this.ID
				}));
			}
			if (!this.Display)
			{
				this.Visible = false;
			}
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x000E1E69 File Offset: 0x000E0069
		private void RenderDisplayName(HtmlTextWriter writer, string displayName, string associatedClientID)
		{
			if (this.Zone != null)
			{
				this.Zone.LabelStyle.AddAttributesToRender(writer, this);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.For, associatedClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.WriteEncodedText(displayName);
			writer.RenderEndTag();
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x000E1EA4 File Offset: 0x000E00A4
		internal void RenderPropertyEditors(HtmlTextWriter writer, string[] propertyDisplayNames, string[] propertyDescriptions, WebControl[] propertyEditors, string[] errorMessages)
		{
			if (propertyDisplayNames.Length == 0)
			{
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "4");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			for (int i = 0; i < propertyDisplayNames.Length; i++)
			{
				WebControl webControl = propertyEditors[i];
				if (this.Zone != null && !this.Zone.EditUIStyle.IsEmpty)
				{
					webControl.ApplyStyle(this.Zone.EditUIStyle);
				}
				string value = (propertyDescriptions != null) ? propertyDescriptions[i] : null;
				if (!string.IsNullOrEmpty(value))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Title, value);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (webControl is CheckBox)
				{
					webControl.RenderControl(writer);
					writer.Write("&nbsp;");
					this.RenderDisplayName(writer, propertyDisplayNames[i], webControl.ClientID);
				}
				else
				{
					CompositeControl compositeControl = webControl as CompositeControl;
					string clientID;
					if (compositeControl != null)
					{
						clientID = compositeControl.Controls[0].ClientID;
					}
					else
					{
						clientID = webControl.ClientID;
					}
					this.RenderDisplayName(writer, propertyDisplayNames[i] + ":", clientID);
					writer.WriteBreak();
					writer.WriteLine();
					webControl.RenderControl(writer);
				}
				writer.WriteBreak();
				writer.WriteLine();
				string text = errorMessages[i];
				if (!string.IsNullOrEmpty(text))
				{
					if (this.Zone != null && !this.Zone.ErrorStyle.IsEmpty)
					{
						this.Zone.ErrorStyle.AddAttributesToRender(writer, this);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.WriteEncodedText(text);
					writer.RenderEndTag();
					writer.WriteBreak();
					writer.WriteLine();
				}
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x000E203C File Offset: 0x000E023C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["Zone"];
				if (obj != null)
				{
					this.SetZone((EditorZoneBase)obj);
				}
			}
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x000E2067 File Offset: 0x000E0267
		internal void SetWebPartToEdit(WebPart webPartToEdit)
		{
			this._webPartToEdit = webPartToEdit;
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x000E2070 File Offset: 0x000E0270
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x000E2079 File Offset: 0x000E0279
		internal void SetZone(EditorZoneBase zone)
		{
			this._zone = zone;
		}

		// Token: 0x06004441 RID: 17473
		public abstract void SyncChanges();

		// Token: 0x0400261D RID: 9757
		private WebPart _webPartToEdit;

		// Token: 0x0400261E RID: 9758
		private WebPartManager _webPartManager;

		// Token: 0x0400261F RID: 9759
		private EditorZoneBase _zone;
	}
}
