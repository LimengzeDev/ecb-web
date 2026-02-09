using System;
using System.ComponentModel;
using System.Reflection;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200000E RID: 14
	[DefaultProperty("ID")]
	public abstract class BaseChildNode : ICloneable, IStateManager
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00003B9C File Offset: 0x00002B9C
		public override string ToString()
		{
			if (this.ID != string.Empty)
			{
				return this.ID;
			}
			return base.GetType().Name;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000091 RID: 145
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public abstract object Parent { get; }

		// Token: 0x06000092 RID: 146 RVA: 0x00003BD0 File Offset: 0x00002BD0
		protected virtual void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.ID != string.Empty)
			{
				writer.AddAttribute("ID", this.ID);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003C00 File Offset: 0x00002C00
		protected virtual void WriteAttributes(HtmlTextWriter writer)
		{
			if (this.ID != string.Empty)
			{
				writer.WriteAttribute("ID", this.ID);
			}
		}

		// Token: 0x06000094 RID: 148
		protected abstract void RenderUpLevelPath(HtmlTextWriter writer);

		// Token: 0x06000095 RID: 149
		protected abstract void RenderDownLevelPath(HtmlTextWriter writer);

		// Token: 0x06000096 RID: 150
		protected abstract void RenderDesignerPath(HtmlTextWriter writer);

		// Token: 0x06000097 RID: 151 RVA: 0x00003C30 File Offset: 0x00002C30
		protected internal virtual void Render(HtmlTextWriter writer, RenderPathID pathID)
		{
			switch (pathID)
			{
			case RenderPathID.DownLevelPath:
				this.RenderDownLevelPath(writer);
				return;
			case RenderPathID.UpLevelPath:
				this.RenderUpLevelPath(writer);
				return;
			case RenderPathID.DesignerPath:
				this.RenderDesignerPath(writer);
				return;
			default:
				return;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003C6C File Offset: 0x00002C6C
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00003C9C File Offset: 0x00002C9C
		[ParenthesizePropertyName(true)]
		[DefaultValue("")]
		[ResDescription("BaseID")]
		public virtual string ID
		{
			get
			{
				object obj = this.ViewState["ID"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ID"] = value;
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003CBC File Offset: 0x00002CBC
		protected internal virtual void SetViewStateDirty()
		{
			if (this._ViewState != null)
			{
				foreach (object obj in this.ViewState.Values)
				{
					StateItem stateItem = (StateItem)obj;
					stateItem.IsDirty = true;
				}
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003D30 File Offset: 0x00002D30
		protected internal virtual void SetViewStateClean()
		{
			if (this._ViewState != null)
			{
				foreach (object obj in this.ViewState.Values)
				{
					StateItem stateItem = (StateItem)obj;
					stateItem.IsDirty = false;
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003DA4 File Offset: 0x00002DA4
		public virtual object Clone()
		{
			BaseChildNode baseChildNode = (BaseChildNode)Activator.CreateInstance(base.GetType(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
			baseChildNode._IsTrackingViewState = this._IsTrackingViewState;
			if (this._ViewState != null)
			{
				StateBag viewState = baseChildNode.ViewState;
				foreach (object obj in this.ViewState.Keys)
				{
					string key = (string)obj;
					object obj2 = this.ViewState[key];
					if (obj2 is ICloneable)
					{
						obj2 = ((ICloneable)obj2).Clone();
					}
					viewState[key] = obj2;
				}
			}
			return baseChildNode;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003E6C File Offset: 0x00002E6C
		protected StateBag ViewState
		{
			get
			{
				if (this._ViewState == null)
				{
					this._ViewState = new StateBag();
					if (((IStateManager)this).IsTrackingViewState)
					{
						((IStateManager)this._ViewState).TrackViewState();
					}
				}
				return this._ViewState;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003EA8 File Offset: 0x00002EA8
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003EBC File Offset: 0x00002EBC
		protected virtual void LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003ED8 File Offset: 0x00002ED8
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003EEC File Offset: 0x00002EEC
		protected virtual object SaveViewState()
		{
			if (this._ViewState != null)
			{
				return ((IStateManager)this._ViewState).SaveViewState();
			}
			return null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00003F10 File Offset: 0x00002F10
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003F24 File Offset: 0x00002F24
		protected virtual void TrackViewState()
		{
			this._IsTrackingViewState = true;
			if (this._ViewState != null)
			{
				((IStateManager)this._ViewState).TrackViewState();
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003F4C File Offset: 0x00002F4C
		bool IStateManager.get_IsTrackingViewState()
		{
			return this._IsTrackingViewState;
		}

		// Token: 0x0400001F RID: 31
		private bool _IsTrackingViewState = false;

		// Token: 0x04000020 RID: 32
		private StateBag _ViewState;
	}
}
