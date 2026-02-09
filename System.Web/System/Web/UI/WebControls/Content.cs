using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A0 RID: 928
	[ControlBuilder(typeof(ContentBuilderInternal))]
	[Designer("System.Web.UI.Design.WebControls.ContentDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public class Content : Control, INonBindingContainer, INamingContainer
	{
		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002C56 RID: 11350 RVA: 0x000909B9 File Offset: 0x0008EBB9
		// (set) Token: 0x06002C57 RID: 11351 RVA: 0x000909CF File Offset: 0x0008EBCF
		[DefaultValue("")]
		[IDReferenceProperty(typeof(ContentPlaceHolder))]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Content_ContentPlaceHolderID")]
		public string ContentPlaceHolderID
		{
			get
			{
				if (this._contentPlaceHolderID == null)
				{
					return string.Empty;
				}
				return this._contentPlaceHolderID;
			}
			set
			{
				if (!base.DesignMode)
				{
					throw new NotSupportedException(SR.GetString("Property_Set_Not_Supported", new object[]
					{
						"ContentPlaceHolderID",
						base.GetType().ToString()
					}));
				}
				this._contentPlaceHolderID = value;
			}
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06002C58 RID: 11352 RVA: 0x00090A0C File Offset: 0x0008EC0C
		// (remove) Token: 0x06002C59 RID: 11353 RVA: 0x00090A15 File Offset: 0x0008EC15
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler DataBinding
		{
			add
			{
				base.DataBinding += value;
			}
			remove
			{
				base.DataBinding -= value;
			}
		}

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06002C5A RID: 11354 RVA: 0x00090A1E File Offset: 0x0008EC1E
		// (remove) Token: 0x06002C5B RID: 11355 RVA: 0x00090A27 File Offset: 0x0008EC27
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Disposed
		{
			add
			{
				base.Disposed += value;
			}
			remove
			{
				base.Disposed -= value;
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06002C5C RID: 11356 RVA: 0x00090A30 File Offset: 0x0008EC30
		// (remove) Token: 0x06002C5D RID: 11357 RVA: 0x00090A39 File Offset: 0x0008EC39
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Init
		{
			add
			{
				base.Init += value;
			}
			remove
			{
				base.Init -= value;
			}
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06002C5E RID: 11358 RVA: 0x00090A42 File Offset: 0x0008EC42
		// (remove) Token: 0x06002C5F RID: 11359 RVA: 0x00090A4B File Offset: 0x0008EC4B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Load
		{
			add
			{
				base.Load += value;
			}
			remove
			{
				base.Load -= value;
			}
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06002C60 RID: 11360 RVA: 0x00090A54 File Offset: 0x0008EC54
		// (remove) Token: 0x06002C61 RID: 11361 RVA: 0x00090A5D File Offset: 0x0008EC5D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler PreRender
		{
			add
			{
				base.PreRender += value;
			}
			remove
			{
				base.PreRender -= value;
			}
		}

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06002C62 RID: 11362 RVA: 0x00090A66 File Offset: 0x0008EC66
		// (remove) Token: 0x06002C63 RID: 11363 RVA: 0x00090A6F File Offset: 0x0008EC6F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Unload
		{
			add
			{
				base.Unload += value;
			}
			remove
			{
				base.Unload -= value;
			}
		}

		// Token: 0x04001F30 RID: 7984
		private string _contentPlaceHolderID;
	}
}
