using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000BC RID: 188
	internal sealed class DataRelationPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00062608 File Offset: 0x00061A08
		internal DataRelation Relation
		{
			get
			{
				return this.relation;
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0006261C File Offset: 0x00061A1C
		internal DataRelationPropertyDescriptor(DataRelation dataRelation) : base(dataRelation.RelationName, null)
		{
			this.relation = dataRelation;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00062640 File Offset: 0x00061A40
		public override Type ComponentType
		{
			get
			{
				return typeof(DataRowView);
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00062658 File Offset: 0x00061A58
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00062668 File Offset: 0x00061A68
		public override Type PropertyType
		{
			get
			{
				return typeof(IBindingList);
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00062680 File Offset: 0x00061A80
		public override bool Equals(object other)
		{
			if (other is DataRelationPropertyDescriptor)
			{
				DataRelationPropertyDescriptor dataRelationPropertyDescriptor = (DataRelationPropertyDescriptor)other;
				return dataRelationPropertyDescriptor.Relation == this.Relation;
			}
			return false;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x000626AC File Offset: 0x00061AAC
		public override int GetHashCode()
		{
			return this.Relation.GetHashCode();
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x000626C4 File Offset: 0x00061AC4
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x000626D4 File Offset: 0x00061AD4
		public override object GetValue(object component)
		{
			DataRowView dataRowView = (DataRowView)component;
			return dataRowView.CreateChildView(this.relation);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x000626F4 File Offset: 0x00061AF4
		public override void ResetValue(object component)
		{
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00062704 File Offset: 0x00061B04
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00062714 File Offset: 0x00061B14
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x04000346 RID: 838
		private DataRelation relation;
	}
}
