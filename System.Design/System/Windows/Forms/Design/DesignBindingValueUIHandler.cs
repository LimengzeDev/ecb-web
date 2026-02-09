using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D0 RID: 720
	internal class DesignBindingValueUIHandler : IDisposable
	{
		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x000AC32C File Offset: 0x000AA52C
		internal Bitmap DataBitmap
		{
			get
			{
				if (this.dataBitmap == null)
				{
					this.dataBitmap = new Bitmap(BitmapSelector.GetResourceStream(typeof(DesignBindingValueUIHandler), "BoundProperty.bmp"));
					this.dataBitmap.MakeTransparent();
				}
				return this.dataBitmap;
			}
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000AC368 File Offset: 0x000AA568
		internal void OnGetUIValueItem(ITypeDescriptorContext context, PropertyDescriptor propDesc, ArrayList valueUIItemList)
		{
			if (context.Instance is Control)
			{
				Control control = (Control)context.Instance;
				foreach (object obj in control.DataBindings)
				{
					Binding binding = (Binding)obj;
					if ((binding.DataSource is IListSource || binding.DataSource is IList || binding.DataSource is Array) && binding.PropertyName.Equals(propDesc.Name))
					{
						valueUIItemList.Add(new DesignBindingValueUIHandler.LocalUIItem(this, binding));
					}
				}
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x000AC420 File Offset: 0x000AA620
		private void OnPropertyValueUIItemInvoke(ITypeDescriptorContext context, PropertyDescriptor descriptor, PropertyValueUIItem invokedItem)
		{
			DesignBindingValueUIHandler.LocalUIItem localUIItem = (DesignBindingValueUIHandler.LocalUIItem)invokedItem;
			IServiceProvider serviceProvider = null;
			Control control = localUIItem.Binding.Control;
			if (control.Site != null)
			{
				serviceProvider = (IServiceProvider)control.Site.GetService(typeof(IServiceProvider));
			}
			if (serviceProvider != null)
			{
				AdvancedBindingPropertyDescriptor.advancedBindingEditor.EditValue(context, serviceProvider, control.DataBindings);
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x000AC47B File Offset: 0x000AA67B
		public void Dispose()
		{
			if (this.dataBitmap != null)
			{
				this.dataBitmap.Dispose();
			}
		}

		// Token: 0x040016F2 RID: 5874
		private Bitmap dataBitmap;

		// Token: 0x02000569 RID: 1385
		private class LocalUIItem : PropertyValueUIItem
		{
			// Token: 0x060031B4 RID: 12724 RVA: 0x0010DF75 File Offset: 0x0010C175
			internal LocalUIItem(DesignBindingValueUIHandler handler, Binding binding) : base(handler.DataBitmap, new PropertyValueUIItemInvokeHandler(handler.OnPropertyValueUIItemInvoke), DesignBindingValueUIHandler.LocalUIItem.GetToolTip(binding))
			{
				this.binding = binding;
			}

			// Token: 0x170009A7 RID: 2471
			// (get) Token: 0x060031B5 RID: 12725 RVA: 0x0010DF9C File Offset: 0x0010C19C
			internal Binding Binding
			{
				get
				{
					return this.binding;
				}
			}

			// Token: 0x060031B6 RID: 12726 RVA: 0x0010DFA4 File Offset: 0x0010C1A4
			private static string GetToolTip(Binding binding)
			{
				string text = "";
				if (binding.DataSource is IComponent)
				{
					IComponent component = (IComponent)binding.DataSource;
					if (component.Site != null)
					{
						text = component.Site.Name;
					}
				}
				if (text.Length == 0)
				{
					text = "(List)";
				}
				return text + " - " + binding.BindingMemberInfo.BindingMember;
			}

			// Token: 0x04002138 RID: 8504
			private Binding binding;
		}
	}
}
