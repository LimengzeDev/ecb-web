using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x02000279 RID: 633
	[Bindable(false)]
	[ControlBuilder(typeof(DataSourceControlBuilder))]
	[Designer("System.Web.UI.Design.DataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[NonVisualControl]
	public abstract class DataSourceControl : Control, IDataSource, IListSource
	{
		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x00060F3F File Offset: 0x0005F13F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ClientID
		{
			get
			{
				return base.ClientID;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x00060F47 File Offset: 0x0005F147
		// (set) Token: 0x06001DFE RID: 7678 RVA: 0x00010EB4 File Offset: 0x0000F0B4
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

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x00060F4F File Offset: 0x0005F14F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x00060F57 File Offset: 0x0005F157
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

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x00028862 File Offset: 0x00026A62
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x00060F57 File Offset: 0x0005F157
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

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x00060F7C File Offset: 0x0005F17C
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

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06001E06 RID: 7686 RVA: 0x00060FA1 File Offset: 0x0005F1A1
		// (remove) Token: 0x06001E07 RID: 7687 RVA: 0x00060FB4 File Offset: 0x0005F1B4
		internal event EventHandler DataSourceChangedInternal
		{
			add
			{
				base.Events.AddHandler(DataSourceControl.EventDataSourceChangedInternal, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataSourceControl.EventDataSourceChangedInternal, value);
			}
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00060FC7 File Offset: 0x0005F1C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ApplyStyleSheetSkin(Page page)
		{
			base.ApplyStyleSheetSkin(page);
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x00060FD0 File Offset: 0x0005F1D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Control FindControl(string id)
		{
			return base.FindControl(id);
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x00060FD9 File Offset: 0x0005F1D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[]
			{
				base.GetType().Name
			}));
		}

		// Token: 0x06001E0C RID: 7692
		protected abstract DataSourceView GetView(string viewName);

		// Token: 0x06001E0D RID: 7693 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected virtual ICollection GetViewNames()
		{
			return null;
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x00060FFE File Offset: 0x0005F1FE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HasControls()
		{
			return base.HasControls();
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x00061008 File Offset: 0x0005F208
		private void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[DataSourceControl.EventDataSourceChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x00061038 File Offset: 0x0005F238
		private void OnDataSourceChangedInternal(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[DataSourceControl.EventDataSourceChangedInternal];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x00061066 File Offset: 0x0005F266
		protected virtual void RaiseDataSourceChangedEvent(EventArgs e)
		{
			this.OnDataSourceChangedInternal(e);
			this.OnDataSourceChanged(e);
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x00061076 File Offset: 0x0005F276
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void RenderControl(HtmlTextWriter writer)
		{
			base.RenderControl(writer);
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06001E13 RID: 7699 RVA: 0x0006107F File Offset: 0x0005F27F
		// (remove) Token: 0x06001E14 RID: 7700 RVA: 0x00061092 File Offset: 0x0005F292
		event EventHandler IDataSource.DataSourceChanged
		{
			add
			{
				base.Events.AddHandler(DataSourceControl.EventDataSourceChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataSourceControl.EventDataSourceChanged, value);
			}
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x000610A5 File Offset: 0x0005F2A5
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x000610AE File Offset: 0x0005F2AE
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x000610B6 File Offset: 0x0005F2B6
		bool IListSource.ContainsListCollection
		{
			get
			{
				return !base.DesignMode && ListSourceHelper.ContainsListCollection(this);
			}
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x000610C8 File Offset: 0x0005F2C8
		IList IListSource.GetList()
		{
			if (base.DesignMode)
			{
				return null;
			}
			return ListSourceHelper.GetList(this);
		}

		// Token: 0x04001978 RID: 6520
		private static readonly object EventDataSourceChanged = new object();

		// Token: 0x04001979 RID: 6521
		private static readonly object EventDataSourceChangedInternal = new object();
	}
}
