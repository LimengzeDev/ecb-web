using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A0 RID: 1184
	internal class Com2AboutBoxPropertyDescriptor : Com2PropertyDescriptor
	{
		// Token: 0x06005043 RID: 20547 RVA: 0x0014CAF8 File Offset: 0x0014ACF8
		public Com2AboutBoxPropertyDescriptor() : base(-552, "About", new Attribute[]
		{
			new DispIdAttribute(-552),
			DesignerSerializationVisibilityAttribute.Hidden,
			new DescriptionAttribute(SR.GetString("AboutBoxDesc")),
			new ParenthesizePropertyNameAttribute(true)
		}, true, typeof(string), null, false)
		{
		}

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x06005044 RID: 20548 RVA: 0x0014CB58 File Offset: 0x0014AD58
		public override Type ComponentType
		{
			get
			{
				return typeof(UnsafeNativeMethods.IDispatch);
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x06005045 RID: 20549 RVA: 0x0014CB64 File Offset: 0x0014AD64
		public override TypeConverter Converter
		{
			get
			{
				if (this.converter == null)
				{
					this.converter = new TypeConverter();
				}
				return this.converter;
			}
		}

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x06005046 RID: 20550 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x06005047 RID: 20551 RVA: 0x0014CB7F File Offset: 0x0014AD7F
		public override Type PropertyType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x06005048 RID: 20552 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x06005049 RID: 20553 RVA: 0x0014CB8B File Offset: 0x0014AD8B
		public override object GetEditor(Type editorBaseType)
		{
			if (editorBaseType == typeof(UITypeEditor) && this.editor == null)
			{
				this.editor = new Com2AboutBoxPropertyDescriptor.AboutBoxUITypeEditor();
			}
			return this.editor;
		}

		// Token: 0x0600504A RID: 20554 RVA: 0x000E93BC File Offset: 0x000E75BC
		public override object GetValue(object component)
		{
			return "";
		}

		// Token: 0x0600504B RID: 20555 RVA: 0x0000704A File Offset: 0x0000524A
		public override void ResetValue(object component)
		{
		}

		// Token: 0x0600504C RID: 20556 RVA: 0x0014CBB8 File Offset: 0x0014ADB8
		public override void SetValue(object component, object value)
		{
			throw new ArgumentException();
		}

		// Token: 0x0600504D RID: 20557 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x0400340E RID: 13326
		private TypeConverter converter;

		// Token: 0x0400340F RID: 13327
		private UITypeEditor editor;

		// Token: 0x0200083E RID: 2110
		public class AboutBoxUITypeEditor : UITypeEditor
		{
			// Token: 0x06006F6A RID: 28522 RVA: 0x00198E90 File Offset: 0x00197090
			public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
			{
				object instance = context.Instance;
				if (Marshal.IsComObject(instance) && instance is UnsafeNativeMethods.IDispatch)
				{
					UnsafeNativeMethods.IDispatch dispatch = (UnsafeNativeMethods.IDispatch)instance;
					NativeMethods.tagEXCEPINFO pExcepInfo = new NativeMethods.tagEXCEPINFO();
					Guid empty = Guid.Empty;
					int num = dispatch.Invoke(-552, ref empty, SafeNativeMethods.GetThreadLCID(), 1, new NativeMethods.tagDISPPARAMS(), null, pExcepInfo, null);
				}
				return value;
			}

			// Token: 0x06006F6B RID: 28523 RVA: 0x0000E241 File Offset: 0x0000C441
			public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
			{
				return UITypeEditorEditStyle.Modal;
			}
		}
	}
}
