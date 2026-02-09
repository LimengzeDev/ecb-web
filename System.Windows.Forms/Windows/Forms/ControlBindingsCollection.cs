using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200015C RID: 348
	[DefaultEvent("CollectionChanged")]
	[Editor("System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[TypeConverter("System.Windows.Forms.Design.ControlBindingsConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ControlBindingsCollection : BindingsCollection
	{
		// Token: 0x06000FBA RID: 4026 RVA: 0x00034F99 File Offset: 0x00033199
		public ControlBindingsCollection(IBindableComponent control)
		{
			this.control = control;
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00034FA8 File Offset: 0x000331A8
		public IBindableComponent BindableComponent
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x00034FB0 File Offset: 0x000331B0
		public Control Control
		{
			get
			{
				return this.control as Control;
			}
		}

		// Token: 0x170003E8 RID: 1000
		public Binding this[string propertyName]
		{
			get
			{
				foreach (object obj in this)
				{
					Binding binding = (Binding)obj;
					if (string.Equals(binding.PropertyName, propertyName, StringComparison.OrdinalIgnoreCase))
					{
						return binding;
					}
				}
				return null;
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00035024 File Offset: 0x00033224
		public new void Add(Binding binding)
		{
			base.Add(binding);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00035030 File Offset: 0x00033230
		public Binding Add(string propertyName, object dataSource, string dataMember)
		{
			return this.Add(propertyName, dataSource, dataMember, false, this.DefaultDataSourceUpdateMode, null, string.Empty, null);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00035054 File Offset: 0x00033254
		public Binding Add(string propertyName, object dataSource, string dataMember, bool formattingEnabled)
		{
			return this.Add(propertyName, dataSource, dataMember, formattingEnabled, this.DefaultDataSourceUpdateMode, null, string.Empty, null);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0003507C File Offset: 0x0003327C
		public Binding Add(string propertyName, object dataSource, string dataMember, bool formattingEnabled, DataSourceUpdateMode updateMode)
		{
			return this.Add(propertyName, dataSource, dataMember, formattingEnabled, updateMode, null, string.Empty, null);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x000350A0 File Offset: 0x000332A0
		public Binding Add(string propertyName, object dataSource, string dataMember, bool formattingEnabled, DataSourceUpdateMode updateMode, object nullValue)
		{
			return this.Add(propertyName, dataSource, dataMember, formattingEnabled, updateMode, nullValue, string.Empty, null);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x000350C4 File Offset: 0x000332C4
		public Binding Add(string propertyName, object dataSource, string dataMember, bool formattingEnabled, DataSourceUpdateMode updateMode, object nullValue, string formatString)
		{
			return this.Add(propertyName, dataSource, dataMember, formattingEnabled, updateMode, nullValue, formatString, null);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x000350E4 File Offset: 0x000332E4
		public Binding Add(string propertyName, object dataSource, string dataMember, bool formattingEnabled, DataSourceUpdateMode updateMode, object nullValue, string formatString, IFormatProvider formatInfo)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			Binding binding = new Binding(propertyName, dataSource, dataMember, formattingEnabled, updateMode, nullValue, formatString, formatInfo);
			this.Add(binding);
			return binding;
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0003511C File Offset: 0x0003331C
		protected override void AddCore(Binding dataBinding)
		{
			if (dataBinding == null)
			{
				throw new ArgumentNullException("dataBinding");
			}
			if (dataBinding.BindableComponent == this.control)
			{
				throw new ArgumentException(SR.GetString("BindingsCollectionAdd1"));
			}
			if (dataBinding.BindableComponent != null)
			{
				throw new ArgumentException(SR.GetString("BindingsCollectionAdd2"));
			}
			dataBinding.SetBindableComponent(this.control);
			base.AddCore(dataBinding);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00035180 File Offset: 0x00033380
		internal void CheckDuplicates(Binding binding)
		{
			if (binding.PropertyName.Length == 0)
			{
				return;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (binding != base[i] && base[i].PropertyName.Length > 0 && string.Compare(binding.PropertyName, base[i].PropertyName, false, CultureInfo.InvariantCulture) == 0)
				{
					throw new ArgumentException(SR.GetString("BindingsCollectionDup"), "binding");
				}
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x000351FE File Offset: 0x000333FE
		public new void Clear()
		{
			base.Clear();
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00035208 File Offset: 0x00033408
		protected override void ClearCore()
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				Binding binding = base[i];
				binding.SetBindableComponent(null);
			}
			base.ClearCore();
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0003523D File Offset: 0x0003343D
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x00035245 File Offset: 0x00033445
		public DataSourceUpdateMode DefaultDataSourceUpdateMode
		{
			get
			{
				return this.defaultDataSourceUpdateMode;
			}
			set
			{
				this.defaultDataSourceUpdateMode = value;
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0003524E File Offset: 0x0003344E
		public new void Remove(Binding binding)
		{
			base.Remove(binding);
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00035257 File Offset: 0x00033457
		public new void RemoveAt(int index)
		{
			base.RemoveAt(index);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00035260 File Offset: 0x00033460
		protected override void RemoveCore(Binding dataBinding)
		{
			if (dataBinding.BindableComponent != this.control)
			{
				throw new ArgumentException(SR.GetString("BindingsCollectionForeign"));
			}
			dataBinding.SetBindableComponent(null);
			base.RemoveCore(dataBinding);
		}

		// Token: 0x04000853 RID: 2131
		internal IBindableComponent control;

		// Token: 0x04000854 RID: 2132
		private DataSourceUpdateMode defaultDataSourceUpdateMode;
	}
}
