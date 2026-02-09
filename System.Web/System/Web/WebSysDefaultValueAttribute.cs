using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x0200010D RID: 269
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class WebSysDefaultValueAttribute : DefaultValueAttribute
	{
		// Token: 0x060010A8 RID: 4264 RVA: 0x0002E4AC File Offset: 0x0002C6AC
		internal WebSysDefaultValueAttribute(Type type, string value) : base(value)
		{
			this._type = type;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0002E4BC File Offset: 0x0002C6BC
		internal WebSysDefaultValueAttribute(string value) : base(value)
		{
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x0002E4C5 File Offset: 0x0002C6C5
		public override object TypeId
		{
			get
			{
				return typeof(DefaultValueAttribute);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0002E4D4 File Offset: 0x0002C6D4
		public override object Value
		{
			get
			{
				if (!this._localized)
				{
					this._localized = true;
					string text = (string)base.Value;
					if (!string.IsNullOrEmpty(text))
					{
						object obj = SR.GetString(text);
						if (this._type != null)
						{
							try
							{
								obj = TypeDescriptor.GetConverter(this._type).ConvertFromInvariantString((string)obj);
							}
							catch (NotSupportedException)
							{
								obj = null;
							}
						}
						base.SetValue(obj);
					}
				}
				return base.Value;
			}
		}

		// Token: 0x04000648 RID: 1608
		private Type _type;

		// Token: 0x04000649 RID: 1609
		private bool _localized;
	}
}
