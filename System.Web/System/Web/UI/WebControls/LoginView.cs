using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000465 RID: 1125
	[Bindable(false)]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[Designer("System.Web.UI.Design.WebControls.LoginViewDesigner,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("CurrentView")]
	[DefaultEvent("ViewChanged")]
	[Themeable(true)]
	public class LoginView : Control, INamingContainer
	{
		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x060036AF RID: 13999 RVA: 0x000B0F57 File Offset: 0x000AF157
		// (set) Token: 0x060036B0 RID: 14000 RVA: 0x000B0F5F File Offset: 0x000AF15F
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(LoginView))]
		public virtual ITemplate AnonymousTemplate
		{
			get
			{
				return this._anonymousTemplate;
			}
			set
			{
				this._anonymousTemplate = value;
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x00075C59 File Offset: 0x00073E59
		// (set) Token: 0x060036B2 RID: 14002 RVA: 0x00075C61 File Offset: 0x00073E61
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

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x060036B3 RID: 14003 RVA: 0x000B0F68 File Offset: 0x000AF168
		// (set) Token: 0x060036B4 RID: 14004 RVA: 0x000B0F70 File Offset: 0x000AF170
		[Browsable(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x0008550A File Offset: 0x0008370A
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x00090528 File Offset: 0x0008E728
		public override void DataBind()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.EnsureChildControls();
			this.DataBindChildren();
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x060036B7 RID: 14007 RVA: 0x000B0F79 File Offset: 0x000AF179
		// (set) Token: 0x060036B8 RID: 14008 RVA: 0x000B0F81 File Offset: 0x000AF181
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(LoginView))]
		public virtual ITemplate LoggedInTemplate
		{
			get
			{
				return this._loggedInTemplate;
			}
			set
			{
				this._loggedInTemplate = value;
			}
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x060036B9 RID: 14009 RVA: 0x000B0F8A File Offset: 0x000AF18A
		[WebCategory("Behavior")]
		[MergableProperty(false)]
		[Themeable(false)]
		[Filterable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginView_RoleGroups")]
		public virtual RoleGroupCollection RoleGroups
		{
			get
			{
				if (this._roleGroups == null)
				{
					this._roleGroups = new RoleGroupCollection();
				}
				return this._roleGroups;
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x060036BA RID: 14010 RVA: 0x000B0FA5 File Offset: 0x000AF1A5
		// (set) Token: 0x060036BB RID: 14011 RVA: 0x000B0FAD File Offset: 0x000AF1AD
		private int TemplateIndex
		{
			get
			{
				return this._templateIndex;
			}
			set
			{
				if (value != this.TemplateIndex)
				{
					this.OnViewChanging(EventArgs.Empty);
					this._templateIndex = value;
					base.ChildControlsCreated = false;
					this.OnViewChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x060036BC RID: 14012 RVA: 0x000B0FDC File Offset: 0x000AF1DC
		// (remove) Token: 0x060036BD RID: 14013 RVA: 0x000B0FEF File Offset: 0x000AF1EF
		[WebCategory("Action")]
		[WebSysDescription("LoginView_ViewChanged")]
		public event EventHandler ViewChanged
		{
			add
			{
				base.Events.AddHandler(LoginView.EventViewChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginView.EventViewChanged, value);
			}
		}

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x060036BE RID: 14014 RVA: 0x000B1002 File Offset: 0x000AF202
		// (remove) Token: 0x060036BF RID: 14015 RVA: 0x000B1015 File Offset: 0x000AF215
		[WebCategory("Action")]
		[WebSysDescription("LoginView_ViewChanging")]
		public event EventHandler ViewChanging
		{
			add
			{
				base.Events.AddHandler(LoginView.EventViewChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginView.EventViewChanging, value);
			}
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000B1028 File Offset: 0x000AF228
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			Page page = this.Page;
			if (page != null && !page.IsPostBack && !base.DesignMode)
			{
				this._templateIndex = this.GetTemplateIndex();
			}
			int templateIndex = this.TemplateIndex;
			ITemplate template = null;
			if (templateIndex != 0)
			{
				if (templateIndex != 1)
				{
					int num = templateIndex - 2;
					RoleGroupCollection roleGroups = this.RoleGroups;
					if (0 <= num && num < roleGroups.Count)
					{
						template = roleGroups[num].ContentTemplate;
					}
				}
				else
				{
					template = this.LoggedInTemplate;
				}
			}
			else
			{
				template = this.AnonymousTemplate;
			}
			if (template != null)
			{
				Control control = new Control();
				template.InstantiateIn(control);
				this.Controls.Add(control);
			}
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x00060FD9 File Offset: 0x0005F1D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[]
			{
				base.GetType().Name
			}));
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x000B10D4 File Offset: 0x000AF2D4
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				if (pair.First != null)
				{
					base.LoadControlState(pair.First);
				}
				if (pair.Second != null)
				{
					this._templateIndex = (int)pair.Second;
				}
			}
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x000B1118 File Offset: 0x000AF318
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.RegisterRequiresControlState(this);
			}
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x000B1135 File Offset: 0x000AF335
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.TemplateIndex = this.GetTemplateIndex();
			this.EnsureChildControls();
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x000B1150 File Offset: 0x000AF350
		protected virtual void OnViewChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LoginView.EventViewChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x000B1180 File Offset: 0x000AF380
		protected virtual void OnViewChanging(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LoginView.EventViewChanging];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000B11AE File Offset: 0x000AF3AE
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.EnsureChildControls();
			base.Render(writer);
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x000B11C0 File Offset: 0x000AF3C0
		protected internal override object SaveControlState()
		{
			object obj = base.SaveControlState();
			if (obj != null || this._templateIndex != 0)
			{
				object y = null;
				if (this._templateIndex != 0)
				{
					y = this._templateIndex;
				}
				return new Pair(obj, y);
			}
			return null;
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000B1200 File Offset: 0x000AF400
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["TemplateIndex"];
				if (obj != null)
				{
					this.TemplateIndex = (int)obj;
					base.ChildControlsCreated = false;
				}
			}
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000B1234 File Offset: 0x000AF434
		private int GetTemplateIndex()
		{
			if (base.DesignMode || this.Page == null || !this.Page.Request.IsAuthenticated)
			{
				return 0;
			}
			IPrincipal user = LoginUtil.GetUser(this);
			int num = -1;
			if (user != null)
			{
				num = this.RoleGroups.GetMatchingRoleGroupInternal(user);
			}
			if (num >= 0)
			{
				return num + 2;
			}
			return 1;
		}

		// Token: 0x04002215 RID: 8725
		private RoleGroupCollection _roleGroups;

		// Token: 0x04002216 RID: 8726
		private ITemplate _loggedInTemplate;

		// Token: 0x04002217 RID: 8727
		private ITemplate _anonymousTemplate;

		// Token: 0x04002218 RID: 8728
		private int _templateIndex;

		// Token: 0x04002219 RID: 8729
		private const int anonymousTemplateIndex = 0;

		// Token: 0x0400221A RID: 8730
		private const int loggedInTemplateIndex = 1;

		// Token: 0x0400221B RID: 8731
		private const int roleGroupStartingIndex = 2;

		// Token: 0x0400221C RID: 8732
		private static readonly object EventViewChanging = new object();

		// Token: 0x0400221D RID: 8733
		private static readonly object EventViewChanged = new object();
	}
}
