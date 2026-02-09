using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000480 RID: 1152
	[ControlBuilder(typeof(MultiViewControlBuilder))]
	[Designer("System.Web.UI.Design.WebControls.MultiViewDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("ActiveViewChanged")]
	[ParseChildren(typeof(View))]
	[ToolboxData("<{0}:MultiView runat=\"server\"></{0}:MultiView>")]
	public class MultiView : Control
	{
		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x0600391D RID: 14621 RVA: 0x000B9BD2 File Offset: 0x000B7DD2
		// (set) Token: 0x0600391E RID: 14622 RVA: 0x000B9BEC File Offset: 0x000B7DEC
		[DefaultValue(-1)]
		[WebCategory("Behavior")]
		[WebSysDescription("MultiView_ActiveView")]
		public virtual int ActiveViewIndex
		{
			get
			{
				if (this._cachedActiveViewIndex > -1)
				{
					return this._cachedActiveViewIndex;
				}
				return this._activeViewIndex;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("MultiView_ActiveViewIndex_less_than_minus_one", new object[]
					{
						value
					}));
				}
				if (this.Views.Count == 0 && base.ControlState < ControlState.FrameworkInitialized)
				{
					this._cachedActiveViewIndex = value;
					return;
				}
				if (value >= this.Views.Count)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("MultiView_ActiveViewIndex_equal_or_greater_than_count", new object[]
					{
						value,
						this.Views.Count
					}));
				}
				int num = (this._cachedActiveViewIndex != -1) ? -1 : this._activeViewIndex;
				this._activeViewIndex = value;
				this._cachedActiveViewIndex = -1;
				if (num != value && num != -1 && num < this.Views.Count)
				{
					this.Views[num].Active = false;
					if (this.ShouldTriggerViewEvent)
					{
						this.Views[num].OnDeactivate(EventArgs.Empty);
					}
				}
				if (num != value && this.Views.Count != 0 && value != -1)
				{
					this.Views[value].Active = true;
					if (this.ShouldTriggerViewEvent)
					{
						this.Views[value].OnActivate(EventArgs.Empty);
						this.OnActiveViewChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600391F RID: 14623 RVA: 0x00075C59 File Offset: 0x00073E59
		// (set) Token: 0x06003920 RID: 14624 RVA: 0x00075C61 File Offset: 0x00073E61
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06003921 RID: 14625 RVA: 0x000B9D3B File Offset: 0x000B7F3B
		private bool ShouldTriggerViewEvent
		{
			get
			{
				return this._controlStateApplied || (this.Page != null && !this.Page.IsPostBack);
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x000B9D5F File Offset: 0x000B7F5F
		[Browsable(false)]
		[WebSysDescription("MultiView_Views")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual ViewCollection Views
		{
			get
			{
				return (ViewCollection)this.Controls;
			}
		}

		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x06003923 RID: 14627 RVA: 0x000B9D6C File Offset: 0x000B7F6C
		// (remove) Token: 0x06003924 RID: 14628 RVA: 0x000B9D7F File Offset: 0x000B7F7F
		[WebCategory("Action")]
		[WebSysDescription("MultiView_ActiveViewChanged")]
		public event EventHandler ActiveViewChanged
		{
			add
			{
				base.Events.AddHandler(MultiView._eventActiveViewChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(MultiView._eventActiveViewChanged, value);
			}
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x000B9D94 File Offset: 0x000B7F94
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is View)
			{
				this.Controls.Add((Control)obj);
				return;
			}
			if (!(obj is LiteralControl))
			{
				throw new HttpException(SR.GetString("MultiView_cannot_have_children_of_type", new object[]
				{
					obj.GetType().Name
				}));
			}
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x000B9DE7 File Offset: 0x000B7FE7
		protected override ControlCollection CreateControlCollection()
		{
			return new ViewCollection(this);
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x000B9DF0 File Offset: 0x000B7FF0
		public View GetActiveView()
		{
			int activeViewIndex = this.ActiveViewIndex;
			if (activeViewIndex >= this.Views.Count)
			{
				throw new Exception(SR.GetString("MultiView_ActiveViewIndex_out_of_range"));
			}
			if (activeViewIndex < 0)
			{
				return null;
			}
			View view = this.Views[activeViewIndex];
			if (!view.Active)
			{
				this.UpdateActiveView(activeViewIndex);
			}
			return view;
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x000B9E45 File Offset: 0x000B8045
		internal void IgnoreBubbleEvents()
		{
			this._ignoreBubbleEvents = true;
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x000B9E50 File Offset: 0x000B8050
		private void UpdateActiveView(int activeViewIndex)
		{
			for (int i = 0; i < this.Views.Count; i++)
			{
				View view = this.Views[i];
				if (i == activeViewIndex)
				{
					view.Active = true;
					if (this.ShouldTriggerViewEvent)
					{
						view.OnActivate(EventArgs.Empty);
					}
				}
				else if (view.Active)
				{
					view.Active = false;
					if (this.ShouldTriggerViewEvent)
					{
						view.OnDeactivate(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x000B9EC4 File Offset: 0x000B80C4
		protected internal override void LoadControlState(object state)
		{
			Pair pair = state as Pair;
			if (pair != null)
			{
				base.LoadControlState(pair.First);
				this.ActiveViewIndex = (int)pair.Second;
			}
			this._controlStateApplied = true;
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x000B9F00 File Offset: 0x000B8100
		protected virtual void OnActiveViewChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[MultiView._eventActiveViewChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x000B9F30 File Offset: 0x000B8130
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (this._ignoreBubbleEvents)
			{
				return false;
			}
			if (e is CommandEventArgs)
			{
				CommandEventArgs commandEventArgs = (CommandEventArgs)e;
				string commandName = commandEventArgs.CommandName;
				if (commandName == MultiView.NextViewCommandName)
				{
					if (this.ActiveViewIndex < this.Views.Count - 1)
					{
						this.ActiveViewIndex++;
					}
					else
					{
						this.ActiveViewIndex = -1;
					}
					return true;
				}
				if (commandName == MultiView.PreviousViewCommandName)
				{
					if (this.ActiveViewIndex > -1)
					{
						this.ActiveViewIndex--;
					}
					return true;
				}
				if (commandName == MultiView.SwitchViewByIDCommandName)
				{
					View view = this.FindControl((string)commandEventArgs.CommandArgument) as View;
					if (view != null && view.Parent == this)
					{
						this.SetActiveView(view);
						return true;
					}
					throw new HttpException(SR.GetString("MultiView_invalid_view_id", new object[]
					{
						this.ID,
						(string)commandEventArgs.CommandArgument,
						MultiView.SwitchViewByIDCommandName
					}));
				}
				else if (commandName == MultiView.SwitchViewByIndexCommandName)
				{
					int activeViewIndex;
					try
					{
						activeViewIndex = int.Parse((string)commandEventArgs.CommandArgument, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
						throw new FormatException(SR.GetString("MultiView_invalid_view_index_format", new object[]
						{
							(string)commandEventArgs.CommandArgument,
							MultiView.SwitchViewByIndexCommandName
						}));
					}
					this.ActiveViewIndex = activeViewIndex;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x000BA09C File Offset: 0x000B829C
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.RegisterRequiresControlState(this);
			if (this._cachedActiveViewIndex > -1)
			{
				this.ActiveViewIndex = this._cachedActiveViewIndex;
				this._cachedActiveViewIndex = -1;
				this.GetActiveView();
			}
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x000BA0D4 File Offset: 0x000B82D4
		protected internal override void RemovedControl(Control ctl)
		{
			if (((View)ctl).Active && this.ActiveViewIndex < this.Views.Count)
			{
				this.GetActiveView();
			}
			base.RemovedControl(ctl);
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x000BA104 File Offset: 0x000B8304
		protected internal override void Render(HtmlTextWriter writer)
		{
			View activeView = this.GetActiveView();
			if (activeView != null)
			{
				activeView.RenderControl(writer);
			}
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x000BA124 File Offset: 0x000B8324
		protected internal override object SaveControlState()
		{
			int activeViewIndex = this.ActiveViewIndex;
			object obj = base.SaveControlState();
			if (obj != null || activeViewIndex != -1)
			{
				return new Pair(obj, activeViewIndex);
			}
			return null;
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x000BA154 File Offset: 0x000B8354
		public void SetActiveView(View view)
		{
			int num = this.Views.IndexOf(view);
			if (num < 0)
			{
				throw new HttpException(SR.GetString("MultiView_view_not_found", new object[]
				{
					(view == null) ? "null" : view.ID,
					this.ID
				}));
			}
			this.ActiveViewIndex = num;
		}

		// Token: 0x040022A5 RID: 8869
		private static readonly object _eventActiveViewChanged = new object();

		// Token: 0x040022A6 RID: 8870
		private int _activeViewIndex = -1;

		// Token: 0x040022A7 RID: 8871
		private int _cachedActiveViewIndex = -1;

		// Token: 0x040022A8 RID: 8872
		private bool _ignoreBubbleEvents;

		// Token: 0x040022A9 RID: 8873
		private bool _controlStateApplied;

		// Token: 0x040022AA RID: 8874
		public static readonly string NextViewCommandName = "NextView";

		// Token: 0x040022AB RID: 8875
		public static readonly string PreviousViewCommandName = "PrevView";

		// Token: 0x040022AC RID: 8876
		public static readonly string SwitchViewByIDCommandName = "SwitchViewByID";

		// Token: 0x040022AD RID: 8877
		public static readonly string SwitchViewByIndexCommandName = "SwitchViewByIndex";
	}
}
