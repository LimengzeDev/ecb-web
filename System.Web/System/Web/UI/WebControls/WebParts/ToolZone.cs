using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200056E RID: 1390
	public abstract class ToolZone : WebZone, IPostBackEventHandler
	{
		// Token: 0x0600467F RID: 18047 RVA: 0x000E90C8 File Offset: 0x000E72C8
		protected ToolZone(ICollection associatedDisplayModes)
		{
			if (associatedDisplayModes == null || associatedDisplayModes.Count == 0)
			{
				throw new ArgumentNullException("associatedDisplayModes");
			}
			this._associatedDisplayModes = new WebPartDisplayModeCollection();
			foreach (object obj in associatedDisplayModes)
			{
				WebPartDisplayMode value = (WebPartDisplayMode)obj;
				this._associatedDisplayModes.Add(value);
			}
			this._associatedDisplayModes.SetReadOnly("ToolZone_DisplayModesReadOnly");
		}

		// Token: 0x06004680 RID: 18048 RVA: 0x000E915C File Offset: 0x000E735C
		protected ToolZone(WebPartDisplayMode associatedDisplayMode)
		{
			if (associatedDisplayMode == null)
			{
				throw new ArgumentNullException("associatedDisplayMode");
			}
			this._associatedDisplayModes = new WebPartDisplayModeCollection();
			this._associatedDisplayModes.Add(associatedDisplayMode);
			this._associatedDisplayModes.SetReadOnly("ToolZone_DisplayModesReadOnly");
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x000E919A File Offset: 0x000E739A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartDisplayModeCollection AssociatedDisplayModes
		{
			get
			{
				return this._associatedDisplayModes;
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x06004682 RID: 18050 RVA: 0x000E91A4 File Offset: 0x000E73A4
		protected virtual bool Display
		{
			get
			{
				if (base.WebPartManager != null)
				{
					WebPartDisplayModeCollection associatedDisplayModes = this.AssociatedDisplayModes;
					if (associatedDisplayModes != null)
					{
						return associatedDisplayModes.Contains(base.WebPartManager.DisplayMode);
					}
				}
				return false;
			}
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x06004683 RID: 18051 RVA: 0x000E91D6 File Offset: 0x000E73D6
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_EditUIStyle")]
		public Style EditUIStyle
		{
			get
			{
				if (this._editUIStyle == null)
				{
					this._editUIStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._editUIStyle).TrackViewState();
					}
				}
				return this._editUIStyle;
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x000E9204 File Offset: 0x000E7404
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("ToolZone_HeaderCloseVerb")]
		public virtual WebPartVerb HeaderCloseVerb
		{
			get
			{
				if (this._headerCloseVerb == null)
				{
					this._headerCloseVerb = new WebPartHeaderCloseVerb();
					this._headerCloseVerb.EventArgument = "headerClose";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerCloseVerb).TrackViewState();
					}
				}
				return this._headerCloseVerb;
			}
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x06004685 RID: 18053 RVA: 0x000E9242 File Offset: 0x000E7442
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_HeaderVerbStyle")]
		public Style HeaderVerbStyle
		{
			get
			{
				if (this._headerVerbStyle == null)
				{
					this._headerVerbStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerVerbStyle).TrackViewState();
					}
				}
				return this._headerVerbStyle;
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x06004686 RID: 18054 RVA: 0x000E9270 File Offset: 0x000E7470
		// (set) Token: 0x06004687 RID: 18055 RVA: 0x0008B65D File Offset: 0x0008985D
		[Localizable(true)]
		[WebSysDefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("ToolZone_InstructionText")]
		public virtual string InstructionText
		{
			get
			{
				string text = (string)this.ViewState["InstructionText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["InstructionText"] = value;
			}
		}

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x000E929D File Offset: 0x000E749D
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_InstructionTextStyle")]
		public Style InstructionTextStyle
		{
			get
			{
				if (this._instructionTextStyle == null)
				{
					this._instructionTextStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._instructionTextStyle).TrackViewState();
					}
				}
				return this._instructionTextStyle;
			}
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06004689 RID: 18057 RVA: 0x000E92CB File Offset: 0x000E74CB
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_LabelStyle")]
		public Style LabelStyle
		{
			get
			{
				if (this._labelStyle == null)
				{
					this._labelStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._labelStyle).TrackViewState();
					}
				}
				return this._labelStyle;
			}
		}

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x000E92F9 File Offset: 0x000E74F9
		// (set) Token: 0x0600468B RID: 18059 RVA: 0x000E930B File Offset: 0x000E750B
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Visible
		{
			get
			{
				return this.Display && base.Visible;
			}
			set
			{
				if (!base.DesignMode)
				{
					throw new InvalidOperationException(SR.GetString("ToolZone_CantSetVisible"));
				}
			}
		}

		// Token: 0x0600468C RID: 18060
		protected abstract void Close();

		// Token: 0x0600468D RID: 18061 RVA: 0x000E9328 File Offset: 0x000E7528
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 7)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.EditUIStyle).LoadViewState(array[1]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.HeaderCloseVerb).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.HeaderVerbStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.InstructionTextStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.LabelStyle).LoadViewState(array[6]);
			}
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void OnDisplayModeChanged(object sender, WebPartDisplayModeEventArgs e)
		{
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x000E93C8 File Offset: 0x000E75C8
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			WebPartManager webPartManager = base.WebPartManager;
			if (webPartManager != null)
			{
				webPartManager.DisplayModeChanged += this.OnDisplayModeChanged;
				webPartManager.SelectedWebPartChanged += this.OnSelectedWebPartChanged;
			}
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void OnSelectedWebPartChanged(object sender, WebPartEventArgs e)
		{
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x000E940C File Offset: 0x000E760C
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (string.Equals(eventArgument, "headerClose", StringComparison.OrdinalIgnoreCase) && this.HeaderCloseVerb.Visible && this.HeaderCloseVerb.Enabled)
			{
				this.Close();
			}
		}

		// Token: 0x06004692 RID: 18066 RVA: 0x000E9449 File Offset: 0x000E7649
		protected override void RenderFooter(HtmlTextWriter writer)
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Margin, "4px");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.RenderVerbs(writer);
			writer.RenderEndTag();
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x000E9470 File Offset: 0x000E7670
		protected override void RenderHeader(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			TitleStyle headerStyle = base.HeaderStyle;
			if (!headerStyle.IsEmpty)
			{
				Style style = new Style();
				if (!headerStyle.ForeColor.IsEmpty)
				{
					style.ForeColor = headerStyle.ForeColor;
				}
				style.Font.CopyFrom(headerStyle.Font);
				if (!headerStyle.Font.Size.IsEmpty)
				{
					style.Font.Size = new FontUnit(new Unit(100.0, UnitType.Percentage));
				}
				if (!style.IsEmpty)
				{
					style.AddAttributesToRender(writer, this);
				}
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			HorizontalAlign horizontalAlign = headerStyle.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Align, converter.ConvertToString(horizontalAlign));
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.Write(this.HeaderText);
			writer.RenderEndTag();
			WebPartVerb headerCloseVerb = this.HeaderCloseVerb;
			if (headerCloseVerb.Visible)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this, headerCloseVerb.EventArgument);
				zoneLinkButton.Text = headerCloseVerb.Text;
				zoneLinkButton.ImageUrl = headerCloseVerb.ImageUrl;
				zoneLinkButton.ToolTip = headerCloseVerb.Description;
				zoneLinkButton.Enabled = headerCloseVerb.Enabled;
				zoneLinkButton.Page = this.Page;
				zoneLinkButton.ApplyStyle(this.HeaderVerbStyle);
				zoneLinkButton.RenderControl(writer);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void RenderVerbs(HtmlTextWriter writer)
		{
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x000E9644 File Offset: 0x000E7844
		internal void RenderVerbsInternal(HtmlTextWriter writer, ICollection verbs)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in verbs)
			{
				WebPartVerb webPartVerb = (WebPartVerb)obj;
				if (webPartVerb.Visible)
				{
					arrayList.Add(webPartVerb);
				}
			}
			if (arrayList.Count > 0)
			{
				bool flag = true;
				foreach (object obj2 in arrayList)
				{
					WebPartVerb verb = (WebPartVerb)obj2;
					if (!flag)
					{
						writer.Write("&nbsp;");
					}
					this.RenderVerb(writer, verb);
					flag = false;
				}
			}
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x000E9710 File Offset: 0x000E7910
		protected virtual void RenderVerb(HtmlTextWriter writer, WebPartVerb verb)
		{
			string eventArgument = verb.EventArgument;
			WebControl webControl;
			if (this.VerbButtonType == ButtonType.Button)
			{
				webControl = new ZoneButton(this, eventArgument)
				{
					Text = verb.Text
				};
			}
			else
			{
				ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this, eventArgument);
				zoneLinkButton.Text = verb.Text;
				if (this.VerbButtonType == ButtonType.Image)
				{
					zoneLinkButton.ImageUrl = verb.ImageUrl;
				}
				webControl = zoneLinkButton;
			}
			webControl.ApplyStyle(base.VerbStyle);
			webControl.ToolTip = verb.Description;
			webControl.Enabled = verb.Enabled;
			webControl.Page = this.Page;
			webControl.RenderControl(writer);
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x000E97A8 File Offset: 0x000E79A8
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._editUIStyle != null) ? ((IStateManager)this._editUIStyle).SaveViewState() : null,
				null,
				(this._headerCloseVerb != null) ? ((IStateManager)this._headerCloseVerb).SaveViewState() : null,
				(this._headerVerbStyle != null) ? ((IStateManager)this._headerVerbStyle).SaveViewState() : null,
				(this._instructionTextStyle != null) ? ((IStateManager)this._instructionTextStyle).SaveViewState() : null,
				(this._labelStyle != null) ? ((IStateManager)this._labelStyle).SaveViewState() : null
			};
			for (int i = 0; i < 7; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x000E9858 File Offset: 0x000E7A58
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._editUIStyle != null)
			{
				((IStateManager)this._editUIStyle).TrackViewState();
			}
			if (this._headerCloseVerb != null)
			{
				((IStateManager)this._headerCloseVerb).TrackViewState();
			}
			if (this._headerVerbStyle != null)
			{
				((IStateManager)this._headerVerbStyle).TrackViewState();
			}
			if (this._instructionTextStyle != null)
			{
				((IStateManager)this._instructionTextStyle).TrackViewState();
			}
			if (this._labelStyle != null)
			{
				((IStateManager)this._labelStyle).TrackViewState();
			}
		}

		// Token: 0x06004699 RID: 18073 RVA: 0x000E98CA File Offset: 0x000E7ACA
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x040026A1 RID: 9889
		private const string headerCloseEventArgument = "headerClose";

		// Token: 0x040026A2 RID: 9890
		private const int baseIndex = 0;

		// Token: 0x040026A3 RID: 9891
		private const int editUIStyleIndex = 1;

		// Token: 0x040026A4 RID: 9892
		private const int headerCloseVerbIndex = 3;

		// Token: 0x040026A5 RID: 9893
		private const int headerVerbStyleIndex = 4;

		// Token: 0x040026A6 RID: 9894
		private const int instructionTextStyleIndex = 5;

		// Token: 0x040026A7 RID: 9895
		private const int labelStyleIndex = 6;

		// Token: 0x040026A8 RID: 9896
		private const int viewStateArrayLength = 7;

		// Token: 0x040026A9 RID: 9897
		private Style _editUIStyle;

		// Token: 0x040026AA RID: 9898
		private WebPartVerb _headerCloseVerb;

		// Token: 0x040026AB RID: 9899
		private Style _headerVerbStyle;

		// Token: 0x040026AC RID: 9900
		private Style _instructionTextStyle;

		// Token: 0x040026AD RID: 9901
		private Style _labelStyle;

		// Token: 0x040026AE RID: 9902
		private WebPartDisplayModeCollection _associatedDisplayModes;
	}
}
