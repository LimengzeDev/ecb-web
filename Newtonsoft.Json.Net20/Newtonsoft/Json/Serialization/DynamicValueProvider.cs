using System;
using System.Globalization;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000050 RID: 80
	public class DynamicValueProvider : IValueProvider
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x00010D80 File Offset: 0x0000EF80
		public DynamicValueProvider(MemberInfo memberInfo)
		{
			ValidationUtils.ArgumentNotNull(memberInfo, "memberInfo");
			this._memberInfo = memberInfo;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00010D9C File Offset: 0x0000EF9C
		public void SetValue(object target, object value)
		{
			try
			{
				if (this._setter == null)
				{
					this._setter = LateBoundDelegateFactory.CreateSet<object>(this._memberInfo);
				}
				this._setter(target, value);
			}
			catch (Exception innerException)
			{
				throw new JsonSerializationException("Error setting value to '{0}' on '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._memberInfo.Name,
					target.GetType()
				}), innerException);
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00010E28 File Offset: 0x0000F028
		public object GetValue(object target)
		{
			object result;
			try
			{
				if (this._getter == null)
				{
					this._getter = LateBoundDelegateFactory.CreateGet<object>(this._memberInfo);
				}
				result = this._getter(target);
			}
			catch (Exception innerException)
			{
				throw new JsonSerializationException("Error getting value from '{0}' on '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._memberInfo.Name,
					target.GetType()
				}), innerException);
			}
			return result;
		}

		// Token: 0x04000111 RID: 273
		private readonly MemberInfo _memberInfo;

		// Token: 0x04000112 RID: 274
		private System.Func<object, object> _getter;

		// Token: 0x04000113 RID: 275
		private System.Action<object, object> _setter;
	}
}
