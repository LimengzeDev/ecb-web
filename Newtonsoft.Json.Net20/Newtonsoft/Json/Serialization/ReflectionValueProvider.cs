using System;
using System.Globalization;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200006A RID: 106
	public class ReflectionValueProvider : IValueProvider
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x00015A3C File Offset: 0x00013C3C
		public ReflectionValueProvider(MemberInfo memberInfo)
		{
			ValidationUtils.ArgumentNotNull(memberInfo, "memberInfo");
			this._memberInfo = memberInfo;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00015A58 File Offset: 0x00013C58
		public void SetValue(object target, object value)
		{
			try
			{
				ReflectionUtils.SetMemberValue(this._memberInfo, target, value);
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

		// Token: 0x06000566 RID: 1382 RVA: 0x00015AC8 File Offset: 0x00013CC8
		public object GetValue(object target)
		{
			object memberValue;
			try
			{
				memberValue = ReflectionUtils.GetMemberValue(this._memberInfo, target);
			}
			catch (Exception innerException)
			{
				throw new JsonSerializationException("Error getting value from '{0}' on '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._memberInfo.Name,
					target.GetType()
				}), innerException);
			}
			return memberValue;
		}

		// Token: 0x040001B2 RID: 434
		private readonly MemberInfo _memberInfo;
	}
}
