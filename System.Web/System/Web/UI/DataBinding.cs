using System;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200026E RID: 622
	public sealed class DataBinding
	{
		// Token: 0x06001DA3 RID: 7587 RVA: 0x0006049F File Offset: 0x0005E69F
		public DataBinding(string propertyName, Type propertyType, string expression)
		{
			this.propertyName = propertyName;
			this.propertyType = propertyType;
			this.expression = expression;
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x000604BC File Offset: 0x0005E6BC
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x000604C4 File Offset: 0x0005E6C4
		public string Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x000604CD File Offset: 0x0005E6CD
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x000604D5 File Offset: 0x0005E6D5
		public Type PropertyType
		{
			get
			{
				return this.propertyType;
			}
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x000604DD File Offset: 0x0005E6DD
		public override int GetHashCode()
		{
			return this.propertyName.ToLower(CultureInfo.InvariantCulture).GetHashCode();
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x000604F4 File Offset: 0x0005E6F4
		public override bool Equals(object obj)
		{
			if (obj != null && obj is DataBinding)
			{
				DataBinding dataBinding = (DataBinding)obj;
				return StringUtil.EqualsIgnoreCase(this.propertyName, dataBinding.PropertyName);
			}
			return false;
		}

		// Token: 0x0400195F RID: 6495
		private string propertyName;

		// Token: 0x04001960 RID: 6496
		private Type propertyType;

		// Token: 0x04001961 RID: 6497
		private string expression;
	}
}
