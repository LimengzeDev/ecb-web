using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B4 RID: 948
	public sealed class DataControlFieldCollection : StateManagedCollection
	{
		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06002DD0 RID: 11728 RVA: 0x00095B1C File Offset: 0x00093D1C
		// (remove) Token: 0x06002DD1 RID: 11729 RVA: 0x00095B54 File Offset: 0x00093D54
		public event EventHandler FieldsChanged;

		// Token: 0x17000D14 RID: 3348
		[Browsable(false)]
		public DataControlField this[int index]
		{
			get
			{
				return ((IList)this)[index] as DataControlField;
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x00095B97 File Offset: 0x00093D97
		public void Add(DataControlField field)
		{
			((IList)this).Add(field);
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x00095BA4 File Offset: 0x00093DA4
		public DataControlFieldCollection CloneFields()
		{
			DataControlFieldCollection dataControlFieldCollection = new DataControlFieldCollection();
			foreach (object obj in this)
			{
				DataControlField dataControlField = (DataControlField)obj;
				dataControlFieldCollection.Add(dataControlField.CloneField());
			}
			return dataControlFieldCollection;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(DataControlField field)
		{
			return ((IList)this).Contains(field);
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x00095C0D File Offset: 0x00093E0D
		public void CopyTo(DataControlField[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x00095C18 File Offset: 0x00093E18
		protected override object CreateKnownType(int index)
		{
			switch (index)
			{
			case 0:
				return new BoundField();
			case 1:
				return new ButtonField();
			case 2:
				return new CheckBoxField();
			case 3:
				return new CommandField();
			case 4:
				return new HyperLinkField();
			case 5:
				return new ImageField();
			case 6:
				return new TemplateField();
			default:
				throw new ArgumentOutOfRangeException(SR.GetString("DataControlFieldCollection_InvalidTypeIndex"));
			}
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x00095C82 File Offset: 0x00093E82
		protected override Type[] GetKnownTypes()
		{
			return DataControlFieldCollection.knownTypes;
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(DataControlField field)
		{
			return ((IList)this).IndexOf(field);
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, DataControlField field)
		{
			((IList)this).Insert(index, field);
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x00095C9C File Offset: 0x00093E9C
		protected override void OnClearComplete()
		{
			this.OnFieldsChanged();
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x00095C9C File Offset: 0x00093E9C
		private void OnFieldChanged(object sender, EventArgs e)
		{
			this.OnFieldsChanged();
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x00095CA4 File Offset: 0x00093EA4
		private void OnFieldsChanged()
		{
			if (this.FieldsChanged != null)
			{
				this.FieldsChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x00095CC0 File Offset: 0x00093EC0
		protected override void OnInsertComplete(int index, object value)
		{
			DataControlField dataControlField = value as DataControlField;
			if (dataControlField != null)
			{
				dataControlField.FieldChanged += this.OnFieldChanged;
			}
			this.OnFieldsChanged();
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x00095CF0 File Offset: 0x00093EF0
		protected override void OnRemoveComplete(int index, object value)
		{
			DataControlField dataControlField = value as DataControlField;
			if (dataControlField != null)
			{
				dataControlField.FieldChanged -= this.OnFieldChanged;
			}
			this.OnFieldsChanged();
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x00095D1F File Offset: 0x00093F1F
		protected override void OnValidate(object o)
		{
			base.OnValidate(o);
			if (!(o is DataControlField))
			{
				throw new ArgumentException(SR.GetString("DataControlFieldCollection_InvalidType"));
			}
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(DataControlField field)
		{
			((IList)this).Remove(field);
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x00095D52 File Offset: 0x00093F52
		protected override void SetDirtyObject(object o)
		{
			((DataControlField)o).SetDirty();
		}

		// Token: 0x04001FAF RID: 8111
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(BoundField),
			typeof(ButtonField),
			typeof(CheckBoxField),
			typeof(CommandField),
			typeof(HyperLinkField),
			typeof(ImageField),
			typeof(TemplateField)
		};
	}
}
