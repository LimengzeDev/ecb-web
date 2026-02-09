using System;
using System.Globalization;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200047A RID: 1146
	internal class ArrayElementGridEntry : GridEntry
	{
		// Token: 0x06004D2D RID: 19757 RVA: 0x0013C9A5 File Offset: 0x0013ABA5
		public ArrayElementGridEntry(PropertyGrid ownerGrid, GridEntry peParent, int index) : base(ownerGrid, peParent)
		{
			this.index = index;
			this.SetFlag(256, (peParent.Flags & 256) != 0 || peParent.ForceReadOnly);
		}

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06004D2E RID: 19758 RVA: 0x0000E241 File Offset: 0x0000C441
		public override GridItemType GridItemType
		{
			get
			{
				return GridItemType.ArrayValue;
			}
		}

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06004D2F RID: 19759 RVA: 0x0013C9D8 File Offset: 0x0013ABD8
		public override bool IsValueEditable
		{
			get
			{
				return this.ParentGridEntry.IsValueEditable;
			}
		}

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06004D30 RID: 19760 RVA: 0x0013C9E5 File Offset: 0x0013ABE5
		public override string PropertyLabel
		{
			get
			{
				return "[" + this.index.ToString(CultureInfo.CurrentCulture) + "]";
			}
		}

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x06004D31 RID: 19761 RVA: 0x0013CA06 File Offset: 0x0013AC06
		public override Type PropertyType
		{
			get
			{
				return this.parentPE.PropertyType.GetElementType();
			}
		}

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x06004D32 RID: 19762 RVA: 0x0013CA18 File Offset: 0x0013AC18
		// (set) Token: 0x06004D33 RID: 19763 RVA: 0x0013CA40 File Offset: 0x0013AC40
		public override object PropertyValue
		{
			get
			{
				object valueOwner = this.GetValueOwner();
				return ((Array)valueOwner).GetValue(this.index);
			}
			set
			{
				object valueOwner = this.GetValueOwner();
				((Array)valueOwner).SetValue(value, this.index);
			}
		}

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06004D34 RID: 19764 RVA: 0x0013CA66 File Offset: 0x0013AC66
		public override bool ShouldRenderReadOnly
		{
			get
			{
				return this.ParentGridEntry.ShouldRenderReadOnly;
			}
		}

		// Token: 0x040032E7 RID: 13031
		protected int index;
	}
}
