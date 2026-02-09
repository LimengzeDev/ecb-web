using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Web.UI;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000033 RID: 51
	public abstract class TreeBase : BaseChildNode
	{
		// Token: 0x06000345 RID: 837 RVA: 0x0000F634 File Offset: 0x0000E634
		public TreeBase()
		{
			this._HoverStyle = new CssCollection();
			this._DefaultStyle = new CssCollection();
			this._SelectedStyle = new CssCollection();
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000F668 File Offset: 0x0000E668
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000F67C File Offset: 0x0000E67C
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ChildHoverStyle")]
		[Category("Styles")]
		public CssCollection HoverStyle
		{
			get
			{
				return this._HoverStyle;
			}
			set
			{
				this._HoverStyle = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					((IStateManager)this._HoverStyle).TrackViewState();
					this._HoverStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000F6B0 File Offset: 0x0000E6B0
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000F6C4 File Offset: 0x0000E6C4
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ChildDefaultStyle")]
		[Category("Styles")]
		[DefaultValue(typeof(CssCollection), "")]
		public CssCollection DefaultStyle
		{
			get
			{
				return this._DefaultStyle;
			}
			set
			{
				this._DefaultStyle = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					((IStateManager)this._DefaultStyle).TrackViewState();
					this._DefaultStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000F6F8 File Offset: 0x0000E6F8
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000F70C File Offset: 0x0000E70C
		[ResDescription("ChildSelectedStyle")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Styles")]
		[DefaultValue(typeof(CssCollection), "")]
		public CssCollection SelectedStyle
		{
			get
			{
				return this._SelectedStyle;
			}
			set
			{
				this._SelectedStyle = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					((IStateManager)this._SelectedStyle).TrackViewState();
					this._SelectedStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000F740 File Offset: 0x0000E740
		public override object Parent
		{
			get
			{
				return this._Parent;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000F754 File Offset: 0x0000E754
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000F784 File Offset: 0x0000E784
		[DefaultValue("")]
		[Category("Appearance")]
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		[ResDescription("TreeImageUrl")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string ImageUrl
		{
			get
			{
				object obj = base.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000F7A4 File Offset: 0x0000E7A4
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000F7D4 File Offset: 0x0000E7D4
		[DefaultValue("")]
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		[ResDescription("TreeSelectedImageUrl")]
		public string SelectedImageUrl
		{
			get
			{
				object obj = base.ViewState["SelectedImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["SelectedImageUrl"] = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000F7F4 File Offset: 0x0000E7F4
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000F824 File Offset: 0x0000E824
		[Category("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		[ResDescription("TreeExpandedImageUrl")]
		public string ExpandedImageUrl
		{
			get
			{
				object obj = base.ViewState["ExpandedImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ExpandedImageUrl"] = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000F844 File Offset: 0x0000E844
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000F874 File Offset: 0x0000E874
		[ResDescription("TreeTarget")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		public string Target
		{
			get
			{
				object obj = base.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Target"] = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000F894 File Offset: 0x0000E894
		// (set) Token: 0x06000356 RID: 854 RVA: 0x0000F8C4 File Offset: 0x0000E8C4
		[Editor(typeof(NodeTypeEditor), typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeChildType")]
		[Category("Data")]
		[DefaultValue("")]
		public string ChildType
		{
			get
			{
				object obj = base.ViewState["ChildType"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ChildType"] = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000F8E4 File Offset: 0x0000E8E4
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0000F910 File Offset: 0x0000E910
		[DefaultValue(false)]
		[ResDescription("TreeCheckBox")]
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool CheckBox
		{
			get
			{
				object obj = base.ViewState["CheckBox"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["CheckBox"] = value;
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000F934 File Offset: 0x0000E934
		public override object Clone()
		{
			TreeBase treeBase = (TreeBase)base.Clone();
			treeBase._DefaultStyle = (CssCollection)this._DefaultStyle.Clone();
			treeBase._HoverStyle = (CssCollection)this._HoverStyle.Clone();
			treeBase._SelectedStyle = (CssCollection)this._SelectedStyle.Clone();
			return treeBase;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000F990 File Offset: 0x0000E990
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000F9A0 File Offset: 0x0000E9A0
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000F9B0 File Offset: 0x0000E9B0
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000F9C0 File Offset: 0x0000E9C0
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.DefaultStyle).LoadViewState(array[1]);
				((IStateManager)this.HoverStyle).LoadViewState(array[2]);
				((IStateManager)this.SelectedStyle).LoadViewState(array[3]);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000FA0C File Offset: 0x0000EA0C
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				((IStateManager)this.DefaultStyle).SaveViewState(),
				((IStateManager)this.HoverStyle).SaveViewState(),
				((IStateManager)this.SelectedStyle).SaveViewState()
			};
			foreach (object obj in array)
			{
				if (obj != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000FA78 File Offset: 0x0000EA78
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.DefaultStyle).TrackViewState();
			((IStateManager)this.HoverStyle).TrackViewState();
			((IStateManager)this.SelectedStyle).TrackViewState();
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000FAAC File Offset: 0x0000EAAC
		internal object GetStateVar(string att)
		{
			if (att.EndsWith("Style"))
			{
				Type type = base.GetType();
				BindingFlags invokeAttr = BindingFlags.GetProperty;
				Binder binder = null;
				object[] args = new object[0];
				return type.InvokeMember(att, invokeAttr, binder, this, args);
			}
			return base.ViewState[att];
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000FAF0 File Offset: 0x0000EAF0
		protected override void AddAttributesToRender(HtmlTextWriter output)
		{
			string cssText = this.DefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				output.AddAttribute("DefaultStyle", cssText);
			}
			cssText = this.HoverStyle.CssText;
			if (cssText != string.Empty)
			{
				output.AddAttribute("HoverStyle", cssText);
			}
			cssText = this.SelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				output.AddAttribute("SelectedStyle", cssText);
			}
			if (this.ImageUrl != string.Empty)
			{
				output.AddAttribute("ImageUrl", this.ImageUrl);
			}
			if (this.SelectedImageUrl != string.Empty)
			{
				output.AddAttribute("SelectedImageUrl", this.SelectedImageUrl);
			}
			if (this.ExpandedImageUrl != string.Empty)
			{
				output.AddAttribute("ExpandedImageUrl", this.ExpandedImageUrl);
			}
			if (this.ChildType != string.Empty)
			{
				output.AddAttribute("ChildType", this.ChildType);
			}
			if (this.Target != string.Empty)
			{
				output.AddAttribute("Target", this.Target);
			}
			if (base.ViewState["CheckBox"] != null)
			{
				output.AddAttribute("CheckBox", this.CheckBox.ToString());
			}
			base.AddAttributesToRender(output);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000FC50 File Offset: 0x0000EC50
		protected internal override void SetViewStateDirty()
		{
			this.DefaultStyle.Dirty = true;
			this.HoverStyle.Dirty = true;
			this.SelectedStyle.Dirty = true;
			base.SetViewStateDirty();
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000FC88 File Offset: 0x0000EC88
		protected internal override void SetViewStateClean()
		{
			this.DefaultStyle.Dirty = true;
			this.HoverStyle.Dirty = true;
			this.SelectedStyle.Dirty = true;
			base.SetViewStateClean();
		}

		// Token: 0x0400008A RID: 138
		private CssCollection _HoverStyle;

		// Token: 0x0400008B RID: 139
		private CssCollection _DefaultStyle;

		// Token: 0x0400008C RID: 140
		private CssCollection _SelectedStyle;

		// Token: 0x0400008D RID: 141
		internal object _Parent;
	}
}
