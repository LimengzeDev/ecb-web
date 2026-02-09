using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200036C RID: 876
	public class ControlIDConverter : StringConverter
	{
		// Token: 0x0600286A RID: 10346 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected virtual bool FilterControl(Control control)
		{
			return true;
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x00082A10 File Offset: 0x00080C10
		private string[] GetControls(IDesignerHost host, object instance)
		{
			IContainer container = host.Container;
			IComponent component = instance as IComponent;
			if (component != null && component.Site != null)
			{
				container = component.Site.Container;
			}
			if (container == null)
			{
				return null;
			}
			ComponentCollection components = container.Components;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ((IEnumerable)components))
			{
				IComponent component2 = (IComponent)obj;
				Control control = component2 as Control;
				if (control != null && control != instance && control != host.RootComponent && control.ID != null && control.ID.Length > 0 && this.FilterControl(control))
				{
					arrayList.Add(control.ID);
				}
			}
			arrayList.Sort(Comparer.Default);
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x00082B08 File Offset: 0x00080D08
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context == null)
			{
				return null;
			}
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			if (designerHost == null)
			{
				return null;
			}
			string[] controls = this.GetControls(designerHost, context.Instance);
			if (controls == null)
			{
				return null;
			}
			return new TypeConverter.StandardValuesCollection(controls);
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x00082B4E File Offset: 0x00080D4E
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return context != null;
		}
	}
}
