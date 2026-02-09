using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms
{
	// Token: 0x02000265 RID: 613
	[ProvideProperty("HelpString", typeof(Control))]
	[ProvideProperty("HelpKeyword", typeof(Control))]
	[ProvideProperty("HelpNavigator", typeof(Control))]
	[ProvideProperty("ShowHelp", typeof(Control))]
	[ToolboxItemFilter("System.Windows.Forms")]
	[SRDescription("DescriptionHelpProvider")]
	public class HelpProvider : Component, IExtenderProvider
	{
		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x000B28D1 File Offset: 0x000B0AD1
		// (set) Token: 0x060024D2 RID: 9426 RVA: 0x000B28D9 File Offset: 0x000B0AD9
		[Localizable(true)]
		[DefaultValue(null)]
		[Editor("System.Windows.Forms.Design.HelpNamespaceEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRDescription("HelpProviderHelpNamespaceDescr")]
		public virtual string HelpNamespace
		{
			get
			{
				return this.helpNamespace;
			}
			set
			{
				this.helpNamespace = value;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000B28E2 File Offset: 0x000B0AE2
		// (set) Token: 0x060024D4 RID: 9428 RVA: 0x000B28EA File Offset: 0x000B0AEA
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000B28F3 File Offset: 0x000B0AF3
		public virtual bool CanExtend(object target)
		{
			return target is Control;
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x000B28FE File Offset: 0x000B0AFE
		[DefaultValue(null)]
		[Localizable(true)]
		[SRDescription("HelpProviderHelpKeywordDescr")]
		public virtual string GetHelpKeyword(Control ctl)
		{
			return (string)this.keywords[ctl];
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x000B2914 File Offset: 0x000B0B14
		[DefaultValue(HelpNavigator.AssociateIndex)]
		[Localizable(true)]
		[SRDescription("HelpProviderNavigatorDescr")]
		public virtual HelpNavigator GetHelpNavigator(Control ctl)
		{
			object obj = this.navigators[ctl];
			if (obj != null)
			{
				return (HelpNavigator)obj;
			}
			return HelpNavigator.AssociateIndex;
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000B293D File Offset: 0x000B0B3D
		[DefaultValue(null)]
		[Localizable(true)]
		[SRDescription("HelpProviderHelpStringDescr")]
		public virtual string GetHelpString(Control ctl)
		{
			return (string)this.helpStrings[ctl];
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000B2950 File Offset: 0x000B0B50
		[Localizable(true)]
		[SRDescription("HelpProviderShowHelpDescr")]
		public virtual bool GetShowHelp(Control ctl)
		{
			object obj = this.showHelp[ctl];
			return obj != null && (bool)obj;
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000B2978 File Offset: 0x000B0B78
		private void OnControlHelp(object sender, HelpEventArgs hevent)
		{
			Control control = (Control)sender;
			string helpString = this.GetHelpString(control);
			string helpKeyword = this.GetHelpKeyword(control);
			HelpNavigator helpNavigator = this.GetHelpNavigator(control);
			if (!this.GetShowHelp(control))
			{
				return;
			}
			if (Control.MouseButtons != MouseButtons.None && helpString != null && helpString.Length > 0)
			{
				Help.ShowPopup(control, helpString, hevent.MousePos);
				hevent.Handled = true;
			}
			if (!hevent.Handled && this.helpNamespace != null)
			{
				if (helpKeyword != null && helpKeyword.Length > 0)
				{
					Help.ShowHelp(control, this.helpNamespace, helpNavigator, helpKeyword);
					hevent.Handled = true;
				}
				if (!hevent.Handled)
				{
					Help.ShowHelp(control, this.helpNamespace, helpNavigator);
					hevent.Handled = true;
				}
			}
			if (!hevent.Handled && helpString != null && helpString.Length > 0)
			{
				Help.ShowPopup(control, helpString, hevent.MousePos);
				hevent.Handled = true;
			}
			if (!hevent.Handled && this.helpNamespace != null)
			{
				Help.ShowHelp(control, this.helpNamespace);
				hevent.Handled = true;
			}
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000B2A74 File Offset: 0x000B0C74
		private void OnQueryAccessibilityHelp(object sender, QueryAccessibilityHelpEventArgs e)
		{
			Control ctl = (Control)sender;
			e.HelpString = this.GetHelpString(ctl);
			e.HelpKeyword = this.GetHelpKeyword(ctl);
			e.HelpNamespace = this.HelpNamespace;
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000B2AAE File Offset: 0x000B0CAE
		public virtual void SetHelpString(Control ctl, string helpString)
		{
			this.helpStrings[ctl] = helpString;
			if (helpString != null && helpString.Length > 0)
			{
				this.SetShowHelp(ctl, true);
			}
			this.UpdateEventBinding(ctl);
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000B2AD8 File Offset: 0x000B0CD8
		public virtual void SetHelpKeyword(Control ctl, string keyword)
		{
			this.keywords[ctl] = keyword;
			if (keyword != null && keyword.Length > 0)
			{
				this.SetShowHelp(ctl, true);
			}
			this.UpdateEventBinding(ctl);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000B2B04 File Offset: 0x000B0D04
		public virtual void SetHelpNavigator(Control ctl, HelpNavigator navigator)
		{
			if (!ClientUtils.IsEnumValid(navigator, (int)navigator, -2147483647, -2147483641))
			{
				throw new InvalidEnumArgumentException("navigator", (int)navigator, typeof(HelpNavigator));
			}
			this.navigators[ctl] = navigator;
			this.SetShowHelp(ctl, true);
			this.UpdateEventBinding(ctl);
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000B2B60 File Offset: 0x000B0D60
		public virtual void SetShowHelp(Control ctl, bool value)
		{
			this.showHelp[ctl] = value;
			this.UpdateEventBinding(ctl);
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000B2B7B File Offset: 0x000B0D7B
		internal virtual bool ShouldSerializeShowHelp(Control ctl)
		{
			return this.showHelp.ContainsKey(ctl);
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000B2B89 File Offset: 0x000B0D89
		public virtual void ResetShowHelp(Control ctl)
		{
			this.showHelp.Remove(ctl);
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x000B2B98 File Offset: 0x000B0D98
		private void UpdateEventBinding(Control ctl)
		{
			if (this.GetShowHelp(ctl) && !this.boundControls.ContainsKey(ctl))
			{
				ctl.HelpRequested += this.OnControlHelp;
				ctl.QueryAccessibilityHelp += this.OnQueryAccessibilityHelp;
				this.boundControls[ctl] = ctl;
				return;
			}
			if (!this.GetShowHelp(ctl) && this.boundControls.ContainsKey(ctl))
			{
				ctl.HelpRequested -= this.OnControlHelp;
				ctl.QueryAccessibilityHelp -= this.OnQueryAccessibilityHelp;
				this.boundControls.Remove(ctl);
			}
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x000B2C38 File Offset: 0x000B0E38
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", HelpNamespace: " + this.HelpNamespace;
		}

		// Token: 0x04000FE2 RID: 4066
		private string helpNamespace;

		// Token: 0x04000FE3 RID: 4067
		private Hashtable helpStrings = new Hashtable();

		// Token: 0x04000FE4 RID: 4068
		private Hashtable showHelp = new Hashtable();

		// Token: 0x04000FE5 RID: 4069
		private Hashtable boundControls = new Hashtable();

		// Token: 0x04000FE6 RID: 4070
		private Hashtable keywords = new Hashtable();

		// Token: 0x04000FE7 RID: 4071
		private Hashtable navigators = new Hashtable();

		// Token: 0x04000FE8 RID: 4072
		private object userData;
	}
}
