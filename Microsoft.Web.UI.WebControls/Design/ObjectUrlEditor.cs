using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI.Design;
using System.Windows.Forms.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000047 RID: 71
	public class ObjectUrlEditor : UITypeEditor
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00013DD4 File Offset: 0x00012DD4
		protected virtual string Caption
		{
			get
			{
				return DesignUtil.GetStringResource("UrlCaption");
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00013DEC File Offset: 0x00012DEC
		protected virtual string Filter
		{
			get
			{
				return DesignUtil.GetStringResource("UrlFilter");
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00013E04 File Offset: 0x00012E04
		protected virtual UrlBuilderOptions Options
		{
			get
			{
				return UrlBuilderOptions.None;
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00013E14 File Offset: 0x00012E14
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00013E24 File Offset: 0x00012E24
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					object obj = null;
					if (context.Instance is BaseChildNode)
					{
						obj = context.Instance;
					}
					else if (context.Instance is object[])
					{
						object[] array = (object[])context.Instance;
						if (array[0] is BaseChildNode)
						{
							obj = array[0];
						}
					}
					while (obj != null && obj is BaseChildNode)
					{
						obj = ((BaseChildNode)obj).Parent;
					}
					if (obj != null && obj is IComponent)
					{
						string text = UrlBuilder.BuildUrl((IComponent)obj, null, (string)value, this.Caption, this.Filter, this.Options);
						if (text != null)
						{
							value = text;
						}
					}
				}
			}
			return value;
		}
	}
}
