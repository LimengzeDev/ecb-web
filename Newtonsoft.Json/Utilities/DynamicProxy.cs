using System;
using System.Collections.Generic;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000036 RID: 54
	internal class DynamicProxy<T>
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x00007BE0 File Offset: 0x00005DE0
		public virtual IEnumerable<string> GetDynamicMemberNames(T instance)
		{
			return new string[0];
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00007BE8 File Offset: 0x00005DE8
		public virtual bool TryBinaryOperation(T instance, BinaryOperationBinder binder, object arg, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007BEF File Offset: 0x00005DEF
		public virtual bool TryConvert(T instance, ConvertBinder binder, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007BF5 File Offset: 0x00005DF5
		public virtual bool TryCreateInstance(T instance, CreateInstanceBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007BFC File Offset: 0x00005DFC
		public virtual bool TryDeleteIndex(T instance, DeleteIndexBinder binder, object[] indexes)
		{
			return false;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00007BFF File Offset: 0x00005DFF
		public virtual bool TryDeleteMember(T instance, DeleteMemberBinder binder)
		{
			return false;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00007C02 File Offset: 0x00005E02
		public virtual bool TryGetIndex(T instance, GetIndexBinder binder, object[] indexes, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00007C09 File Offset: 0x00005E09
		public virtual bool TryGetMember(T instance, GetMemberBinder binder, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00007C0F File Offset: 0x00005E0F
		public virtual bool TryInvoke(T instance, InvokeBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00007C16 File Offset: 0x00005E16
		public virtual bool TryInvokeMember(T instance, InvokeMemberBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00007C1D File Offset: 0x00005E1D
		public virtual bool TrySetIndex(T instance, SetIndexBinder binder, object[] indexes, object value)
		{
			return false;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00007C20 File Offset: 0x00005E20
		public virtual bool TrySetMember(T instance, SetMemberBinder binder, object value)
		{
			return false;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00007C23 File Offset: 0x00005E23
		public virtual bool TryUnaryOperation(T instance, UnaryOperationBinder binder, out object result)
		{
			result = null;
			return false;
		}
	}
}
