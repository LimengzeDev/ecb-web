using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Internal;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Internal;

namespace System.Windows.Forms
{
	// Token: 0x0200023C RID: 572
	[ProvideProperty("IconPadding", typeof(Control))]
	[ProvideProperty("IconAlignment", typeof(Control))]
	[ProvideProperty("Error", typeof(Control))]
	[ToolboxItemFilter("System.Windows.Forms")]
	[ComplexBindingProperties("DataSource", "DataMember")]
	[SRDescription("DescriptionErrorProvider")]
	public class ErrorProvider : Component, IExtenderProvider, ISupportInitialize
	{
		// Token: 0x060021C9 RID: 8649 RVA: 0x000A5560 File Offset: 0x000A3760
		public ErrorProvider()
		{
			this.icon = ErrorProvider.DefaultIcon;
			this.blinkRate = 250;
			this.blinkStyle = ErrorBlinkStyle.BlinkIfDifferentError;
			this.currentChanged = new EventHandler(this.ErrorManager_CurrentChanged);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x000A55CA File Offset: 0x000A37CA
		public ErrorProvider(ContainerControl parentControl) : this()
		{
			this.parentControl = parentControl;
			this.propChangedEvent = new EventHandler(this.ParentControl_BindingContextChanged);
			parentControl.BindingContextChanged += this.propChangedEvent;
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000A55F7 File Offset: 0x000A37F7
		public ErrorProvider(IContainer container) : this()
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x17000815 RID: 2069
		// (set) Token: 0x060021CC RID: 8652 RVA: 0x000A5614 File Offset: 0x000A3814
		public override ISite Site
		{
			set
			{
				base.Site = value;
				if (value == null)
				{
					return;
				}
				IDesignerHost designerHost = value.GetService(typeof(IDesignerHost)) as IDesignerHost;
				if (designerHost != null)
				{
					IComponent rootComponent = designerHost.RootComponent;
					if (rootComponent is ContainerControl)
					{
						this.ContainerControl = (ContainerControl)rootComponent;
					}
				}
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x000A5660 File Offset: 0x000A3860
		// (set) Token: 0x060021CE RID: 8654 RVA: 0x000A5674 File Offset: 0x000A3874
		[SRCategory("CatBehavior")]
		[DefaultValue(ErrorBlinkStyle.BlinkIfDifferentError)]
		[SRDescription("ErrorProviderBlinkStyleDescr")]
		public ErrorBlinkStyle BlinkStyle
		{
			get
			{
				if (this.blinkRate == 0)
				{
					return ErrorBlinkStyle.NeverBlink;
				}
				return this.blinkStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ErrorBlinkStyle));
				}
				if (this.blinkRate == 0)
				{
					value = ErrorBlinkStyle.NeverBlink;
				}
				if (this.blinkStyle == value)
				{
					return;
				}
				if (value == ErrorBlinkStyle.AlwaysBlink)
				{
					this.showIcon = true;
					this.blinkStyle = ErrorBlinkStyle.AlwaysBlink;
					using (IEnumerator enumerator = this.windows.Values.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							ErrorProvider.ErrorWindow errorWindow = (ErrorProvider.ErrorWindow)obj;
							errorWindow.StartBlinking();
						}
						return;
					}
				}
				if (this.blinkStyle == ErrorBlinkStyle.AlwaysBlink)
				{
					this.blinkStyle = value;
					using (IEnumerator enumerator2 = this.windows.Values.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							ErrorProvider.ErrorWindow errorWindow2 = (ErrorProvider.ErrorWindow)obj2;
							errorWindow2.StopBlinking();
						}
						return;
					}
				}
				this.blinkStyle = value;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x000A5784 File Offset: 0x000A3984
		// (set) Token: 0x060021D0 RID: 8656 RVA: 0x000A578C File Offset: 0x000A398C
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[SRDescription("ErrorProviderContainerControlDescr")]
		public ContainerControl ContainerControl
		{
			[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
			[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
			get
			{
				return this.parentControl;
			}
			set
			{
				if (this.parentControl != value)
				{
					if (this.parentControl != null)
					{
						this.parentControl.BindingContextChanged -= this.propChangedEvent;
					}
					this.parentControl = value;
					if (this.parentControl != null)
					{
						this.parentControl.BindingContextChanged += this.propChangedEvent;
					}
					this.Set_ErrorManager(this.DataSource, this.DataMember, true);
				}
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060021D1 RID: 8657 RVA: 0x000A57EE File Offset: 0x000A39EE
		// (set) Token: 0x060021D2 RID: 8658 RVA: 0x000A57F6 File Offset: 0x000A39F6
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("ControlRightToLeftDescr")]
		public virtual bool RightToLeft
		{
			get
			{
				return this.rightToLeft;
			}
			set
			{
				if (value != this.rightToLeft)
				{
					this.rightToLeft = value;
					this.OnRightToLeftChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1400017E RID: 382
		// (add) Token: 0x060021D3 RID: 8659 RVA: 0x000A5813 File Offset: 0x000A3A13
		// (remove) Token: 0x060021D4 RID: 8660 RVA: 0x000A582C File Offset: 0x000A3A2C
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnRightToLeftChangedDescr")]
		public event EventHandler RightToLeftChanged
		{
			add
			{
				this.onRightToLeftChanged = (EventHandler)Delegate.Combine(this.onRightToLeftChanged, value);
			}
			remove
			{
				this.onRightToLeftChanged = (EventHandler)Delegate.Remove(this.onRightToLeftChanged, value);
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x000A5845 File Offset: 0x000A3A45
		// (set) Token: 0x060021D6 RID: 8662 RVA: 0x000A584D File Offset: 0x000A3A4D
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

		// Token: 0x060021D7 RID: 8663 RVA: 0x000A5858 File Offset: 0x000A3A58
		private void Set_ErrorManager(object newDataSource, string newDataMember, bool force)
		{
			if (this.inSetErrorManager)
			{
				return;
			}
			this.inSetErrorManager = true;
			try
			{
				bool flag = this.DataSource != newDataSource;
				bool flag2 = this.DataMember != newDataMember;
				if (flag || flag2 || force)
				{
					this.dataSource = newDataSource;
					this.dataMember = newDataMember;
					if (this.initializing)
					{
						this.setErrorManagerOnEndInit = true;
					}
					else
					{
						this.UnwireEvents(this.errorManager);
						if (this.parentControl != null && this.dataSource != null && this.parentControl.BindingContext != null)
						{
							this.errorManager = this.parentControl.BindingContext[this.dataSource, this.dataMember];
						}
						else
						{
							this.errorManager = null;
						}
						this.WireEvents(this.errorManager);
						if (this.errorManager != null)
						{
							this.UpdateBinding();
						}
					}
				}
			}
			finally
			{
				this.inSetErrorManager = false;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000A5944 File Offset: 0x000A3B44
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x000A594C File Offset: 0x000A3B4C
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[AttributeProvider(typeof(IListSource))]
		[SRDescription("ErrorProviderDataSourceDescr")]
		public object DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				if (this.parentControl != null && value != null && !string.IsNullOrEmpty(this.dataMember))
				{
					try
					{
						this.errorManager = this.parentControl.BindingContext[value, this.dataMember];
					}
					catch (ArgumentException)
					{
						this.dataMember = "";
					}
				}
				this.Set_ErrorManager(value, this.DataMember, false);
			}
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x000A59BC File Offset: 0x000A3BBC
		private bool ShouldSerializeDataSource()
		{
			return this.dataSource != null;
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000A59C7 File Offset: 0x000A3BC7
		// (set) Token: 0x060021DC RID: 8668 RVA: 0x000A59CF File Offset: 0x000A3BCF
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRDescription("ErrorProviderDataMemberDescr")]
		public string DataMember
		{
			get
			{
				return this.dataMember;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				this.Set_ErrorManager(this.DataSource, value, false);
			}
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x000A59E9 File Offset: 0x000A3BE9
		private bool ShouldSerializeDataMember()
		{
			return this.dataMember != null && this.dataMember.Length != 0;
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x000A5A03 File Offset: 0x000A3C03
		public void BindToDataAndErrors(object newDataSource, string newDataMember)
		{
			this.Set_ErrorManager(newDataSource, newDataMember, false);
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x000A5A10 File Offset: 0x000A3C10
		private void WireEvents(BindingManagerBase listManager)
		{
			if (listManager != null)
			{
				listManager.CurrentChanged += this.currentChanged;
				listManager.BindingComplete += this.ErrorManager_BindingComplete;
				CurrencyManager currencyManager = listManager as CurrencyManager;
				if (currencyManager != null)
				{
					currencyManager.ItemChanged += this.ErrorManager_ItemChanged;
					currencyManager.Bindings.CollectionChanged += this.ErrorManager_BindingsChanged;
				}
			}
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x000A5A74 File Offset: 0x000A3C74
		private void UnwireEvents(BindingManagerBase listManager)
		{
			if (listManager != null)
			{
				listManager.CurrentChanged -= this.currentChanged;
				listManager.BindingComplete -= this.ErrorManager_BindingComplete;
				CurrencyManager currencyManager = listManager as CurrencyManager;
				if (currencyManager != null)
				{
					currencyManager.ItemChanged -= this.ErrorManager_ItemChanged;
					currencyManager.Bindings.CollectionChanged -= this.ErrorManager_BindingsChanged;
				}
			}
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x000A5AD8 File Offset: 0x000A3CD8
		private void ErrorManager_BindingComplete(object sender, BindingCompleteEventArgs e)
		{
			Binding binding = e.Binding;
			if (binding != null && binding.Control != null)
			{
				this.SetError(binding.Control, (e.ErrorText == null) ? string.Empty : e.ErrorText);
			}
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x000A5B18 File Offset: 0x000A3D18
		private void ErrorManager_BindingsChanged(object sender, CollectionChangeEventArgs e)
		{
			this.ErrorManager_CurrentChanged(this.errorManager, e);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x000A5B27 File Offset: 0x000A3D27
		private void ParentControl_BindingContextChanged(object sender, EventArgs e)
		{
			this.Set_ErrorManager(this.DataSource, this.DataMember, true);
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x000A5B3C File Offset: 0x000A3D3C
		public void UpdateBinding()
		{
			this.ErrorManager_CurrentChanged(this.errorManager, EventArgs.Empty);
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x000A5B50 File Offset: 0x000A3D50
		private void ErrorManager_ItemChanged(object sender, ItemChangedEventArgs e)
		{
			BindingsCollection bindings = this.errorManager.Bindings;
			int count = bindings.Count;
			if (e.Index == -1 && this.errorManager.Count == 0)
			{
				for (int i = 0; i < count; i++)
				{
					if (bindings[i].Control != null)
					{
						this.SetError(bindings[i].Control, "");
					}
				}
				return;
			}
			this.ErrorManager_CurrentChanged(sender, e);
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x000A5BC0 File Offset: 0x000A3DC0
		private void ErrorManager_CurrentChanged(object sender, EventArgs e)
		{
			if (this.errorManager.Count == 0)
			{
				return;
			}
			object obj = this.errorManager.Current;
			if (!(obj is IDataErrorInfo))
			{
				return;
			}
			BindingsCollection bindings = this.errorManager.Bindings;
			int count = bindings.Count;
			foreach (object obj2 in this.items.Values)
			{
				ErrorProvider.ControlItem controlItem = (ErrorProvider.ControlItem)obj2;
				controlItem.BlinkPhase = 0;
			}
			Hashtable hashtable = new Hashtable(count);
			for (int i = 0; i < count; i++)
			{
				if (bindings[i].Control != null)
				{
					BindToObject bindToObject = bindings[i].BindToObject;
					string text = ((IDataErrorInfo)obj)[bindToObject.BindingMemberInfo.BindingField];
					if (text == null)
					{
						text = "";
					}
					string text2 = "";
					if (hashtable.Contains(bindings[i].Control))
					{
						text2 = (string)hashtable[bindings[i].Control];
					}
					if (string.IsNullOrEmpty(text2))
					{
						text2 = text;
					}
					else
					{
						text2 = text2 + "\r\n" + text;
					}
					hashtable[bindings[i].Control] = text2;
				}
			}
			foreach (object obj3 in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj3;
				this.SetError((Control)dictionaryEntry.Key, (string)dictionaryEntry.Value);
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x000A5D6C File Offset: 0x000A3F6C
		// (set) Token: 0x060021E8 RID: 8680 RVA: 0x000A5D74 File Offset: 0x000A3F74
		[SRCategory("CatBehavior")]
		[DefaultValue(250)]
		[SRDescription("ErrorProviderBlinkRateDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int BlinkRate
		{
			get
			{
				return this.blinkRate;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("BlinkRate", value, SR.GetString("BlinkRateMustBeZeroOrMore"));
				}
				this.blinkRate = value;
				if (this.blinkRate == 0)
				{
					this.BlinkStyle = ErrorBlinkStyle.NeverBlink;
				}
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x000A5DAC File Offset: 0x000A3FAC
		private static Icon DefaultIcon
		{
			get
			{
				if (ErrorProvider.defaultIcon == null)
				{
					Type typeFromHandle = typeof(ErrorProvider);
					lock (typeFromHandle)
					{
						if (ErrorProvider.defaultIcon == null)
						{
							ErrorProvider.defaultIcon = new Icon(typeof(ErrorProvider), "Error.ico");
						}
					}
				}
				return ErrorProvider.defaultIcon;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x000A5E18 File Offset: 0x000A4018
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x000A5E20 File Offset: 0x000A4020
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ErrorProviderIconDescr")]
		public Icon Icon
		{
			get
			{
				return this.icon;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.icon = value;
				this.DisposeRegion();
				ErrorProvider.ErrorWindow[] array = new ErrorProvider.ErrorWindow[this.windows.Values.Count];
				this.windows.Values.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Update(false);
				}
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x000A5E87 File Offset: 0x000A4087
		internal ErrorProvider.IconRegion Region
		{
			get
			{
				if (this.region == null)
				{
					this.region = new ErrorProvider.IconRegion(this.Icon);
				}
				return this.region;
			}
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x000A5EA8 File Offset: 0x000A40A8
		void ISupportInitialize.BeginInit()
		{
			this.initializing = true;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x000A5EB1 File Offset: 0x000A40B1
		private void EndInitCore()
		{
			this.initializing = false;
			if (this.setErrorManagerOnEndInit)
			{
				this.setErrorManagerOnEndInit = false;
				this.Set_ErrorManager(this.DataSource, this.DataMember, true);
			}
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x000A5EDC File Offset: 0x000A40DC
		void ISupportInitialize.EndInit()
		{
			ISupportInitializeNotification supportInitializeNotification = this.DataSource as ISupportInitializeNotification;
			if (supportInitializeNotification != null && !supportInitializeNotification.IsInitialized)
			{
				supportInitializeNotification.Initialized += this.DataSource_Initialized;
				return;
			}
			this.EndInitCore();
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000A5F1C File Offset: 0x000A411C
		private void DataSource_Initialized(object sender, EventArgs e)
		{
			ISupportInitializeNotification supportInitializeNotification = this.DataSource as ISupportInitializeNotification;
			if (supportInitializeNotification != null)
			{
				supportInitializeNotification.Initialized -= this.DataSource_Initialized;
			}
			this.EndInitCore();
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000A5F50 File Offset: 0x000A4150
		public void Clear()
		{
			ErrorProvider.ErrorWindow[] array = new ErrorProvider.ErrorWindow[this.windows.Values.Count];
			this.windows.Values.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
			this.windows.Clear();
			foreach (object obj in this.items.Values)
			{
				ErrorProvider.ControlItem controlItem = (ErrorProvider.ControlItem)obj;
				if (controlItem != null)
				{
					controlItem.Dispose();
				}
			}
			this.items.Clear();
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x000A6008 File Offset: 0x000A4208
		public bool CanExtend(object extendee)
		{
			return extendee is Control && !(extendee is Form) && !(extendee is ToolBar);
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000A6028 File Offset: 0x000A4228
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Clear();
				this.DisposeRegion();
				this.UnwireEvents(this.errorManager);
			}
			base.Dispose(disposing);
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000A604C File Offset: 0x000A424C
		private void DisposeRegion()
		{
			if (this.region != null)
			{
				this.region.Dispose();
				this.region = null;
			}
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x000A6068 File Offset: 0x000A4268
		private ErrorProvider.ControlItem EnsureControlItem(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			ErrorProvider.ControlItem controlItem = (ErrorProvider.ControlItem)this.items[control];
			if (controlItem == null)
			{
				int value = this.itemIdCounter + 1;
				this.itemIdCounter = value;
				controlItem = new ErrorProvider.ControlItem(this, control, (IntPtr)value);
				this.items[control] = controlItem;
			}
			return controlItem;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000A60C4 File Offset: 0x000A42C4
		internal ErrorProvider.ErrorWindow EnsureErrorWindow(Control parent)
		{
			ErrorProvider.ErrorWindow errorWindow = (ErrorProvider.ErrorWindow)this.windows[parent];
			if (errorWindow == null)
			{
				errorWindow = new ErrorProvider.ErrorWindow(this, parent);
				this.windows[parent] = errorWindow;
			}
			return errorWindow;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000A60FC File Offset: 0x000A42FC
		[DefaultValue("")]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ErrorProviderErrorDescr")]
		public string GetError(Control control)
		{
			return this.EnsureControlItem(control).Error;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000A610A File Offset: 0x000A430A
		[DefaultValue(ErrorIconAlignment.MiddleRight)]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ErrorProviderIconAlignmentDescr")]
		public ErrorIconAlignment GetIconAlignment(Control control)
		{
			return this.EnsureControlItem(control).IconAlignment;
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000A6118 File Offset: 0x000A4318
		[DefaultValue(0)]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ErrorProviderIconPaddingDescr")]
		public int GetIconPadding(Control control)
		{
			return this.EnsureControlItem(control).IconPadding;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000A6126 File Offset: 0x000A4326
		private void ResetIcon()
		{
			this.Icon = ErrorProvider.DefaultIcon;
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x000A6134 File Offset: 0x000A4334
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnRightToLeftChanged(EventArgs e)
		{
			foreach (object obj in this.windows.Values)
			{
				ErrorProvider.ErrorWindow errorWindow = (ErrorProvider.ErrorWindow)obj;
				errorWindow.Update(false);
			}
			if (this.onRightToLeftChanged != null)
			{
				this.onRightToLeftChanged(this, e);
			}
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000A61A8 File Offset: 0x000A43A8
		public void SetError(Control control, string value)
		{
			this.EnsureControlItem(control).Error = value;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000A61B7 File Offset: 0x000A43B7
		public void SetIconAlignment(Control control, ErrorIconAlignment value)
		{
			this.EnsureControlItem(control).IconAlignment = value;
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000A61C6 File Offset: 0x000A43C6
		public void SetIconPadding(Control control, int padding)
		{
			this.EnsureControlItem(control).IconPadding = padding;
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000A61D5 File Offset: 0x000A43D5
		private bool ShouldSerializeIcon()
		{
			return this.Icon != ErrorProvider.DefaultIcon;
		}

		// Token: 0x04000EBF RID: 3775
		private Hashtable items = new Hashtable();

		// Token: 0x04000EC0 RID: 3776
		private Hashtable windows = new Hashtable();

		// Token: 0x04000EC1 RID: 3777
		private Icon icon = ErrorProvider.DefaultIcon;

		// Token: 0x04000EC2 RID: 3778
		private ErrorProvider.IconRegion region;

		// Token: 0x04000EC3 RID: 3779
		private int itemIdCounter;

		// Token: 0x04000EC4 RID: 3780
		private int blinkRate;

		// Token: 0x04000EC5 RID: 3781
		private ErrorBlinkStyle blinkStyle;

		// Token: 0x04000EC6 RID: 3782
		private bool showIcon = true;

		// Token: 0x04000EC7 RID: 3783
		private bool inSetErrorManager;

		// Token: 0x04000EC8 RID: 3784
		private bool setErrorManagerOnEndInit;

		// Token: 0x04000EC9 RID: 3785
		private bool initializing;

		// Token: 0x04000ECA RID: 3786
		[ThreadStatic]
		private static Icon defaultIcon;

		// Token: 0x04000ECB RID: 3787
		private const int defaultBlinkRate = 250;

		// Token: 0x04000ECC RID: 3788
		private const ErrorBlinkStyle defaultBlinkStyle = ErrorBlinkStyle.BlinkIfDifferentError;

		// Token: 0x04000ECD RID: 3789
		private const ErrorIconAlignment defaultIconAlignment = ErrorIconAlignment.MiddleRight;

		// Token: 0x04000ECE RID: 3790
		private ContainerControl parentControl;

		// Token: 0x04000ECF RID: 3791
		private object dataSource;

		// Token: 0x04000ED0 RID: 3792
		private string dataMember;

		// Token: 0x04000ED1 RID: 3793
		private BindingManagerBase errorManager;

		// Token: 0x04000ED2 RID: 3794
		private EventHandler currentChanged;

		// Token: 0x04000ED3 RID: 3795
		private EventHandler propChangedEvent;

		// Token: 0x04000ED4 RID: 3796
		private EventHandler onRightToLeftChanged;

		// Token: 0x04000ED5 RID: 3797
		private bool rightToLeft;

		// Token: 0x04000ED6 RID: 3798
		private object userData;

		// Token: 0x020005CC RID: 1484
		internal class ErrorWindow : NativeWindow
		{
			// Token: 0x06005A54 RID: 23124 RVA: 0x0017C918 File Offset: 0x0017AB18
			public ErrorWindow(ErrorProvider provider, Control parent)
			{
				this.provider = provider;
				this.parent = parent;
			}

			// Token: 0x06005A55 RID: 23125 RVA: 0x0017C96C File Offset: 0x0017AB6C
			public void Add(ErrorProvider.ControlItem item)
			{
				this.items.Add(item);
				if (!this.EnsureCreated())
				{
					return;
				}
				NativeMethods.TOOLINFO_T toolinfo_T = new NativeMethods.TOOLINFO_T();
				toolinfo_T.cbSize = Marshal.SizeOf(toolinfo_T);
				toolinfo_T.hwnd = base.Handle;
				toolinfo_T.uId = item.Id;
				toolinfo_T.lpszText = item.Error;
				toolinfo_T.uFlags = 16;
				UnsafeNativeMethods.SendMessage(new HandleRef(this.tipWindow, this.tipWindow.Handle), NativeMethods.TTM_ADDTOOL, 0, toolinfo_T);
				this.Update(false);
			}

			// Token: 0x06005A56 RID: 23126 RVA: 0x0017C9F7 File Offset: 0x0017ABF7
			public void Dispose()
			{
				this.EnsureDestroyed();
			}

			// Token: 0x06005A57 RID: 23127 RVA: 0x0017CA00 File Offset: 0x0017AC00
			private bool EnsureCreated()
			{
				if (base.Handle == IntPtr.Zero)
				{
					if (!this.parent.IsHandleCreated)
					{
						return false;
					}
					this.CreateHandle(new CreateParams
					{
						Caption = string.Empty,
						Style = 1342177280,
						ClassStyle = 8,
						X = 0,
						Y = 0,
						Width = 0,
						Height = 0,
						Parent = this.parent.Handle
					});
					NativeMethods.INITCOMMONCONTROLSEX initcommoncontrolsex = new NativeMethods.INITCOMMONCONTROLSEX();
					initcommoncontrolsex.dwICC = 8;
					initcommoncontrolsex.dwSize = Marshal.SizeOf(initcommoncontrolsex);
					SafeNativeMethods.InitCommonControlsEx(initcommoncontrolsex);
					CreateParams createParams = new CreateParams();
					createParams.Parent = base.Handle;
					createParams.ClassName = "tooltips_class32";
					createParams.Style = 1;
					this.tipWindow = new NativeWindow();
					this.tipWindow.CreateHandle(createParams);
					UnsafeNativeMethods.SendMessage(new HandleRef(this.tipWindow, this.tipWindow.Handle), 1048, 0, SystemInformation.MaxWindowTrackSize.Width);
					SafeNativeMethods.SetWindowPos(new HandleRef(this.tipWindow, this.tipWindow.Handle), NativeMethods.HWND_TOP, 0, 0, 0, 0, 19);
					UnsafeNativeMethods.SendMessage(new HandleRef(this.tipWindow, this.tipWindow.Handle), 1027, 3, 0);
				}
				return true;
			}

			// Token: 0x06005A58 RID: 23128 RVA: 0x0017CB60 File Offset: 0x0017AD60
			private void EnsureDestroyed()
			{
				if (this.timer != null)
				{
					this.timer.Dispose();
					this.timer = null;
				}
				if (this.tipWindow != null)
				{
					this.tipWindow.DestroyHandle();
					this.tipWindow = null;
				}
				SafeNativeMethods.SetWindowPos(new HandleRef(this, base.Handle), NativeMethods.HWND_TOP, this.windowBounds.X, this.windowBounds.Y, this.windowBounds.Width, this.windowBounds.Height, 131);
				if (this.parent != null)
				{
					this.parent.Invalidate(true);
				}
				this.DestroyHandle();
				if (this.mirrordc != null)
				{
					this.mirrordc.Dispose();
				}
			}

			// Token: 0x06005A59 RID: 23129 RVA: 0x0017CC18 File Offset: 0x0017AE18
			private void CreateMirrorDC(IntPtr hdc, int originOffset)
			{
				this.mirrordc = DeviceContext.FromHdc(hdc);
				if (this.parent.IsMirrored && this.mirrordc != null)
				{
					this.mirrordc.SaveHdc();
					this.mirrordcExtent = this.mirrordc.ViewportExtent;
					this.mirrordcOrigin = this.mirrordc.ViewportOrigin;
					this.mirrordcMode = this.mirrordc.SetMapMode(DeviceContextMapMode.Anisotropic);
					this.mirrordc.ViewportExtent = new Size(-this.mirrordcExtent.Width, this.mirrordcExtent.Height);
					this.mirrordc.ViewportOrigin = new Point(this.mirrordcOrigin.X + originOffset, this.mirrordcOrigin.Y);
				}
			}

			// Token: 0x06005A5A RID: 23130 RVA: 0x0017CCDC File Offset: 0x0017AEDC
			private void RestoreMirrorDC()
			{
				if (this.parent.IsMirrored && this.mirrordc != null)
				{
					this.mirrordc.ViewportExtent = this.mirrordcExtent;
					this.mirrordc.ViewportOrigin = this.mirrordcOrigin;
					this.mirrordc.SetMapMode(this.mirrordcMode);
					this.mirrordc.RestoreHdc();
					this.mirrordc.Dispose();
				}
				this.mirrordc = null;
				this.mirrordcExtent = Size.Empty;
				this.mirrordcOrigin = Point.Empty;
				this.mirrordcMode = DeviceContextMapMode.Text;
			}

			// Token: 0x06005A5B RID: 23131 RVA: 0x0017CD6C File Offset: 0x0017AF6C
			private void OnPaint(ref Message m)
			{
				NativeMethods.PAINTSTRUCT paintstruct = default(NativeMethods.PAINTSTRUCT);
				IntPtr hdc = UnsafeNativeMethods.BeginPaint(new HandleRef(this, base.Handle), ref paintstruct);
				try
				{
					this.CreateMirrorDC(hdc, this.windowBounds.Width - 1);
					try
					{
						for (int i = 0; i < this.items.Count; i++)
						{
							ErrorProvider.ControlItem controlItem = (ErrorProvider.ControlItem)this.items[i];
							Rectangle iconBounds = controlItem.GetIconBounds(this.provider.Region.Size);
							SafeNativeMethods.DrawIconEx(new HandleRef(this, this.mirrordc.Hdc), iconBounds.X - this.windowBounds.X, iconBounds.Y - this.windowBounds.Y, new HandleRef(this.provider.Region, this.provider.Region.IconHandle), iconBounds.Width, iconBounds.Height, 0, NativeMethods.NullHandleRef, 3);
						}
					}
					finally
					{
						this.RestoreMirrorDC();
					}
				}
				finally
				{
					UnsafeNativeMethods.EndPaint(new HandleRef(this, base.Handle), ref paintstruct);
				}
			}

			// Token: 0x06005A5C RID: 23132 RVA: 0x000339F1 File Offset: 0x00031BF1
			protected override void OnThreadException(Exception e)
			{
				Application.OnThreadException(e);
			}

			// Token: 0x06005A5D RID: 23133 RVA: 0x0017CE9C File Offset: 0x0017B09C
			private void OnTimer(object sender, EventArgs e)
			{
				int num = 0;
				for (int i = 0; i < this.items.Count; i++)
				{
					num += ((ErrorProvider.ControlItem)this.items[i]).BlinkPhase;
				}
				if (num == 0 && this.provider.BlinkStyle != ErrorBlinkStyle.AlwaysBlink)
				{
					this.timer.Stop();
				}
				this.Update(true);
			}

			// Token: 0x06005A5E RID: 23134 RVA: 0x0017CF00 File Offset: 0x0017B100
			private void OnToolTipVisibilityChanging(IntPtr id, bool toolTipShown)
			{
				for (int i = 0; i < this.items.Count; i++)
				{
					if (((ErrorProvider.ControlItem)this.items[i]).Id == id)
					{
						((ErrorProvider.ControlItem)this.items[i]).ToolTipShown = toolTipShown;
					}
				}
			}

			// Token: 0x06005A5F RID: 23135 RVA: 0x0017CF58 File Offset: 0x0017B158
			public void Remove(ErrorProvider.ControlItem item)
			{
				this.items.Remove(item);
				if (this.tipWindow != null)
				{
					NativeMethods.TOOLINFO_T toolinfo_T = new NativeMethods.TOOLINFO_T();
					toolinfo_T.cbSize = Marshal.SizeOf(toolinfo_T);
					toolinfo_T.hwnd = base.Handle;
					toolinfo_T.uId = item.Id;
					UnsafeNativeMethods.SendMessage(new HandleRef(this.tipWindow, this.tipWindow.Handle), NativeMethods.TTM_DELTOOL, 0, toolinfo_T);
				}
				if (this.items.Count == 0)
				{
					this.EnsureDestroyed();
					return;
				}
				this.Update(false);
			}

			// Token: 0x06005A60 RID: 23136 RVA: 0x0017CFE4 File Offset: 0x0017B1E4
			internal void StartBlinking()
			{
				if (this.timer == null)
				{
					this.timer = new Timer();
					this.timer.Tick += this.OnTimer;
				}
				this.timer.Interval = this.provider.BlinkRate;
				this.timer.Start();
				this.Update(false);
			}

			// Token: 0x06005A61 RID: 23137 RVA: 0x0017D043 File Offset: 0x0017B243
			internal void StopBlinking()
			{
				if (this.timer != null)
				{
					this.timer.Stop();
				}
				this.Update(false);
			}

			// Token: 0x06005A62 RID: 23138 RVA: 0x0017D060 File Offset: 0x0017B260
			public void Update(bool timerCaused)
			{
				ErrorProvider.IconRegion region = this.provider.Region;
				Size size = region.Size;
				this.windowBounds = Rectangle.Empty;
				for (int i = 0; i < this.items.Count; i++)
				{
					ErrorProvider.ControlItem controlItem = (ErrorProvider.ControlItem)this.items[i];
					Rectangle iconBounds = controlItem.GetIconBounds(size);
					if (this.windowBounds.IsEmpty)
					{
						this.windowBounds = iconBounds;
					}
					else
					{
						this.windowBounds = Rectangle.Union(this.windowBounds, iconBounds);
					}
				}
				Region region2 = new Region(new Rectangle(0, 0, 0, 0));
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					for (int j = 0; j < this.items.Count; j++)
					{
						ErrorProvider.ControlItem controlItem2 = (ErrorProvider.ControlItem)this.items[j];
						Rectangle iconBounds2 = controlItem2.GetIconBounds(size);
						iconBounds2.X -= this.windowBounds.X;
						iconBounds2.Y -= this.windowBounds.Y;
						bool flag = true;
						if (!controlItem2.ToolTipShown)
						{
							switch (this.provider.BlinkStyle)
							{
							case ErrorBlinkStyle.BlinkIfDifferentError:
								flag = (controlItem2.BlinkPhase == 0 || (controlItem2.BlinkPhase > 0 && (controlItem2.BlinkPhase & 1) == (j & 1)));
								break;
							case ErrorBlinkStyle.AlwaysBlink:
								flag = ((j & 1) == 0 == this.provider.showIcon);
								break;
							}
						}
						if (flag)
						{
							region.Region.Translate(iconBounds2.X, iconBounds2.Y);
							region2.Union(region.Region);
							region.Region.Translate(-iconBounds2.X, -iconBounds2.Y);
						}
						if (this.tipWindow != null)
						{
							NativeMethods.TOOLINFO_T toolinfo_T = new NativeMethods.TOOLINFO_T();
							toolinfo_T.cbSize = Marshal.SizeOf(toolinfo_T);
							toolinfo_T.hwnd = base.Handle;
							toolinfo_T.uId = controlItem2.Id;
							toolinfo_T.lpszText = controlItem2.Error;
							toolinfo_T.rect = NativeMethods.RECT.FromXYWH(iconBounds2.X, iconBounds2.Y, iconBounds2.Width, iconBounds2.Height);
							toolinfo_T.uFlags = 16;
							if (this.provider.RightToLeft)
							{
								toolinfo_T.uFlags |= 4;
							}
							UnsafeNativeMethods.SendMessage(new HandleRef(this.tipWindow, this.tipWindow.Handle), NativeMethods.TTM_SETTOOLINFO, 0, toolinfo_T);
						}
						if (timerCaused && controlItem2.BlinkPhase > 0)
						{
							ErrorProvider.ControlItem controlItem3 = controlItem2;
							int blinkPhase = controlItem3.BlinkPhase;
							controlItem3.BlinkPhase = blinkPhase - 1;
						}
					}
					if (timerCaused)
					{
						this.provider.showIcon = !this.provider.showIcon;
					}
					DeviceContext deviceContext = null;
					using (DeviceContext deviceContext = DeviceContext.FromHwnd(base.Handle))
					{
						this.CreateMirrorDC(deviceContext.Hdc, this.windowBounds.Width);
						Graphics graphics = Graphics.FromHdcInternal(this.mirrordc.Hdc);
						try
						{
							intPtr = region2.GetHrgn(graphics);
							System.Internal.HandleCollector.Add(intPtr, NativeMethods.CommonHandles.GDI);
						}
						finally
						{
							graphics.Dispose();
							this.RestoreMirrorDC();
						}
						if (UnsafeNativeMethods.SetWindowRgn(new HandleRef(this, base.Handle), new HandleRef(region2, intPtr), true) != 0)
						{
							intPtr = IntPtr.Zero;
						}
					}
				}
				finally
				{
					region2.Dispose();
					if (intPtr != IntPtr.Zero)
					{
						SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr));
					}
				}
				SafeNativeMethods.SetWindowPos(new HandleRef(this, base.Handle), NativeMethods.HWND_TOP, this.windowBounds.X, this.windowBounds.Y, this.windowBounds.Width, this.windowBounds.Height, 16);
				SafeNativeMethods.InvalidateRect(new HandleRef(this, base.Handle), null, false);
			}

			// Token: 0x06005A63 RID: 23139 RVA: 0x0017D470 File Offset: 0x0017B670
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg != 15)
				{
					if (msg != 20)
					{
						if (msg == 78)
						{
							NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
							if (nmhdr.code == -521 || nmhdr.code == -522)
							{
								this.OnToolTipVisibilityChanging(nmhdr.idFrom, nmhdr.code == -521);
								return;
							}
						}
						else
						{
							base.WndProc(ref m);
						}
					}
					return;
				}
				this.OnPaint(ref m);
			}

			// Token: 0x04003957 RID: 14679
			private ArrayList items = new ArrayList();

			// Token: 0x04003958 RID: 14680
			private Control parent;

			// Token: 0x04003959 RID: 14681
			private ErrorProvider provider;

			// Token: 0x0400395A RID: 14682
			private Rectangle windowBounds = Rectangle.Empty;

			// Token: 0x0400395B RID: 14683
			private Timer timer;

			// Token: 0x0400395C RID: 14684
			private NativeWindow tipWindow;

			// Token: 0x0400395D RID: 14685
			private DeviceContext mirrordc;

			// Token: 0x0400395E RID: 14686
			private Size mirrordcExtent = Size.Empty;

			// Token: 0x0400395F RID: 14687
			private Point mirrordcOrigin = Point.Empty;

			// Token: 0x04003960 RID: 14688
			private DeviceContextMapMode mirrordcMode = DeviceContextMapMode.Text;
		}

		// Token: 0x020005CD RID: 1485
		internal class ControlItem
		{
			// Token: 0x06005A64 RID: 23140 RVA: 0x0017D4EC File Offset: 0x0017B6EC
			public ControlItem(ErrorProvider provider, Control control, IntPtr id)
			{
				this.toolTipShown = false;
				this.iconAlignment = ErrorIconAlignment.MiddleRight;
				this.error = string.Empty;
				this.id = id;
				this.control = control;
				this.provider = provider;
				this.control.HandleCreated += this.OnCreateHandle;
				this.control.HandleDestroyed += this.OnDestroyHandle;
				this.control.LocationChanged += this.OnBoundsChanged;
				this.control.SizeChanged += this.OnBoundsChanged;
				this.control.VisibleChanged += this.OnParentVisibleChanged;
				this.control.ParentChanged += this.OnParentVisibleChanged;
			}

			// Token: 0x06005A65 RID: 23141 RVA: 0x0017D5B8 File Offset: 0x0017B7B8
			public void Dispose()
			{
				if (this.control != null)
				{
					this.control.HandleCreated -= this.OnCreateHandle;
					this.control.HandleDestroyed -= this.OnDestroyHandle;
					this.control.LocationChanged -= this.OnBoundsChanged;
					this.control.SizeChanged -= this.OnBoundsChanged;
					this.control.VisibleChanged -= this.OnParentVisibleChanged;
					this.control.ParentChanged -= this.OnParentVisibleChanged;
				}
				this.error = string.Empty;
			}

			// Token: 0x170015E1 RID: 5601
			// (get) Token: 0x06005A66 RID: 23142 RVA: 0x0017D665 File Offset: 0x0017B865
			public IntPtr Id
			{
				get
				{
					return this.id;
				}
			}

			// Token: 0x170015E2 RID: 5602
			// (get) Token: 0x06005A67 RID: 23143 RVA: 0x0017D66D File Offset: 0x0017B86D
			// (set) Token: 0x06005A68 RID: 23144 RVA: 0x0017D675 File Offset: 0x0017B875
			public int BlinkPhase
			{
				get
				{
					return this.blinkPhase;
				}
				set
				{
					this.blinkPhase = value;
				}
			}

			// Token: 0x170015E3 RID: 5603
			// (get) Token: 0x06005A69 RID: 23145 RVA: 0x0017D67E File Offset: 0x0017B87E
			// (set) Token: 0x06005A6A RID: 23146 RVA: 0x0017D686 File Offset: 0x0017B886
			public int IconPadding
			{
				get
				{
					return this.iconPadding;
				}
				set
				{
					if (this.iconPadding != value)
					{
						this.iconPadding = value;
						this.UpdateWindow();
					}
				}
			}

			// Token: 0x170015E4 RID: 5604
			// (get) Token: 0x06005A6B RID: 23147 RVA: 0x0017D69E File Offset: 0x0017B89E
			// (set) Token: 0x06005A6C RID: 23148 RVA: 0x0017D6A8 File Offset: 0x0017B8A8
			public string Error
			{
				get
				{
					return this.error;
				}
				set
				{
					if (value == null)
					{
						value = "";
					}
					if (this.error.Equals(value) && this.provider.BlinkStyle != ErrorBlinkStyle.AlwaysBlink)
					{
						return;
					}
					bool flag = this.error.Length == 0;
					this.error = value;
					if (value.Length == 0)
					{
						this.RemoveFromWindow();
						return;
					}
					if (flag)
					{
						this.AddToWindow();
						return;
					}
					if (this.provider.BlinkStyle != ErrorBlinkStyle.NeverBlink)
					{
						this.StartBlinking();
						return;
					}
					this.UpdateWindow();
				}
			}

			// Token: 0x170015E5 RID: 5605
			// (get) Token: 0x06005A6D RID: 23149 RVA: 0x0017D726 File Offset: 0x0017B926
			// (set) Token: 0x06005A6E RID: 23150 RVA: 0x0017D72E File Offset: 0x0017B92E
			public ErrorIconAlignment IconAlignment
			{
				get
				{
					return this.iconAlignment;
				}
				set
				{
					if (this.iconAlignment != value)
					{
						if (!ClientUtils.IsEnumValid(value, (int)value, 0, 5))
						{
							throw new InvalidEnumArgumentException("value", (int)value, typeof(ErrorIconAlignment));
						}
						this.iconAlignment = value;
						this.UpdateWindow();
					}
				}
			}

			// Token: 0x170015E6 RID: 5606
			// (get) Token: 0x06005A6F RID: 23151 RVA: 0x0017D76C File Offset: 0x0017B96C
			// (set) Token: 0x06005A70 RID: 23152 RVA: 0x0017D774 File Offset: 0x0017B974
			public bool ToolTipShown
			{
				get
				{
					return this.toolTipShown;
				}
				set
				{
					this.toolTipShown = value;
				}
			}

			// Token: 0x06005A71 RID: 23153 RVA: 0x0017D77D File Offset: 0x0017B97D
			internal ErrorIconAlignment RTLTranslateIconAlignment(ErrorIconAlignment align)
			{
				if (!this.provider.RightToLeft)
				{
					return align;
				}
				switch (align)
				{
				case ErrorIconAlignment.TopLeft:
					return ErrorIconAlignment.TopRight;
				case ErrorIconAlignment.TopRight:
					return ErrorIconAlignment.TopLeft;
				case ErrorIconAlignment.MiddleLeft:
					return ErrorIconAlignment.MiddleRight;
				case ErrorIconAlignment.MiddleRight:
					return ErrorIconAlignment.MiddleLeft;
				case ErrorIconAlignment.BottomLeft:
					return ErrorIconAlignment.BottomRight;
				case ErrorIconAlignment.BottomRight:
					return ErrorIconAlignment.BottomLeft;
				default:
					return align;
				}
			}

			// Token: 0x06005A72 RID: 23154 RVA: 0x0017D7BC File Offset: 0x0017B9BC
			internal Rectangle GetIconBounds(Size size)
			{
				int x = 0;
				int y = 0;
				switch (this.RTLTranslateIconAlignment(this.IconAlignment))
				{
				case ErrorIconAlignment.TopLeft:
				case ErrorIconAlignment.MiddleLeft:
				case ErrorIconAlignment.BottomLeft:
					x = this.control.Left - size.Width - this.iconPadding;
					break;
				case ErrorIconAlignment.TopRight:
				case ErrorIconAlignment.MiddleRight:
				case ErrorIconAlignment.BottomRight:
					x = this.control.Right + this.iconPadding;
					break;
				}
				switch (this.IconAlignment)
				{
				case ErrorIconAlignment.TopLeft:
				case ErrorIconAlignment.TopRight:
					y = this.control.Top;
					break;
				case ErrorIconAlignment.MiddleLeft:
				case ErrorIconAlignment.MiddleRight:
					y = this.control.Top + (this.control.Height - size.Height) / 2;
					break;
				case ErrorIconAlignment.BottomLeft:
				case ErrorIconAlignment.BottomRight:
					y = this.control.Bottom - size.Height;
					break;
				}
				return new Rectangle(x, y, size.Width, size.Height);
			}

			// Token: 0x06005A73 RID: 23155 RVA: 0x0017D8AC File Offset: 0x0017BAAC
			private void UpdateWindow()
			{
				if (this.window != null)
				{
					this.window.Update(false);
				}
			}

			// Token: 0x06005A74 RID: 23156 RVA: 0x0017D8C2 File Offset: 0x0017BAC2
			private void StartBlinking()
			{
				if (this.window != null)
				{
					this.BlinkPhase = 10;
					this.window.StartBlinking();
				}
			}

			// Token: 0x06005A75 RID: 23157 RVA: 0x0017D8E0 File Offset: 0x0017BAE0
			private void AddToWindow()
			{
				if (this.window == null && (this.control.Created || this.control.RecreatingHandle) && this.control.Visible && this.control.ParentInternal != null && this.error.Length > 0)
				{
					this.window = this.provider.EnsureErrorWindow(this.control.ParentInternal);
					this.window.Add(this);
					if (this.provider.BlinkStyle != ErrorBlinkStyle.NeverBlink)
					{
						this.StartBlinking();
					}
				}
			}

			// Token: 0x06005A76 RID: 23158 RVA: 0x0017D973 File Offset: 0x0017BB73
			private void RemoveFromWindow()
			{
				if (this.window != null)
				{
					this.window.Remove(this);
					this.window = null;
				}
			}

			// Token: 0x06005A77 RID: 23159 RVA: 0x0017D990 File Offset: 0x0017BB90
			private void OnBoundsChanged(object sender, EventArgs e)
			{
				this.UpdateWindow();
			}

			// Token: 0x06005A78 RID: 23160 RVA: 0x0017D998 File Offset: 0x0017BB98
			private void OnParentVisibleChanged(object sender, EventArgs e)
			{
				this.BlinkPhase = 0;
				this.RemoveFromWindow();
				this.AddToWindow();
			}

			// Token: 0x06005A79 RID: 23161 RVA: 0x0017D9AD File Offset: 0x0017BBAD
			private void OnCreateHandle(object sender, EventArgs e)
			{
				this.AddToWindow();
			}

			// Token: 0x06005A7A RID: 23162 RVA: 0x0017D9B5 File Offset: 0x0017BBB5
			private void OnDestroyHandle(object sender, EventArgs e)
			{
				this.RemoveFromWindow();
			}

			// Token: 0x04003961 RID: 14689
			private string error;

			// Token: 0x04003962 RID: 14690
			private Control control;

			// Token: 0x04003963 RID: 14691
			private ErrorProvider.ErrorWindow window;

			// Token: 0x04003964 RID: 14692
			private ErrorProvider provider;

			// Token: 0x04003965 RID: 14693
			private int blinkPhase;

			// Token: 0x04003966 RID: 14694
			private IntPtr id;

			// Token: 0x04003967 RID: 14695
			private int iconPadding;

			// Token: 0x04003968 RID: 14696
			private bool toolTipShown;

			// Token: 0x04003969 RID: 14697
			private ErrorIconAlignment iconAlignment;

			// Token: 0x0400396A RID: 14698
			private const int startingBlinkPhase = 10;
		}

		// Token: 0x020005CE RID: 1486
		internal class IconRegion
		{
			// Token: 0x06005A7B RID: 23163 RVA: 0x0017D9BD File Offset: 0x0017BBBD
			public IconRegion(Icon icon)
			{
				this.icon = new Icon(icon, 16, 16);
			}

			// Token: 0x170015E7 RID: 5607
			// (get) Token: 0x06005A7C RID: 23164 RVA: 0x0017D9D5 File Offset: 0x0017BBD5
			public IntPtr IconHandle
			{
				get
				{
					return this.icon.Handle;
				}
			}

			// Token: 0x170015E8 RID: 5608
			// (get) Token: 0x06005A7D RID: 23165 RVA: 0x0017D9E4 File Offset: 0x0017BBE4
			public Region Region
			{
				get
				{
					if (this.region == null)
					{
						this.region = new Region(new Rectangle(0, 0, 0, 0));
						IntPtr intPtr = IntPtr.Zero;
						try
						{
							Size size = this.icon.Size;
							Bitmap bitmap = this.icon.ToBitmap();
							bitmap.MakeTransparent();
							intPtr = ControlPaint.CreateHBitmapTransparencyMask(bitmap);
							bitmap.Dispose();
							int num = 16;
							int num2 = 2 * ((size.Width + 15) / num);
							byte[] array = new byte[num2 * size.Height];
							SafeNativeMethods.GetBitmapBits(new HandleRef(null, intPtr), array.Length, array);
							for (int i = 0; i < size.Height; i++)
							{
								for (int j = 0; j < size.Width; j++)
								{
									if (((int)array[i * num2 + j / 8] & 1 << 7 - j % 8) == 0)
									{
										this.region.Union(new Rectangle(j, i, 1, 1));
									}
								}
							}
							this.region.Intersect(new Rectangle(0, 0, size.Width, size.Height));
						}
						finally
						{
							if (intPtr != IntPtr.Zero)
							{
								SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr));
							}
						}
					}
					return this.region;
				}
			}

			// Token: 0x170015E9 RID: 5609
			// (get) Token: 0x06005A7E RID: 23166 RVA: 0x0017DB28 File Offset: 0x0017BD28
			public Size Size
			{
				get
				{
					return this.icon.Size;
				}
			}

			// Token: 0x06005A7F RID: 23167 RVA: 0x0017DB35 File Offset: 0x0017BD35
			public void Dispose()
			{
				if (this.region != null)
				{
					this.region.Dispose();
					this.region = null;
				}
				this.icon.Dispose();
			}

			// Token: 0x0400396B RID: 14699
			private Region region;

			// Token: 0x0400396C RID: 14700
			private Icon icon;
		}
	}
}
