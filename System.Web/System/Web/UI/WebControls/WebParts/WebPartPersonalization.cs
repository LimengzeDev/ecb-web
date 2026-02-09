using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration.Provider;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AA RID: 1450
	[TypeConverter(typeof(EmptyStringExpandableObjectConverter))]
	public class WebPartPersonalization
	{
		// Token: 0x06004960 RID: 18784 RVA: 0x000F3E4B File Offset: 0x000F204B
		public WebPartPersonalization(WebPartManager owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._enabled = true;
		}

		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x06004961 RID: 18785 RVA: 0x000F3E70 File Offset: 0x000F2070
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanEnterSharedScope
		{
			get
			{
				IDictionary userCapabilities = this.UserCapabilities;
				return userCapabilities != null && userCapabilities.Contains(WebPartPersonalization.EnterSharedScopeUserCapability);
			}
		}

		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x06004962 RID: 18786 RVA: 0x000F3E97 File Offset: 0x000F2097
		// (set) Token: 0x06004963 RID: 18787 RVA: 0x000F3EA0 File Offset: 0x000F20A0
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[WebSysDescription("WebPartPersonalization_Enabled")]
		public virtual bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				if (!this.WebPartManager.DesignMode && this._initializedSet && value != this.Enabled)
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_MustSetBeforeInit", new object[]
					{
						"Enabled",
						"WebPartPersonalization"
					}));
				}
				this._enabled = value;
			}
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x06004964 RID: 18788 RVA: 0x000F3EF8 File Offset: 0x000F20F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool HasPersonalizationState
		{
			get
			{
				if (this._provider == null)
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CantUsePropertyBeforeInit", new object[]
					{
						"HasPersonalizationState",
						"WebPartPersonalization"
					}));
				}
				Page page = this.WebPartManager.Page;
				if (page == null)
				{
					throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
					{
						"WebPartManager.Page"
					}));
				}
				HttpRequest requestInternal = page.RequestInternal;
				if (requestInternal == null)
				{
					throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
					{
						"WebPartManager.Page.Request"
					}));
				}
				PersonalizationStateQuery personalizationStateQuery = new PersonalizationStateQuery();
				personalizationStateQuery.PathToMatch = requestInternal.AppRelativeCurrentExecutionFilePath;
				if (this.Scope == PersonalizationScope.User && requestInternal.IsAuthenticated)
				{
					personalizationStateQuery.UsernameToMatch = page.User.Identity.Name;
				}
				return this._provider.GetCountOfState(this.Scope, personalizationStateQuery) > 0;
			}
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06004965 RID: 18789 RVA: 0x000F3FD5 File Offset: 0x000F21D5
		// (set) Token: 0x06004966 RID: 18790 RVA: 0x000F3FE0 File Offset: 0x000F21E0
		[DefaultValue(PersonalizationScope.User)]
		[NotifyParentProperty(true)]
		[WebSysDescription("WebPartPersonalization_InitialScope")]
		public virtual PersonalizationScope InitialScope
		{
			get
			{
				return this._initialScope;
			}
			set
			{
				if (value < PersonalizationScope.User || value > PersonalizationScope.Shared)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (!this.WebPartManager.DesignMode && this._initializedSet && value != this.InitialScope)
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_MustSetBeforeInit", new object[]
					{
						"InitialScope",
						"WebPartPersonalization"
					}));
				}
				this._initialScope = value;
			}
		}

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06004967 RID: 18791 RVA: 0x000F404B File Offset: 0x000F224B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsEnabled
		{
			get
			{
				return this.IsInitialized;
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06004968 RID: 18792 RVA: 0x000F4053 File Offset: 0x000F2253
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected bool IsInitialized
		{
			get
			{
				return this._initialized;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06004969 RID: 18793 RVA: 0x000F405C File Offset: 0x000F225C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsModifiable
		{
			get
			{
				IDictionary userCapabilities = this.UserCapabilities;
				return userCapabilities != null && userCapabilities.Contains(WebPartPersonalization.ModifyStateUserCapability);
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x0600496A RID: 18794 RVA: 0x000F4083 File Offset: 0x000F2283
		// (set) Token: 0x0600496B RID: 18795 RVA: 0x000F409C File Offset: 0x000F229C
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[WebSysDescription("WebPartPersonalization_ProviderName")]
		public virtual string ProviderName
		{
			get
			{
				if (this._providerName == null)
				{
					return string.Empty;
				}
				return this._providerName;
			}
			set
			{
				if (!this.WebPartManager.DesignMode && this._initializedSet && !string.Equals(value, this.ProviderName, StringComparison.Ordinal))
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_MustSetBeforeInit", new object[]
					{
						"ProviderName",
						"WebPartPersonalization"
					}));
				}
				this._providerName = value;
			}
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x0600496C RID: 18796 RVA: 0x000F40FA File Offset: 0x000F22FA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public PersonalizationScope Scope
		{
			get
			{
				return this._currentScope;
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x0600496D RID: 18797 RVA: 0x000F4102 File Offset: 0x000F2302
		internal bool ScopeToggled
		{
			get
			{
				return this._scopeToggled;
			}
		}

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x0600496E RID: 18798 RVA: 0x000F410A File Offset: 0x000F230A
		// (set) Token: 0x0600496F RID: 18799 RVA: 0x000F4112 File Offset: 0x000F2312
		protected bool ShouldResetPersonalizationState
		{
			get
			{
				return this._shouldResetPersonalizationState;
			}
			set
			{
				this._shouldResetPersonalizationState = value;
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06004970 RID: 18800 RVA: 0x000F411B File Offset: 0x000F231B
		protected virtual IDictionary UserCapabilities
		{
			get
			{
				if (this._userCapabilities == null)
				{
					this._userCapabilities = new HybridDictionary();
				}
				return this._userCapabilities;
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06004971 RID: 18801 RVA: 0x000F4136 File Offset: 0x000F2336
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x000F413E File Offset: 0x000F233E
		protected internal virtual void ApplyPersonalizationState()
		{
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ApplyWebPartManagerPersonalization();
			}
		}

		// Token: 0x06004973 RID: 18803 RVA: 0x000F4159 File Offset: 0x000F2359
		protected internal virtual void ApplyPersonalizationState(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ApplyWebPartPersonalization(webPart);
			}
		}

		// Token: 0x06004974 RID: 18804 RVA: 0x000F4184 File Offset: 0x000F2384
		private void ApplyPersonalizationState(Control control, WebPartPersonalization.PersonalizationInfo info)
		{
			ITrackingPersonalizable trackingPersonalizable = control as ITrackingPersonalizable;
			IPersonalizable personalizable = control as IPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginLoad();
			}
			if (personalizable != null && info.CustomProperties != null && info.CustomProperties.Count > 0)
			{
				personalizable.Load(info.CustomProperties);
			}
			if (info.Properties != null && info.Properties.Count > 0)
			{
				BlobPersonalizationState.SetPersonalizedProperties(control, info.Properties);
			}
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.EndLoad();
			}
		}

		// Token: 0x06004975 RID: 18805 RVA: 0x000F41F9 File Offset: 0x000F23F9
		protected virtual void ChangeScope(PersonalizationScope scope)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			if (scope == this._currentScope)
			{
				return;
			}
			if (scope == PersonalizationScope.Shared && !this.CanEnterSharedScope)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CannotEnterSharedScope"));
			}
			this._currentScope = scope;
			this._scopeToggled = true;
		}

		// Token: 0x06004976 RID: 18806 RVA: 0x000F4238 File Offset: 0x000F2438
		protected internal virtual void CopyPersonalizationState(WebPart webPartA, WebPart webPartB)
		{
			if (webPartA == null)
			{
				throw new ArgumentNullException("webPartA");
			}
			if (webPartB == null)
			{
				throw new ArgumentNullException("webPartB");
			}
			if (webPartA.GetType() != webPartB.GetType())
			{
				throw new ArgumentException(SR.GetString("WebPartPersonalization_SameType", new object[]
				{
					"webPartA",
					"webPartB"
				}));
			}
			this.CopyPersonalizationState(webPartA, webPartB);
			GenericWebPart genericWebPart = webPartA as GenericWebPart;
			GenericWebPart genericWebPart2 = webPartB as GenericWebPart;
			if (genericWebPart != null && genericWebPart2 != null)
			{
				Control childControl = genericWebPart.ChildControl;
				Control childControl2 = genericWebPart2.ChildControl;
				if (childControl == null)
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[]
					{
						"ChildControl"
					}), "webPartA");
				}
				if (childControl2 == null)
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[]
					{
						"ChildControl"
					}), "webPartB");
				}
				if (childControl.GetType() != childControl2.GetType())
				{
					throw new ArgumentException(SR.GetString("WebPartPersonalization_SameType", new object[]
					{
						"webPartA.ChildControl",
						"webPartB.ChildControl"
					}));
				}
				this.CopyPersonalizationState(childControl, childControl2);
			}
			this.SetDirty(webPartB);
		}

		// Token: 0x06004977 RID: 18807 RVA: 0x000F4360 File Offset: 0x000F2560
		private void CopyPersonalizationState(Control controlA, Control controlB)
		{
			WebPartPersonalization.PersonalizationInfo info = this.ExtractPersonalizationState(controlA);
			this.ApplyPersonalizationState(controlB, info);
		}

		// Token: 0x06004978 RID: 18808 RVA: 0x000F4380 File Offset: 0x000F2580
		private void DeterminePersonalizationProvider()
		{
			string providerName = this.ProviderName;
			if (string.IsNullOrEmpty(providerName))
			{
				this._provider = PersonalizationAdministration.Provider;
				return;
			}
			PersonalizationProvider personalizationProvider = PersonalizationAdministration.Providers[providerName];
			if (personalizationProvider != null)
			{
				this._provider = personalizationProvider;
				return;
			}
			throw new ProviderException(SR.GetString("WebPartPersonalization_ProviderNotFound", new object[]
			{
				providerName
			}));
		}

		// Token: 0x06004979 RID: 18809 RVA: 0x000F43D8 File Offset: 0x000F25D8
		public void EnsureEnabled(bool ensureModifiable)
		{
			if (!(ensureModifiable ? this.IsModifiable : this.IsEnabled))
			{
				string @string;
				if (ensureModifiable)
				{
					@string = SR.GetString("WebPartPersonalization_PersonalizationNotModifiable");
				}
				else
				{
					@string = SR.GetString("WebPartPersonalization_PersonalizationNotEnabled");
				}
				throw new InvalidOperationException(@string);
			}
		}

		// Token: 0x0600497A RID: 18810 RVA: 0x000F441C File Offset: 0x000F261C
		private void EnsurePersonalizationState()
		{
			if (this._personalizationState == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_PersonalizationStateNotLoaded"));
			}
		}

		// Token: 0x0600497B RID: 18811 RVA: 0x000F4436 File Offset: 0x000F2636
		protected internal virtual void ExtractPersonalizationState()
		{
			if (this.IsEnabled && !this.ShouldResetPersonalizationState)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ExtractWebPartManagerPersonalization();
			}
		}

		// Token: 0x0600497C RID: 18812 RVA: 0x000F4459 File Offset: 0x000F2659
		protected internal virtual void ExtractPersonalizationState(WebPart webPart)
		{
			if (this.IsEnabled && !this.ShouldResetPersonalizationState)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ExtractWebPartPersonalization(webPart);
			}
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x000F4480 File Offset: 0x000F2680
		private WebPartPersonalization.PersonalizationInfo ExtractPersonalizationState(Control control)
		{
			ITrackingPersonalizable trackingPersonalizable = control as ITrackingPersonalizable;
			IPersonalizable personalizable = control as IPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginSave();
			}
			WebPartPersonalization.PersonalizationInfo personalizationInfo = new WebPartPersonalization.PersonalizationInfo();
			if (personalizable != null)
			{
				personalizationInfo.CustomProperties = new PersonalizationDictionary();
				personalizable.Save(personalizationInfo.CustomProperties);
			}
			personalizationInfo.Properties = BlobPersonalizationState.GetPersonalizedProperties(control, PersonalizationScope.Shared);
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.EndSave();
			}
			return personalizationInfo;
		}

		// Token: 0x0600497E RID: 18814 RVA: 0x000F44DB File Offset: 0x000F26DB
		protected internal virtual string GetAuthorizationFilter(string webPartID)
		{
			if (string.IsNullOrEmpty(webPartID))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("webPartID");
			}
			this.EnsureEnabled(false);
			this.EnsurePersonalizationState();
			return this._personalizationState.GetAuthorizationFilter(webPartID);
		}

		// Token: 0x0600497F RID: 18815 RVA: 0x000F4509 File Offset: 0x000F2709
		internal void LoadInternal()
		{
			if (this.Enabled)
			{
				this._currentScope = this.Load();
				this._initialized = true;
			}
			this._initializedSet = true;
		}

		// Token: 0x06004980 RID: 18816 RVA: 0x000F4530 File Offset: 0x000F2730
		protected virtual PersonalizationScope Load()
		{
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_PersonalizationNotEnabled"));
			}
			this.DeterminePersonalizationProvider();
			Page page = this.WebPartManager.Page;
			if (page == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
				{
					"WebPartManager.Page"
				}));
			}
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
				{
					"WebPartManager.Page.Request"
				}));
			}
			if (requestInternal.IsAuthenticated)
			{
				this._userCapabilities = this._provider.DetermineUserCapabilities(this.WebPartManager);
			}
			this._personalizationState = this._provider.LoadPersonalizationState(this.WebPartManager, false);
			if (this._personalizationState == null)
			{
				throw new ProviderException(SR.GetString("WebPartPersonalization_CannotLoadPersonalization"));
			}
			return this._provider.DetermineInitialScope(this.WebPartManager, this._personalizationState);
		}

		// Token: 0x06004981 RID: 18817 RVA: 0x000F4618 File Offset: 0x000F2818
		public virtual void ResetPersonalizationState()
		{
			this.EnsureEnabled(true);
			if (this._provider == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CantCallMethodBeforeInit", new object[]
				{
					"ResetPersonalizationState",
					"WebPartPersonalization"
				}));
			}
			this._provider.ResetPersonalizationState(this.WebPartManager);
			this.ShouldResetPersonalizationState = true;
			Page page = this.WebPartManager.Page;
			if (page == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
				{
					"WebPartManager.Page"
				}));
			}
			this.TransferToCurrentPage(page);
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x000F46A6 File Offset: 0x000F28A6
		internal void SaveInternal()
		{
			if (this.IsModifiable)
			{
				this.Save();
			}
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x000F46B8 File Offset: 0x000F28B8
		protected virtual void Save()
		{
			this.EnsureEnabled(true);
			this.EnsurePersonalizationState();
			if (this._provider == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CantCallMethodBeforeInit", new object[]
				{
					"Save",
					"WebPartPersonalization"
				}));
			}
			if (this._personalizationState.IsDirty && !this.ShouldResetPersonalizationState)
			{
				this._provider.SavePersonalizationState(this._personalizationState);
			}
		}

		// Token: 0x06004984 RID: 18820 RVA: 0x000F4726 File Offset: 0x000F2926
		protected internal virtual void SetDirty()
		{
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.SetWebPartManagerDirty();
			}
		}

		// Token: 0x06004985 RID: 18821 RVA: 0x000F4741 File Offset: 0x000F2941
		protected internal virtual void SetDirty(WebPart webPart)
		{
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.SetWebPartDirty(webPart);
			}
		}

		// Token: 0x06004986 RID: 18822 RVA: 0x000F4760 File Offset: 0x000F2960
		public virtual void ToggleScope()
		{
			this.EnsureEnabled(false);
			Page page = this.WebPartManager.Page;
			if (page == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
				{
					"WebPartManager.Page"
				}));
			}
			if (page.IsExportingWebPart)
			{
				return;
			}
			Page previousPage = page.PreviousPage;
			if (previousPage != null && !previousPage.IsCrossPagePostBack)
			{
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(previousPage);
				if (currentWebPartManager != null && currentWebPartManager.Personalization.ScopeToggled)
				{
					return;
				}
			}
			if (this._currentScope == PersonalizationScope.Shared)
			{
				this.ChangeScope(PersonalizationScope.User);
			}
			else
			{
				this.ChangeScope(PersonalizationScope.Shared);
			}
			this.TransferToCurrentPage(page);
		}

		// Token: 0x06004987 RID: 18823 RVA: 0x000F47F4 File Offset: 0x000F29F4
		private void TransferToCurrentPage(Page page)
		{
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[]
				{
					"WebPartManager.Page.Request"
				}));
			}
			string text = requestInternal.CurrentExecutionFilePath;
			if (page.Form == null || string.Equals(page.Form.Method, "post", StringComparison.OrdinalIgnoreCase))
			{
				string clientQueryString = page.ClientQueryString;
				if (!string.IsNullOrEmpty(clientQueryString))
				{
					text = text + "?" + clientQueryString;
				}
			}
			IScriptManager scriptManager = page.ScriptManager;
			if (scriptManager != null && scriptManager.IsInAsyncPostBack)
			{
				requestInternal.Response.Redirect(text);
				return;
			}
			page.Server.Transfer(text, false);
		}

		// Token: 0x0400279B RID: 10139
		public static readonly WebPartUserCapability ModifyStateUserCapability = new WebPartUserCapability("modifyState");

		// Token: 0x0400279C RID: 10140
		public static readonly WebPartUserCapability EnterSharedScopeUserCapability = new WebPartUserCapability("enterSharedScope");

		// Token: 0x0400279D RID: 10141
		private WebPartManager _owner;

		// Token: 0x0400279E RID: 10142
		private bool _enabled;

		// Token: 0x0400279F RID: 10143
		private string _providerName;

		// Token: 0x040027A0 RID: 10144
		private PersonalizationScope _initialScope;

		// Token: 0x040027A1 RID: 10145
		private bool _initialized;

		// Token: 0x040027A2 RID: 10146
		private bool _initializedSet;

		// Token: 0x040027A3 RID: 10147
		private PersonalizationProvider _provider;

		// Token: 0x040027A4 RID: 10148
		private PersonalizationScope _currentScope;

		// Token: 0x040027A5 RID: 10149
		private IDictionary _userCapabilities;

		// Token: 0x040027A6 RID: 10150
		private PersonalizationState _personalizationState;

		// Token: 0x040027A7 RID: 10151
		private bool _scopeToggled;

		// Token: 0x040027A8 RID: 10152
		private bool _shouldResetPersonalizationState;

		// Token: 0x020009FD RID: 2557
		private sealed class PersonalizationInfo
		{
			// Token: 0x04003A31 RID: 14897
			public IDictionary Properties;

			// Token: 0x04003A32 RID: 14898
			public PersonalizationDictionary CustomProperties;
		}
	}
}
