using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A5 RID: 933
	[DefaultProperty("ControlID")]
	public class ControlParameter : Parameter
	{
		// Token: 0x06002C6E RID: 11374 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public ControlParameter()
		{
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x00090C00 File Offset: 0x0008EE00
		public ControlParameter(string name, string controlID) : base(name)
		{
			this.ControlID = controlID;
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x00090C10 File Offset: 0x0008EE10
		public ControlParameter(string name, string controlID, string propertyName) : base(name)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x00090C27 File Offset: 0x0008EE27
		public ControlParameter(string name, DbType dbType, string controlID, string propertyName) : base(name, dbType)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x00090C40 File Offset: 0x0008EE40
		public ControlParameter(string name, TypeCode type, string controlID, string propertyName) : base(name, type)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x00090C59 File Offset: 0x0008EE59
		protected ControlParameter(ControlParameter original) : base(original)
		{
			this.ControlID = original.ControlID;
			this.PropertyName = original.PropertyName;
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x00090C7C File Offset: 0x0008EE7C
		// (set) Token: 0x06002C75 RID: 11381 RVA: 0x00090CA9 File Offset: 0x0008EEA9
		[DefaultValue("")]
		[IDReferenceProperty]
		[RefreshProperties(RefreshProperties.All)]
		[TypeConverter(typeof(ControlIDConverter))]
		[WebCategory("Control")]
		[WebSysDescription("ControlParameter_ControlID")]
		public string ControlID
		{
			get
			{
				object obj = base.ViewState["ControlID"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.ControlID != value)
				{
					base.ViewState["ControlID"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x00090CD0 File Offset: 0x0008EED0
		// (set) Token: 0x06002C77 RID: 11383 RVA: 0x00090CFD File Offset: 0x0008EEFD
		[DefaultValue("")]
		[TypeConverter(typeof(ControlPropertyNameConverter))]
		[WebCategory("Control")]
		[WebSysDescription("ControlParameter_PropertyName")]
		public string PropertyName
		{
			get
			{
				object obj = base.ViewState["PropertyName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.PropertyName != value)
				{
					base.ViewState["PropertyName"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x00090D24 File Offset: 0x0008EF24
		protected override Parameter Clone()
		{
			return new ControlParameter(this);
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x00090D2C File Offset: 0x0008EF2C
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (control == null)
			{
				return null;
			}
			string controlID = this.ControlID;
			string text = this.PropertyName;
			if (controlID.Length == 0)
			{
				throw new ArgumentException(SR.GetString("ControlParameter_ControlIDNotSpecified", new object[]
				{
					base.Name
				}));
			}
			Control control2 = DataBoundControlHelper.FindControl(control, controlID);
			if (control2 == null)
			{
				throw new InvalidOperationException(SR.GetString("ControlParameter_CouldNotFindControl", new object[]
				{
					controlID,
					base.Name
				}));
			}
			ControlValuePropertyAttribute controlValuePropertyAttribute = (ControlValuePropertyAttribute)TypeDescriptor.GetAttributes(control2)[typeof(ControlValuePropertyAttribute)];
			if (text.Length == 0)
			{
				if (controlValuePropertyAttribute == null || string.IsNullOrEmpty(controlValuePropertyAttribute.Name))
				{
					throw new InvalidOperationException(SR.GetString("ControlParameter_PropertyNameNotSpecified", new object[]
					{
						controlID,
						base.Name
					}));
				}
				text = controlValuePropertyAttribute.Name;
			}
			object obj = DataBinder.Eval(control2, text);
			if (controlValuePropertyAttribute != null && string.Equals(controlValuePropertyAttribute.Name, text, StringComparison.OrdinalIgnoreCase) && controlValuePropertyAttribute.DefaultValue != null && controlValuePropertyAttribute.DefaultValue.Equals(obj))
			{
				return null;
			}
			return obj;
		}
	}
}
