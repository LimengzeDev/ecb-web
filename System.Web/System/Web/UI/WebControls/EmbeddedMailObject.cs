using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003EF RID: 1007
	[TypeConverter(typeof(EmbeddedMailObject.EmbeddedMailObjectTypeConverter))]
	public sealed class EmbeddedMailObject
	{
		// Token: 0x060030A8 RID: 12456 RVA: 0x000031C1 File Offset: 0x000013C1
		public EmbeddedMailObject()
		{
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x0009EA53 File Offset: 0x0009CC53
		public EmbeddedMailObject(string name, string path)
		{
			this.Name = name;
			this.Path = path;
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x0009EA69 File Offset: 0x0009CC69
		// (set) Token: 0x060030AB RID: 12459 RVA: 0x0009EA7F File Offset: 0x0009CC7F
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("EmbeddedMailObject_Name")]
		[NotifyParentProperty(true)]
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					return string.Empty;
				}
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x0009EA88 File Offset: 0x0009CC88
		// (set) Token: 0x060030AD RID: 12461 RVA: 0x0009EA9E File Offset: 0x0009CC9E
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("EmbeddedMailObject_Path")]
		[Editor("System.Web.UI.Design.MailFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[UrlProperty]
		public string Path
		{
			get
			{
				if (this._path != null)
				{
					return this._path;
				}
				return string.Empty;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x04002092 RID: 8338
		private string _path;

		// Token: 0x04002093 RID: 8339
		private string _name;

		// Token: 0x020009A4 RID: 2468
		private sealed class EmbeddedMailObjectTypeConverter : TypeConverter
		{
			// Token: 0x06006B5D RID: 27485 RVA: 0x0017E4D0 File Offset: 0x0017C6D0
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == typeof(string))
				{
					return "EmbeddedMailObject";
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
