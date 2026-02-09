using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C5 RID: 1221
	[DefaultProperty("SessionField")]
	public class SessionParameter : Parameter
	{
		// Token: 0x06003CB7 RID: 15543 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public SessionParameter()
		{
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x000C467A File Offset: 0x000C287A
		public SessionParameter(string name, string sessionField) : base(name)
		{
			this.SessionField = sessionField;
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x000C468A File Offset: 0x000C288A
		public SessionParameter(string name, DbType dbType, string sessionField) : base(name, dbType)
		{
			this.SessionField = sessionField;
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x000C469B File Offset: 0x000C289B
		public SessionParameter(string name, TypeCode type, string sessionField) : base(name, type)
		{
			this.SessionField = sessionField;
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x000C46AC File Offset: 0x000C28AC
		protected SessionParameter(SessionParameter original) : base(original)
		{
			this.SessionField = original.SessionField;
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x000C46C4 File Offset: 0x000C28C4
		// (set) Token: 0x06003CBD RID: 15549 RVA: 0x000C46F1 File Offset: 0x000C28F1
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("SessionParameter_SessionField")]
		public string SessionField
		{
			get
			{
				object obj = base.ViewState["SessionField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.SessionField != value)
				{
					base.ViewState["SessionField"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x000C4718 File Offset: 0x000C2918
		protected override Parameter Clone()
		{
			return new SessionParameter(this);
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x000C4720 File Offset: 0x000C2920
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Session == null)
			{
				return null;
			}
			return context.Session[this.SessionField];
		}
	}
}
