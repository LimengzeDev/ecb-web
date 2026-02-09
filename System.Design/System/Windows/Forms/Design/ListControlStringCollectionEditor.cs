using System;
using System.ComponentModel;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000309 RID: 777
	internal class ListControlStringCollectionEditor : StringCollectionEditor
	{
		// Token: 0x06001EC6 RID: 7878 RVA: 0x0001EFDE File Offset: 0x0001D1DE
		public ListControlStringCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x000B836C File Offset: 0x000B656C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			ListControl listControl = context.Instance as ListControl;
			if (listControl != null && listControl.DataSource != null)
			{
				throw new ArgumentException(SR.GetString("DataSourceLocksItems"));
			}
			return base.EditValue(context, provider, value);
		}
	}
}
