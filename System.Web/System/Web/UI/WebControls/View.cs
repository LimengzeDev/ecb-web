using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000511 RID: 1297
	[ParseChildren(false)]
	[Designer("System.Web.UI.Design.WebControls.ViewDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:View runat=\"server\"></{0}:View>")]
	public class View : Control
	{
		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06004121 RID: 16673 RVA: 0x000D5206 File Offset: 0x000D3406
		// (set) Token: 0x06004122 RID: 16674 RVA: 0x000D520E File Offset: 0x000D340E
		internal bool Active
		{
			get
			{
				return this._active;
			}
			set
			{
				this._active = value;
				base.Visible = true;
			}
		}

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x06004123 RID: 16675 RVA: 0x00075C59 File Offset: 0x00073E59
		// (set) Token: 0x06004124 RID: 16676 RVA: 0x00075C61 File Offset: 0x00073E61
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

		// Token: 0x14000104 RID: 260
		// (add) Token: 0x06004125 RID: 16677 RVA: 0x000D521E File Offset: 0x000D341E
		// (remove) Token: 0x06004126 RID: 16678 RVA: 0x000D5231 File Offset: 0x000D3431
		[WebCategory("Action")]
		[WebSysDescription("View_Activate")]
		public event EventHandler Activate
		{
			add
			{
				base.Events.AddHandler(View._eventActivate, value);
			}
			remove
			{
				base.Events.RemoveHandler(View._eventActivate, value);
			}
		}

		// Token: 0x14000105 RID: 261
		// (add) Token: 0x06004127 RID: 16679 RVA: 0x000D5244 File Offset: 0x000D3444
		// (remove) Token: 0x06004128 RID: 16680 RVA: 0x000D5257 File Offset: 0x000D3457
		[WebCategory("Action")]
		[WebSysDescription("View_Deactivate")]
		public event EventHandler Deactivate
		{
			add
			{
				base.Events.AddHandler(View._eventDeactivate, value);
			}
			remove
			{
				base.Events.RemoveHandler(View._eventDeactivate, value);
			}
		}

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x06004129 RID: 16681 RVA: 0x000D526A File Offset: 0x000D346A
		// (set) Token: 0x0600412A RID: 16682 RVA: 0x000D5290 File Offset: 0x000D3490
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_Visible")]
		public override bool Visible
		{
			get
			{
				if (this.Parent == null)
				{
					return this.Active;
				}
				return this.Active && this.Parent.Visible;
			}
			set
			{
				if (base.DesignMode)
				{
					return;
				}
				throw new InvalidOperationException(SR.GetString("View_CannotSetVisible"));
			}
		}

		// Token: 0x0600412B RID: 16683 RVA: 0x000D52AC File Offset: 0x000D34AC
		protected internal virtual void OnActivate(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[View._eventActivate];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600412C RID: 16684 RVA: 0x000D52DC File Offset: 0x000D34DC
		protected internal virtual void OnDeactivate(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[View._eventDeactivate];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04002502 RID: 9474
		private static readonly object _eventActivate = new object();

		// Token: 0x04002503 RID: 9475
		private static readonly object _eventDeactivate = new object();

		// Token: 0x04002504 RID: 9476
		private bool _active;
	}
}
