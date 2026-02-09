using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002BD RID: 701
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[LookupBindingProperties("DataSource", "DisplayMember", "ValueMember", "SelectedValue")]
	public abstract class ListControl : Control
	{
		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000BF8FC File Offset: 0x000BDAFC
		// (set) Token: 0x0600291C RID: 10524 RVA: 0x000BF904 File Offset: 0x000BDB04
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[AttributeProvider(typeof(IListSource))]
		[SRDescription("ListControlDataSourceDescr")]
		public object DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				if (value != null && !(value is IList) && !(value is IListSource))
				{
					throw new ArgumentException(SR.GetString("BadDataSourceForComplexBinding"));
				}
				if (this.dataSource == value)
				{
					return;
				}
				try
				{
					this.SetDataConnection(value, this.displayMember, false);
				}
				catch
				{
					this.DisplayMember = "";
				}
				if (value == null)
				{
					this.DisplayMember = "";
				}
			}
		}

		// Token: 0x140001E5 RID: 485
		// (add) Token: 0x0600291D RID: 10525 RVA: 0x000BF97C File Offset: 0x000BDB7C
		// (remove) Token: 0x0600291E RID: 10526 RVA: 0x000BF98F File Offset: 0x000BDB8F
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlOnDataSourceChangedDescr")]
		public event EventHandler DataSourceChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_DATASOURCECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_DATASOURCECHANGED, value);
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600291F RID: 10527 RVA: 0x000BF9A2 File Offset: 0x000BDBA2
		protected CurrencyManager DataManager
		{
			get
			{
				return this.dataManager;
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002920 RID: 10528 RVA: 0x000BF9AA File Offset: 0x000BDBAA
		// (set) Token: 0x06002921 RID: 10529 RVA: 0x000BF9B8 File Offset: 0x000BDBB8
		[SRCategory("CatData")]
		[DefaultValue("")]
		[TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRDescription("ListControlDisplayMemberDescr")]
		public string DisplayMember
		{
			get
			{
				return this.displayMember.BindingMember;
			}
			set
			{
				BindingMemberInfo bindingMemberInfo = this.displayMember;
				try
				{
					this.SetDataConnection(this.dataSource, new BindingMemberInfo(value), false);
				}
				catch
				{
					this.displayMember = bindingMemberInfo;
				}
			}
		}

		// Token: 0x140001E6 RID: 486
		// (add) Token: 0x06002922 RID: 10530 RVA: 0x000BF9FC File Offset: 0x000BDBFC
		// (remove) Token: 0x06002923 RID: 10531 RVA: 0x000BFA0F File Offset: 0x000BDC0F
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlOnDisplayMemberChangedDescr")]
		public event EventHandler DisplayMemberChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_DISPLAYMEMBERCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_DISPLAYMEMBERCHANGED, value);
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x000BFA24 File Offset: 0x000BDC24
		private TypeConverter DisplayMemberConverter
		{
			get
			{
				if (this.displayMemberConverter == null && this.DataManager != null)
				{
					BindingMemberInfo bindingMemberInfo = this.displayMember;
					PropertyDescriptorCollection itemProperties = this.DataManager.GetItemProperties();
					if (itemProperties != null)
					{
						PropertyDescriptor propertyDescriptor = itemProperties.Find(this.displayMember.BindingField, true);
						if (propertyDescriptor != null)
						{
							this.displayMemberConverter = propertyDescriptor.Converter;
						}
					}
				}
				return this.displayMemberConverter;
			}
		}

		// Token: 0x140001E7 RID: 487
		// (add) Token: 0x06002925 RID: 10533 RVA: 0x000BFA7F File Offset: 0x000BDC7F
		// (remove) Token: 0x06002926 RID: 10534 RVA: 0x000BFA98 File Offset: 0x000BDC98
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlFormatDescr")]
		public event ListControlConvertEventHandler Format
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_FORMAT, value);
				this.RefreshItems();
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_FORMAT, value);
				this.RefreshItems();
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002927 RID: 10535 RVA: 0x000BFAB1 File Offset: 0x000BDCB1
		// (set) Token: 0x06002928 RID: 10536 RVA: 0x000BFAB9 File Offset: 0x000BDCB9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DefaultValue(null)]
		public IFormatProvider FormatInfo
		{
			get
			{
				return this.formatInfo;
			}
			set
			{
				if (value != this.formatInfo)
				{
					this.formatInfo = value;
					this.RefreshItems();
					this.OnFormatInfoChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140001E8 RID: 488
		// (add) Token: 0x06002929 RID: 10537 RVA: 0x000BFADC File Offset: 0x000BDCDC
		// (remove) Token: 0x0600292A RID: 10538 RVA: 0x000BFAEF File Offset: 0x000BDCEF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlFormatInfoChangedDescr")]
		public event EventHandler FormatInfoChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_FORMATINFOCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_FORMATINFOCHANGED, value);
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600292B RID: 10539 RVA: 0x000BFB02 File Offset: 0x000BDD02
		// (set) Token: 0x0600292C RID: 10540 RVA: 0x000BFB0A File Offset: 0x000BDD0A
		[DefaultValue("")]
		[SRDescription("ListControlFormatStringDescr")]
		[Editor("System.Windows.Forms.Design.FormatStringEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		public string FormatString
		{
			get
			{
				return this.formatString;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (!value.Equals(this.formatString))
				{
					this.formatString = value;
					this.RefreshItems();
					this.OnFormatStringChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140001E9 RID: 489
		// (add) Token: 0x0600292D RID: 10541 RVA: 0x000BFB3C File Offset: 0x000BDD3C
		// (remove) Token: 0x0600292E RID: 10542 RVA: 0x000BFB4F File Offset: 0x000BDD4F
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlFormatStringChangedDescr")]
		public event EventHandler FormatStringChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_FORMATSTRINGCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_FORMATSTRINGCHANGED, value);
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600292F RID: 10543 RVA: 0x000BFB62 File Offset: 0x000BDD62
		// (set) Token: 0x06002930 RID: 10544 RVA: 0x000BFB6A File Offset: 0x000BDD6A
		[DefaultValue(false)]
		[SRDescription("ListControlFormattingEnabledDescr")]
		public bool FormattingEnabled
		{
			get
			{
				return this.formattingEnabled;
			}
			set
			{
				if (value != this.formattingEnabled)
				{
					this.formattingEnabled = value;
					this.RefreshItems();
					this.OnFormattingEnabledChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140001EA RID: 490
		// (add) Token: 0x06002931 RID: 10545 RVA: 0x000BFB8D File Offset: 0x000BDD8D
		// (remove) Token: 0x06002932 RID: 10546 RVA: 0x000BFBA0 File Offset: 0x000BDDA0
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlFormattingEnabledChangedDescr")]
		public event EventHandler FormattingEnabledChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_FORMATTINGENABLEDCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_FORMATTINGENABLEDCHANGED, value);
			}
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000BFBB4 File Offset: 0x000BDDB4
		private bool BindingMemberInfoInDataManager(BindingMemberInfo bindingMemberInfo)
		{
			if (this.dataManager == null)
			{
				return false;
			}
			PropertyDescriptorCollection itemProperties = this.dataManager.GetItemProperties();
			int count = itemProperties.Count;
			for (int i = 0; i < count; i++)
			{
				if (!typeof(IList).IsAssignableFrom(itemProperties[i].PropertyType) && itemProperties[i].Name.Equals(bindingMemberInfo.BindingField))
				{
					return true;
				}
			}
			for (int j = 0; j < count; j++)
			{
				if (!typeof(IList).IsAssignableFrom(itemProperties[j].PropertyType) && string.Compare(itemProperties[j].Name, bindingMemberInfo.BindingField, true, CultureInfo.CurrentCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002934 RID: 10548 RVA: 0x000BFC6F File Offset: 0x000BDE6F
		// (set) Token: 0x06002935 RID: 10549 RVA: 0x000BFC7C File Offset: 0x000BDE7C
		[SRCategory("CatData")]
		[DefaultValue("")]
		[Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRDescription("ListControlValueMemberDescr")]
		public string ValueMember
		{
			get
			{
				return this.valueMember.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				BindingMemberInfo bindingMemberInfo2 = this.valueMember;
				if (!bindingMemberInfo.Equals(this.valueMember))
				{
					if (this.DisplayMember.Length == 0)
					{
						this.SetDataConnection(this.DataSource, bindingMemberInfo, false);
					}
					if (this.dataManager != null && value != null && value.Length != 0 && !this.BindingMemberInfoInDataManager(bindingMemberInfo))
					{
						throw new ArgumentException(SR.GetString("ListControlWrongValueMember"), "value");
					}
					this.valueMember = bindingMemberInfo;
					this.OnValueMemberChanged(EventArgs.Empty);
					this.OnSelectedValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140001EB RID: 491
		// (add) Token: 0x06002936 RID: 10550 RVA: 0x000BFD25 File Offset: 0x000BDF25
		// (remove) Token: 0x06002937 RID: 10551 RVA: 0x000BFD38 File Offset: 0x000BDF38
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlOnValueMemberChangedDescr")]
		public event EventHandler ValueMemberChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_VALUEMEMBERCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_VALUEMEMBERCHANGED, value);
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002938 RID: 10552 RVA: 0x0000E244 File Offset: 0x0000C444
		protected virtual bool AllowSelection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002939 RID: 10553
		// (set) Token: 0x0600293A RID: 10554
		public abstract int SelectedIndex { get; set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600293B RID: 10555 RVA: 0x000BFD4C File Offset: 0x000BDF4C
		// (set) Token: 0x0600293C RID: 10556 RVA: 0x000BFD94 File Offset: 0x000BDF94
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListControlSelectedValueDescr")]
		[Bindable(true)]
		public object SelectedValue
		{
			get
			{
				if (this.SelectedIndex != -1 && this.dataManager != null)
				{
					object item = this.dataManager[this.SelectedIndex];
					return this.FilterItemOnProperty(item, this.valueMember.BindingField);
				}
				return null;
			}
			set
			{
				if (this.dataManager != null)
				{
					string bindingField = this.valueMember.BindingField;
					if (string.IsNullOrEmpty(bindingField))
					{
						throw new InvalidOperationException(SR.GetString("ListControlEmptyValueMemberInSettingSelectedValue"));
					}
					PropertyDescriptorCollection itemProperties = this.dataManager.GetItemProperties();
					PropertyDescriptor property = itemProperties.Find(bindingField, true);
					int selectedIndex = this.dataManager.Find(property, value, true);
					this.SelectedIndex = selectedIndex;
				}
			}
		}

		// Token: 0x140001EC RID: 492
		// (add) Token: 0x0600293D RID: 10557 RVA: 0x000BFDF8 File Offset: 0x000BDFF8
		// (remove) Token: 0x0600293E RID: 10558 RVA: 0x000BFE0B File Offset: 0x000BE00B
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ListControlOnSelectedValueChangedDescr")]
		public event EventHandler SelectedValueChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EVENT_SELECTEDVALUECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EVENT_SELECTEDVALUECHANGED, value);
			}
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000BFE1E File Offset: 0x000BE01E
		private void DataManager_PositionChanged(object sender, EventArgs e)
		{
			if (this.dataManager != null && this.AllowSelection)
			{
				this.SelectedIndex = this.dataManager.Position;
			}
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000BFE44 File Offset: 0x000BE044
		private void DataManager_ItemChanged(object sender, ItemChangedEventArgs e)
		{
			if (this.dataManager != null)
			{
				if (e.Index == -1)
				{
					this.SetItemsCore(this.dataManager.List);
					if (this.AllowSelection)
					{
						this.SelectedIndex = this.dataManager.Position;
						return;
					}
				}
				else
				{
					this.SetItemCore(e.Index, this.dataManager[e.Index]);
				}
			}
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000BFEAA File Offset: 0x000BE0AA
		protected object FilterItemOnProperty(object item)
		{
			return this.FilterItemOnProperty(item, this.displayMember.BindingField);
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000BFEC0 File Offset: 0x000BE0C0
		protected object FilterItemOnProperty(object item, string field)
		{
			if (item != null && field.Length > 0)
			{
				try
				{
					PropertyDescriptor propertyDescriptor;
					if (this.dataManager != null)
					{
						propertyDescriptor = this.dataManager.GetItemProperties().Find(field, true);
					}
					else
					{
						propertyDescriptor = TypeDescriptor.GetProperties(item).Find(field, true);
					}
					if (propertyDescriptor != null)
					{
						item = propertyDescriptor.GetValue(item);
					}
				}
				catch
				{
				}
			}
			return item;
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x000BFF28 File Offset: 0x000BE128
		internal bool BindingFieldEmpty
		{
			get
			{
				return this.displayMember.BindingField.Length <= 0;
			}
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000BFF40 File Offset: 0x000BE140
		internal int FindStringInternal(string str, IList items, int startIndex, bool exact)
		{
			return this.FindStringInternal(str, items, startIndex, exact, true);
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000BFF50 File Offset: 0x000BE150
		internal int FindStringInternal(string str, IList items, int startIndex, bool exact, bool ignorecase)
		{
			if (str == null || items == null)
			{
				return -1;
			}
			if (startIndex < -1 || startIndex >= items.Count)
			{
				return -1;
			}
			int length = str.Length;
			int i = 0;
			int num = (startIndex + 1) % items.Count;
			while (i < items.Count)
			{
				i++;
				bool flag;
				if (exact)
				{
					flag = (string.Compare(str, this.GetItemText(items[num]), ignorecase, CultureInfo.CurrentCulture) == 0);
				}
				else
				{
					flag = (string.Compare(str, 0, this.GetItemText(items[num]), 0, length, ignorecase, CultureInfo.CurrentCulture) == 0);
				}
				if (flag)
				{
					return num;
				}
				num = (num + 1) % items.Count;
			}
			return -1;
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000BFFF0 File Offset: 0x000BE1F0
		public string GetItemText(object item)
		{
			if (!this.formattingEnabled)
			{
				if (item == null)
				{
					return string.Empty;
				}
				item = this.FilterItemOnProperty(item, this.displayMember.BindingField);
				if (item == null)
				{
					return "";
				}
				return Convert.ToString(item, CultureInfo.CurrentCulture);
			}
			else
			{
				object obj = this.FilterItemOnProperty(item, this.displayMember.BindingField);
				ListControlConvertEventArgs listControlConvertEventArgs = new ListControlConvertEventArgs(obj, typeof(string), item);
				this.OnFormat(listControlConvertEventArgs);
				if (listControlConvertEventArgs.Value != item && listControlConvertEventArgs.Value is string)
				{
					return (string)listControlConvertEventArgs.Value;
				}
				if (ListControl.stringTypeConverter == null)
				{
					ListControl.stringTypeConverter = TypeDescriptor.GetConverter(typeof(string));
				}
				string result;
				try
				{
					result = (string)Formatter.FormatObject(obj, typeof(string), this.DisplayMemberConverter, ListControl.stringTypeConverter, this.formatString, this.formatInfo, null, DBNull.Value);
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
					result = ((obj != null) ? Convert.ToString(item, CultureInfo.CurrentCulture) : "");
				}
				return result;
			}
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000C010C File Offset: 0x000BE30C
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) == Keys.Alt)
			{
				return false;
			}
			Keys keys = keyData & Keys.KeyCode;
			return keys - Keys.Prior <= 3 || base.IsInputKey(keyData);
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x000C0141 File Offset: 0x000BE341
		protected override void OnBindingContextChanged(EventArgs e)
		{
			this.SetDataConnection(this.dataSource, this.displayMember, true);
			base.OnBindingContextChanged(e);
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x000C0160 File Offset: 0x000BE360
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_DATASOURCECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000C0190 File Offset: 0x000BE390
		protected virtual void OnDisplayMemberChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_DISPLAYMEMBERCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000C01C0 File Offset: 0x000BE3C0
		protected virtual void OnFormat(ListControlConvertEventArgs e)
		{
			ListControlConvertEventHandler listControlConvertEventHandler = base.Events[ListControl.EVENT_FORMAT] as ListControlConvertEventHandler;
			if (listControlConvertEventHandler != null)
			{
				listControlConvertEventHandler(this, e);
			}
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000C01F0 File Offset: 0x000BE3F0
		protected virtual void OnFormatInfoChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_FORMATINFOCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000C0220 File Offset: 0x000BE420
		protected virtual void OnFormatStringChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_FORMATSTRINGCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000C0250 File Offset: 0x000BE450
		protected virtual void OnFormattingEnabledChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_FORMATTINGENABLEDCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x000C027E File Offset: 0x000BE47E
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			this.OnSelectedValueChanged(EventArgs.Empty);
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000C028C File Offset: 0x000BE48C
		protected virtual void OnValueMemberChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_VALUEMEMBERCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000C02BC File Offset: 0x000BE4BC
		protected virtual void OnSelectedValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ListControl.EVENT_SELECTEDVALUECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002952 RID: 10578
		protected abstract void RefreshItem(int index);

		// Token: 0x06002953 RID: 10579 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void RefreshItems()
		{
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x000C02EA File Offset: 0x000BE4EA
		private void DataSourceDisposed(object sender, EventArgs e)
		{
			this.SetDataConnection(null, new BindingMemberInfo(""), true);
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x000C0300 File Offset: 0x000BE500
		private void DataSourceInitialized(object sender, EventArgs e)
		{
			ISupportInitializeNotification supportInitializeNotification = this.dataSource as ISupportInitializeNotification;
			this.SetDataConnection(this.dataSource, this.displayMember, true);
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x000C032C File Offset: 0x000BE52C
		private void SetDataConnection(object newDataSource, BindingMemberInfo newDisplayMember, bool force)
		{
			bool flag = this.dataSource != newDataSource;
			bool flag2 = !this.displayMember.Equals(newDisplayMember);
			if (this.inSetDataConnection)
			{
				return;
			}
			try
			{
				if (force || flag || flag2)
				{
					this.inSetDataConnection = true;
					IList list = (this.DataManager != null) ? this.DataManager.List : null;
					bool flag3 = this.DataManager == null;
					this.UnwireDataSource();
					this.dataSource = newDataSource;
					this.displayMember = newDisplayMember;
					this.WireDataSource();
					if (this.isDataSourceInitialized)
					{
						CurrencyManager currencyManager = null;
						if (newDataSource != null && this.BindingContext != null && newDataSource != Convert.DBNull)
						{
							currencyManager = (CurrencyManager)this.BindingContext[newDataSource, newDisplayMember.BindingPath];
						}
						if (this.dataManager != currencyManager)
						{
							if (this.dataManager != null)
							{
								this.dataManager.ItemChanged -= this.DataManager_ItemChanged;
								this.dataManager.PositionChanged -= this.DataManager_PositionChanged;
							}
							this.dataManager = currencyManager;
							if (this.dataManager != null)
							{
								this.dataManager.ItemChanged += this.DataManager_ItemChanged;
								this.dataManager.PositionChanged += this.DataManager_PositionChanged;
							}
						}
						if (this.dataManager != null && (flag2 || flag) && this.displayMember.BindingMember != null && this.displayMember.BindingMember.Length != 0 && !this.BindingMemberInfoInDataManager(this.displayMember))
						{
							throw new ArgumentException(SR.GetString("ListControlWrongDisplayMember"), "newDisplayMember");
						}
						if (this.dataManager != null && (flag || flag2 || force) && (flag2 || (force && (list != this.dataManager.List || flag3))))
						{
							this.DataManager_ItemChanged(this.dataManager, new ItemChangedEventArgs(-1));
						}
					}
					this.displayMemberConverter = null;
				}
				if (flag)
				{
					this.OnDataSourceChanged(EventArgs.Empty);
				}
				if (flag2)
				{
					this.OnDisplayMemberChanged(EventArgs.Empty);
				}
			}
			finally
			{
				this.inSetDataConnection = false;
			}
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x000C0544 File Offset: 0x000BE744
		private void UnwireDataSource()
		{
			if (this.dataSource is IComponent)
			{
				((IComponent)this.dataSource).Disposed -= this.DataSourceDisposed;
			}
			ISupportInitializeNotification supportInitializeNotification = this.dataSource as ISupportInitializeNotification;
			if (supportInitializeNotification != null && this.isDataSourceInitEventHooked)
			{
				supportInitializeNotification.Initialized -= this.DataSourceInitialized;
				this.isDataSourceInitEventHooked = false;
			}
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x000C05AC File Offset: 0x000BE7AC
		private void WireDataSource()
		{
			if (this.dataSource is IComponent)
			{
				((IComponent)this.dataSource).Disposed += this.DataSourceDisposed;
			}
			ISupportInitializeNotification supportInitializeNotification = this.dataSource as ISupportInitializeNotification;
			if (supportInitializeNotification != null && !supportInitializeNotification.IsInitialized)
			{
				supportInitializeNotification.Initialized += this.DataSourceInitialized;
				this.isDataSourceInitEventHooked = true;
				this.isDataSourceInitialized = false;
				return;
			}
			this.isDataSourceInitialized = true;
		}

		// Token: 0x06002959 RID: 10585
		protected abstract void SetItemsCore(IList items);

		// Token: 0x0600295A RID: 10586 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void SetItemCore(int index, object value)
		{
		}

		// Token: 0x040011CB RID: 4555
		private static readonly object EVENT_DATASOURCECHANGED = new object();

		// Token: 0x040011CC RID: 4556
		private static readonly object EVENT_DISPLAYMEMBERCHANGED = new object();

		// Token: 0x040011CD RID: 4557
		private static readonly object EVENT_VALUEMEMBERCHANGED = new object();

		// Token: 0x040011CE RID: 4558
		private static readonly object EVENT_SELECTEDVALUECHANGED = new object();

		// Token: 0x040011CF RID: 4559
		private static readonly object EVENT_FORMATINFOCHANGED = new object();

		// Token: 0x040011D0 RID: 4560
		private static readonly object EVENT_FORMATSTRINGCHANGED = new object();

		// Token: 0x040011D1 RID: 4561
		private static readonly object EVENT_FORMATTINGENABLEDCHANGED = new object();

		// Token: 0x040011D2 RID: 4562
		private object dataSource;

		// Token: 0x040011D3 RID: 4563
		private CurrencyManager dataManager;

		// Token: 0x040011D4 RID: 4564
		private BindingMemberInfo displayMember;

		// Token: 0x040011D5 RID: 4565
		private BindingMemberInfo valueMember;

		// Token: 0x040011D6 RID: 4566
		private string formatString = string.Empty;

		// Token: 0x040011D7 RID: 4567
		private IFormatProvider formatInfo;

		// Token: 0x040011D8 RID: 4568
		private bool formattingEnabled;

		// Token: 0x040011D9 RID: 4569
		private static readonly object EVENT_FORMAT = new object();

		// Token: 0x040011DA RID: 4570
		private TypeConverter displayMemberConverter;

		// Token: 0x040011DB RID: 4571
		private static TypeConverter stringTypeConverter = null;

		// Token: 0x040011DC RID: 4572
		private bool isDataSourceInitialized;

		// Token: 0x040011DD RID: 4573
		private bool isDataSourceInitEventHooked;

		// Token: 0x040011DE RID: 4574
		private bool inSetDataConnection;
	}
}
