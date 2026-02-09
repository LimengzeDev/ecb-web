using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000566 RID: 1382
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.WebParts.ProxyWebPartManagerDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[NonVisualControl]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class ProxyWebPartManager : Control
	{
		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x0600462E RID: 17966 RVA: 0x00060F3F File Offset: 0x0005F13F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ClientID
		{
			get
			{
				return base.ClientID;
			}
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x0600462F RID: 17967 RVA: 0x00060F4F File Offset: 0x0005F14F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06004630 RID: 17968 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06004631 RID: 17969 RVA: 0x00060F57 File Offset: 0x0005F157
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x06004632 RID: 17970 RVA: 0x00028862 File Offset: 0x00026A62
		// (set) Token: 0x06004633 RID: 17971 RVA: 0x00060F57 File Offset: 0x0005F157
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string SkinID
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06004634 RID: 17972 RVA: 0x000E75C0 File Offset: 0x000E57C0
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebPartManager_StaticConnections")]
		public ProxyWebPartConnectionCollection StaticConnections
		{
			get
			{
				if (this._staticConnections == null)
				{
					this._staticConnections = new ProxyWebPartConnectionCollection();
				}
				return this._staticConnections;
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06004635 RID: 17973 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06004636 RID: 17974 RVA: 0x00060F7C File Offset: 0x0005F17C
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Visible
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ControlNonVisual", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x00060FD9 File Offset: 0x0005F1D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[]
			{
				base.GetType().Name
			}));
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x000E75DC File Offset: 0x000E57DC
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			Page page = this.Page;
			if (page != null && !base.DesignMode)
			{
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(page);
				if (currentWebPartManager == null)
				{
					throw new InvalidOperationException(SR.GetString("WebPartManagerRequired"));
				}
				this.StaticConnections.SetWebPartManager(currentWebPartManager);
			}
		}

		// Token: 0x04002691 RID: 9873
		private ProxyWebPartConnectionCollection _staticConnections;
	}
}
