using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200049A RID: 1178
	public class PanelStyle : Style
	{
		// Token: 0x06003A93 RID: 14995 RVA: 0x000B7381 File Offset: 0x000B5581
		public PanelStyle(StateBag bag) : base(bag)
		{
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x000BDF4C File Offset: 0x000BC14C
		// (set) Token: 0x06003A95 RID: 14997 RVA: 0x000BDF76 File Offset: 0x000BC176
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("Panel_BackImageUrl")]
		public virtual string BackImageUrl
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (string)base.ViewState["BackImageUrl"];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.ViewState["BackImageUrl"] = value;
				this.SetBit(65536);
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x000BDFA2 File Offset: 0x000BC1A2
		// (set) Token: 0x06003A97 RID: 14999 RVA: 0x000BDFC8 File Offset: 0x000BC1C8
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_Direction")]
		public virtual ContentDirection Direction
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (ContentDirection)base.ViewState["Direction"];
				}
				return ContentDirection.NotSet;
			}
			set
			{
				if (value < ContentDirection.NotSet || value > ContentDirection.RightToLeft)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Direction"] = value;
				this.SetBit(131072);
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06003A98 RID: 15000 RVA: 0x000BDFFE File Offset: 0x000BC1FE
		// (set) Token: 0x06003A99 RID: 15001 RVA: 0x000BE024 File Offset: 0x000BC224
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (base.IsSet(262144))
				{
					return (HorizontalAlign)base.ViewState["HorizontalAlign"];
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				if (value < HorizontalAlign.NotSet || value > HorizontalAlign.Justify)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalAlign"] = value;
				this.SetBit(262144);
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06003A9A RID: 15002 RVA: 0x000BE05A File Offset: 0x000BC25A
		// (set) Token: 0x06003A9B RID: 15003 RVA: 0x000BE080 File Offset: 0x000BC280
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_ScrollBars")]
		public virtual ScrollBars ScrollBars
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (ScrollBars)base.ViewState["ScrollBars"];
				}
				return ScrollBars.None;
			}
			set
			{
				if (value < ScrollBars.None || value > ScrollBars.Auto)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ScrollBars"] = value;
				this.SetBit(524288);
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x000BE0B6 File Offset: 0x000BC2B6
		// (set) Token: 0x06003A9D RID: 15005 RVA: 0x000BE0DC File Offset: 0x000BC2DC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_Wrap")]
		public virtual bool Wrap
		{
			get
			{
				return !base.IsSet(1048576) || (bool)base.ViewState["Wrap"];
			}
			set
			{
				base.ViewState["Wrap"] = value;
				this.SetBit(1048576);
			}
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x000BE100 File Offset: 0x000BC300
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is PanelStyle)
				{
					PanelStyle panelStyle = (PanelStyle)s;
					if (s.RegisteredCssClass.Length != 0)
					{
						if (panelStyle.IsSet(65536))
						{
							base.ViewState.Remove("BackImageUrl");
							base.ClearBit(65536);
						}
						if (panelStyle.IsSet(524288))
						{
							base.ViewState.Remove("ScrollBars");
							base.ClearBit(524288);
						}
						if (panelStyle.IsSet(1048576))
						{
							base.ViewState.Remove("Wrap");
							base.ClearBit(1048576);
						}
					}
					else
					{
						if (panelStyle.IsSet(65536))
						{
							this.BackImageUrl = panelStyle.BackImageUrl;
						}
						if (panelStyle.IsSet(524288))
						{
							this.ScrollBars = panelStyle.ScrollBars;
						}
						if (panelStyle.IsSet(1048576))
						{
							this.Wrap = panelStyle.Wrap;
						}
					}
					if (panelStyle.IsSet(131072))
					{
						this.Direction = panelStyle.Direction;
					}
					if (panelStyle.IsSet(262144))
					{
						this.HorizontalAlign = panelStyle.HorizontalAlign;
					}
				}
			}
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x000BE23C File Offset: 0x000BC43C
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is PanelStyle)
				{
					PanelStyle panelStyle = (PanelStyle)s;
					if (s.RegisteredCssClass.Length == 0)
					{
						if (panelStyle.IsSet(65536) && !base.IsSet(65536))
						{
							this.BackImageUrl = panelStyle.BackImageUrl;
						}
						if (panelStyle.IsSet(524288) && !base.IsSet(524288))
						{
							this.ScrollBars = panelStyle.ScrollBars;
						}
						if (panelStyle.IsSet(1048576) && !base.IsSet(1048576))
						{
							this.Wrap = panelStyle.Wrap;
						}
					}
					if (panelStyle.IsSet(131072) && !base.IsSet(131072))
					{
						this.Direction = panelStyle.Direction;
					}
					if (panelStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.HorizontalAlign = panelStyle.HorizontalAlign;
					}
				}
			}
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x000BE350 File Offset: 0x000BC550
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("BackImageUrl");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("Direction");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("HorizontalAlign");
			}
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("ScrollBars");
			}
			if (base.IsSet(1048576))
			{
				base.ViewState.Remove("Wrap");
			}
			base.Reset();
		}

		// Token: 0x04002300 RID: 8960
		private const int PROP_BACKIMAGEURL = 65536;

		// Token: 0x04002301 RID: 8961
		private const int PROP_DIRECTION = 131072;

		// Token: 0x04002302 RID: 8962
		private const int PROP_HORIZONTALALIGN = 262144;

		// Token: 0x04002303 RID: 8963
		private const int PROP_SCROLLBARS = 524288;

		// Token: 0x04002304 RID: 8964
		private const int PROP_WRAP = 1048576;

		// Token: 0x04002305 RID: 8965
		private const string STR_BACKIMAGEURL = "BackImageUrl";

		// Token: 0x04002306 RID: 8966
		private const string STR_DIRECTION = "Direction";

		// Token: 0x04002307 RID: 8967
		private const string STR_HORIZONTALALIGN = "HorizontalAlign";

		// Token: 0x04002308 RID: 8968
		private const string STR_SCROLLBARS = "ScrollBars";

		// Token: 0x04002309 RID: 8969
		private const string STR_WRAP = "Wrap";
	}
}
