using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200031F RID: 799
	public class PropertyManager : BindingManagerBase
	{
		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x000E91E1 File Offset: 0x000E73E1
		public override object Current
		{
			get
			{
				return this.dataSource;
			}
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x000E91E9 File Offset: 0x000E73E9
		private void PropertyChanged(object sender, EventArgs ea)
		{
			this.EndCurrentEdit();
			this.OnCurrentChanged(EventArgs.Empty);
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x000E91FC File Offset: 0x000E73FC
		internal override void SetDataSource(object dataSource)
		{
			if (this.dataSource != null && !string.IsNullOrEmpty(this.propName))
			{
				this.propInfo.RemoveValueChanged(this.dataSource, new EventHandler(this.PropertyChanged));
				this.propInfo = null;
			}
			this.dataSource = dataSource;
			if (this.dataSource != null && !string.IsNullOrEmpty(this.propName))
			{
				this.propInfo = TypeDescriptor.GetProperties(dataSource).Find(this.propName, true);
				if (this.propInfo == null)
				{
					throw new ArgumentException(SR.GetString("PropertyManagerPropDoesNotExist", new object[]
					{
						this.propName,
						dataSource.ToString()
					}));
				}
				this.propInfo.AddValueChanged(dataSource, new EventHandler(this.PropertyChanged));
			}
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x000E92BE File Offset: 0x000E74BE
		public PropertyManager()
		{
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x000E92C6 File Offset: 0x000E74C6
		internal PropertyManager(object dataSource) : base(dataSource)
		{
		}

		// Token: 0x060031CE RID: 12750 RVA: 0x000E92CF File Offset: 0x000E74CF
		internal PropertyManager(object dataSource, string propName)
		{
			this.propName = propName;
			this.SetDataSource(dataSource);
		}

		// Token: 0x060031CF RID: 12751 RVA: 0x000E92E5 File Offset: 0x000E74E5
		internal override PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			return ListBindingHelper.GetListItemProperties(this.dataSource, listAccessors);
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x000E92F3 File Offset: 0x000E74F3
		internal override Type BindType
		{
			get
			{
				return this.dataSource.GetType();
			}
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x000E9300 File Offset: 0x000E7500
		internal override string GetListName()
		{
			return TypeDescriptor.GetClassName(this.dataSource) + "." + this.propName;
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x000E9320 File Offset: 0x000E7520
		public override void SuspendBinding()
		{
			this.EndCurrentEdit();
			if (this.bound)
			{
				try
				{
					this.bound = false;
					this.UpdateIsBinding();
				}
				catch
				{
					this.bound = true;
					this.UpdateIsBinding();
					throw;
				}
			}
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x000E936C File Offset: 0x000E756C
		public override void ResumeBinding()
		{
			this.OnCurrentChanged(new EventArgs());
			if (!this.bound)
			{
				try
				{
					this.bound = true;
					this.UpdateIsBinding();
				}
				catch
				{
					this.bound = false;
					this.UpdateIsBinding();
					throw;
				}
			}
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x000E93BC File Offset: 0x000E75BC
		protected internal override string GetListName(ArrayList listAccessors)
		{
			return "";
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000E93C4 File Offset: 0x000E75C4
		public override void CancelCurrentEdit()
		{
			IEditableObject editableObject = this.Current as IEditableObject;
			if (editableObject != null)
			{
				editableObject.CancelEdit();
			}
			base.PushData();
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x000E93EC File Offset: 0x000E75EC
		public override void EndCurrentEdit()
		{
			bool flag;
			base.PullData(out flag);
			if (flag)
			{
				IEditableObject editableObject = this.Current as IEditableObject;
				if (editableObject != null)
				{
					editableObject.EndEdit();
				}
			}
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x000E941C File Offset: 0x000E761C
		protected override void UpdateIsBinding()
		{
			for (int i = 0; i < base.Bindings.Count; i++)
			{
				base.Bindings[i].UpdateIsBinding();
			}
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x000E9450 File Offset: 0x000E7650
		protected internal override void OnCurrentChanged(EventArgs ea)
		{
			base.PushData();
			if (this.onCurrentChangedHandler != null)
			{
				this.onCurrentChangedHandler(this, ea);
			}
			if (this.onCurrentItemChangedHandler != null)
			{
				this.onCurrentItemChangedHandler(this, ea);
			}
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x000E9482 File Offset: 0x000E7682
		protected internal override void OnCurrentItemChanged(EventArgs ea)
		{
			base.PushData();
			if (this.onCurrentItemChangedHandler != null)
			{
				this.onCurrentItemChangedHandler(this, ea);
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x000E91E1 File Offset: 0x000E73E1
		internal override object DataSource
		{
			get
			{
				return this.dataSource;
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060031DB RID: 12763 RVA: 0x000E949F File Offset: 0x000E769F
		internal override bool IsBinding
		{
			get
			{
				return this.dataSource != null;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x060031DD RID: 12765 RVA: 0x0000704A File Offset: 0x0000524A
		public override int Position
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060031DE RID: 12766 RVA: 0x0000E244 File Offset: 0x0000C444
		public override int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x000E94AA File Offset: 0x000E76AA
		public override void AddNew()
		{
			throw new NotSupportedException(SR.GetString("DataBindingAddNewNotSupportedOnPropertyManager"));
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x000E94BB File Offset: 0x000E76BB
		public override void RemoveAt(int index)
		{
			throw new NotSupportedException(SR.GetString("DataBindingRemoveAtNotSupportedOnPropertyManager"));
		}

		// Token: 0x04001E23 RID: 7715
		private object dataSource;

		// Token: 0x04001E24 RID: 7716
		private string propName;

		// Token: 0x04001E25 RID: 7717
		private PropertyDescriptor propInfo;

		// Token: 0x04001E26 RID: 7718
		private bool bound;
	}
}
