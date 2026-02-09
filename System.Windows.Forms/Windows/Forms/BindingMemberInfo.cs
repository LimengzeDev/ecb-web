using System;

namespace System.Windows.Forms
{
	// Token: 0x02000128 RID: 296
	public struct BindingMemberInfo
	{
		// Token: 0x06000808 RID: 2056 RVA: 0x00018254 File Offset: 0x00016454
		public BindingMemberInfo(string dataMember)
		{
			if (dataMember == null)
			{
				dataMember = "";
			}
			int num = dataMember.LastIndexOf(".");
			if (num != -1)
			{
				this.dataList = dataMember.Substring(0, num);
				this.dataField = dataMember.Substring(num + 1);
				return;
			}
			this.dataList = "";
			this.dataField = dataMember;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x000182AB File Offset: 0x000164AB
		public string BindingPath
		{
			get
			{
				if (this.dataList == null)
				{
					return "";
				}
				return this.dataList;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x000182C1 File Offset: 0x000164C1
		public string BindingField
		{
			get
			{
				if (this.dataField == null)
				{
					return "";
				}
				return this.dataField;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000182D7 File Offset: 0x000164D7
		public string BindingMember
		{
			get
			{
				if (this.BindingPath.Length <= 0)
				{
					return this.BindingField;
				}
				return this.BindingPath + "." + this.BindingField;
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00018304 File Offset: 0x00016504
		public override bool Equals(object otherObject)
		{
			if (otherObject is BindingMemberInfo)
			{
				BindingMemberInfo bindingMemberInfo = (BindingMemberInfo)otherObject;
				return string.Equals(this.BindingMember, bindingMemberInfo.BindingMember, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00018335 File Offset: 0x00016535
		public static bool operator ==(BindingMemberInfo a, BindingMemberInfo b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0001834A File Offset: 0x0001654A
		public static bool operator !=(BindingMemberInfo a, BindingMemberInfo b)
		{
			return !a.Equals(b);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00018362 File Offset: 0x00016562
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000611 RID: 1553
		private string dataList;

		// Token: 0x04000612 RID: 1554
		private string dataField;
	}
}
