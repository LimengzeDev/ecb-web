using System;
using System.Drawing;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A8 RID: 1192
	internal class Com2FontConverter : Com2DataTypeToManagedDataTypeConverter
	{
		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x0600507F RID: 20607 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool AllowExpand
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06005080 RID: 20608 RVA: 0x0014D3F5 File Offset: 0x0014B5F5
		public override Type ManagedType
		{
			get
			{
				return typeof(Font);
			}
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x0014D404 File Offset: 0x0014B604
		public override object ConvertNativeToManaged(object nativeValue, Com2PropertyDescriptor pd)
		{
			UnsafeNativeMethods.IFont font = nativeValue as UnsafeNativeMethods.IFont;
			if (font == null)
			{
				this.lastHandle = IntPtr.Zero;
				this.lastFont = Control.DefaultFont;
				return this.lastFont;
			}
			IntPtr hfont = font.GetHFont();
			if (hfont == this.lastHandle && this.lastFont != null)
			{
				return this.lastFont;
			}
			this.lastHandle = hfont;
			try
			{
				Font font2 = Font.FromHfont(this.lastHandle);
				try
				{
					this.lastFont = ControlPaint.FontInPoints(font2);
				}
				finally
				{
					font2.Dispose();
				}
			}
			catch (ArgumentException)
			{
				this.lastFont = Control.DefaultFont;
			}
			return this.lastFont;
		}

		// Token: 0x06005082 RID: 20610 RVA: 0x0014D4B8 File Offset: 0x0014B6B8
		public override object ConvertManagedToNative(object managedValue, Com2PropertyDescriptor pd, ref bool cancelSet)
		{
			if (managedValue == null)
			{
				managedValue = Control.DefaultFont;
			}
			cancelSet = true;
			if (this.lastFont != null && this.lastFont.Equals(managedValue))
			{
				return null;
			}
			this.lastFont = (Font)managedValue;
			UnsafeNativeMethods.IFont font = (UnsafeNativeMethods.IFont)pd.GetNativeValue(pd.TargetObject);
			if (font != null)
			{
				bool flag = ControlPaint.FontToIFont(this.lastFont, font);
				if (flag)
				{
					this.lastFont = null;
					this.ConvertNativeToManaged(font, pd);
				}
			}
			return null;
		}

		// Token: 0x04003417 RID: 13335
		private IntPtr lastHandle = IntPtr.Zero;

		// Token: 0x04003418 RID: 13336
		private Font lastFont;
	}
}
