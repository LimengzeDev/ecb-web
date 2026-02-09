using System;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x0200028D RID: 653
	[Bindable(false)]
	[ControlBuilder(typeof(DataSourceControlBuilder))]
	[Designer("System.Web.UI.Design.HierarchicalDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[NonVisualControl]
	public abstract class HierarchicalDataSourceControl : Control, IHierarchicalDataSource
	{
		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x00060F3F File Offset: 0x0005F13F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ClientID
		{
			get
			{
				return base.ClientID;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x00060F47 File Offset: 0x0005F147
		// (set) Token: 0x06001EC5 RID: 7877 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ClientIDMode ClientIDMode
		{
			get
			{
				return base.ClientIDMode;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x00060F4F File Offset: 0x0005F14F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06001EC8 RID: 7880 RVA: 0x00060F57 File Offset: 0x0005F157
		[Browsable(false)]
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

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x00028862 File Offset: 0x00026A62
		// (set) Token: 0x06001ECA RID: 7882 RVA: 0x00060F57 File Offset: 0x0005F157
		[Browsable(false)]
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

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06001ECC RID: 7884 RVA: 0x00060F7C File Offset: 0x0005F17C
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

		// Token: 0x06001ECD RID: 7885 RVA: 0x00060FC7 File Offset: 0x0005F1C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ApplyStyleSheetSkin(Page page)
		{
			base.ApplyStyleSheetSkin(page);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x00060FD0 File Offset: 0x0005F1D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Control FindControl(string id)
		{
			return base.FindControl(id);
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x00060FD9 File Offset: 0x0005F1D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[]
			{
				base.GetType().Name
			}));
		}

		// Token: 0x06001ED1 RID: 7889
		protected abstract HierarchicalDataSourceView GetHierarchicalView(string viewPath);

		// Token: 0x06001ED2 RID: 7890 RVA: 0x00060FFE File Offset: 0x0005F1FE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HasControls()
		{
			return base.HasControls();
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x00062544 File Offset: 0x00060744
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HierarchicalDataSourceControl.EventDataSourceChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x00061076 File Offset: 0x0005F276
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void RenderControl(HtmlTextWriter writer)
		{
			base.RenderControl(writer);
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06001ED5 RID: 7893 RVA: 0x00062572 File Offset: 0x00060772
		// (remove) Token: 0x06001ED6 RID: 7894 RVA: 0x00062585 File Offset: 0x00060785
		event EventHandler IHierarchicalDataSource.DataSourceChanged
		{
			add
			{
				base.Events.AddHandler(HierarchicalDataSourceControl.EventDataSourceChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(HierarchicalDataSourceControl.EventDataSourceChanged, value);
			}
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x00062598 File Offset: 0x00060798
		HierarchicalDataSourceView IHierarchicalDataSource.GetHierarchicalView(string viewPath)
		{
			return this.GetHierarchicalView(viewPath);
		}

		// Token: 0x040019A8 RID: 6568
		private static readonly object EventDataSourceChanged = new object();
	}
}
