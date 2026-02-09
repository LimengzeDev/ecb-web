using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200049B RID: 1179
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class PropertyTab : IExtenderProvider
	{
		// Token: 0x0600501F RID: 20511 RVA: 0x0014C7C0 File Offset: 0x0014A9C0
		~PropertyTab()
		{
			this.Dispose(false);
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x06005020 RID: 20512 RVA: 0x0014C7F0 File Offset: 0x0014A9F0
		public virtual Bitmap Bitmap
		{
			get
			{
				if (!this.checkedBmp && this.bitmap == null)
				{
					string resource = base.GetType().Name + ".bmp";
					try
					{
						this.bitmap = new Bitmap(base.GetType(), resource);
					}
					catch (Exception ex)
					{
					}
					this.checkedBmp = true;
				}
				return this.bitmap;
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x06005021 RID: 20513 RVA: 0x0014C858 File Offset: 0x0014AA58
		// (set) Token: 0x06005022 RID: 20514 RVA: 0x0014C860 File Offset: 0x0014AA60
		public virtual object[] Components
		{
			get
			{
				return this.components;
			}
			set
			{
				this.components = value;
			}
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x06005023 RID: 20515
		public abstract string TabName { get; }

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x0014C869 File Offset: 0x0014AA69
		public virtual string HelpKeyword
		{
			get
			{
				return this.TabName;
			}
		}

		// Token: 0x06005025 RID: 20517 RVA: 0x0000E244 File Offset: 0x0000C444
		public virtual bool CanExtend(object extendee)
		{
			return true;
		}

		// Token: 0x06005026 RID: 20518 RVA: 0x0014C871 File Offset: 0x0014AA71
		public virtual void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06005027 RID: 20519 RVA: 0x0014C880 File Offset: 0x0014AA80
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.bitmap != null)
			{
				this.bitmap.Dispose();
				this.bitmap = null;
			}
		}

		// Token: 0x06005028 RID: 20520 RVA: 0x0014C89F File Offset: 0x0014AA9F
		public virtual PropertyDescriptor GetDefaultProperty(object component)
		{
			return TypeDescriptor.GetDefaultProperty(component);
		}

		// Token: 0x06005029 RID: 20521 RVA: 0x0014C8A7 File Offset: 0x0014AAA7
		public virtual PropertyDescriptorCollection GetProperties(object component)
		{
			return this.GetProperties(component, null);
		}

		// Token: 0x0600502A RID: 20522
		public abstract PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes);

		// Token: 0x0600502B RID: 20523 RVA: 0x0014C8B1 File Offset: 0x0014AAB1
		public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object component, Attribute[] attributes)
		{
			return this.GetProperties(component, attributes);
		}

		// Token: 0x040033FE RID: 13310
		private object[] components;

		// Token: 0x040033FF RID: 13311
		private Bitmap bitmap;

		// Token: 0x04003400 RID: 13312
		private bool checkedBmp;
	}
}
